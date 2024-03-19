using Unity.Collections;
using UnityEngine;
using UnityEngine.Experimental.Rendering.RenderGraphModule;
using UnityEngine.Rendering;

public class LightingPass
{
	static readonly ProfilingSampler sampler = new("Lighting");

	const int maxDirLightCount = 4, maxOtherLightCount = 64;

	static readonly GlobalKeyword lightsPerObjectKeyword =
		GlobalKeyword.Create("_LIGHTS_PER_OBJECT");

	static readonly int
		dirLightCountId = Shader.PropertyToID("_DirectionalLightCount"),
		dirLightColorsId = Shader.PropertyToID("_DirectionalLightColors"),
		dirLightDirectionsAndMasksId =
			Shader.PropertyToID("_DirectionalLightDirectionsAndMasks"),
		dirLightShadowDataId =
			Shader.PropertyToID("_DirectionalLightShadowData");

	static readonly Vector4[]
		dirLightColors = new Vector4[maxDirLightCount],
		dirLightDirectionsAndMasks = new Vector4[maxDirLightCount],
		dirLightShadowData = new Vector4[maxDirLightCount];

	static readonly int
		otherLightCountId = Shader.PropertyToID("_OtherLightCount"),
		otherLightDataId = Shader.PropertyToID("_OtherLightData");


	struct OtherLightData
	{
		public const int stride = 4 * 4 * 5;

		public Vector4 color, position, directionAndMask, spotAngle, shadowData;
	}

	static readonly OtherLightData[] otherLightData =
		new OtherLightData[maxOtherLightCount];
	
	ComputeBufferHandle otherLightDataBuffer;

	CullingResults cullingResults;

	readonly Shadows shadows = new();

	int dirLightCount, otherLightCount;

	bool useLightsPerObject;

	void Setup(
		CullingResults cullingResults, ShadowSettings shadowSettings,
		bool useLightsPerObject, int renderingLayerMask)
	{
		this.cullingResults = cullingResults;
		this.useLightsPerObject = useLightsPerObject;
		shadows.Setup(cullingResults, shadowSettings);
		SetupLights(renderingLayerMask);
	}

	void SetupLights(int renderingLayerMask)
	{
		NativeArray<int> indexMap = useLightsPerObject ?
			cullingResults.GetLightIndexMap(Allocator.Temp) : default;
		NativeArray<VisibleLight> visibleLights = cullingResults.visibleLights;
		int i;
		dirLightCount = otherLightCount = 0;
		for (i = 0; i < visibleLights.Length; i++)
		{
			int newIndex = -1;
			VisibleLight visibleLight = visibleLights[i];
			Light light = visibleLight.light;
			if ((light.renderingLayerMask & renderingLayerMask) != 0)
			{
				switch (visibleLight.lightType)
				{
					case LightType.Directional:
						if (dirLightCount < maxDirLightCount)
						{
							SetupDirectionalLight(
								dirLightCount++, i, ref visibleLight, light);
						}
						break;
					case LightType.Point:
						if (otherLightCount < maxOtherLightCount)
						{
							newIndex = otherLightCount;
							SetupPointLight(
								otherLightCount++, i, ref visibleLight, light);
						}
						break;
					case LightType.Spot:
						if (otherLightCount < maxOtherLightCount)
						{
							newIndex = otherLightCount;
							SetupSpotLight(
								otherLightCount++, i, ref visibleLight, light);
						}
						break;
				}
			}
			if (useLightsPerObject)
			{
				indexMap[i] = newIndex;
			}
		}

		if (useLightsPerObject)
		{
			for (; i < indexMap.Length; i++)
			{
				indexMap[i] = -1;
			}
			cullingResults.SetLightIndexMap(indexMap);
			indexMap.Dispose();
		}
	}

	void Render(RenderGraphContext context)
	{
		CommandBuffer buffer = context.cmd;
		buffer.SetKeyword(lightsPerObjectKeyword, useLightsPerObject);
		buffer.SetGlobalInt(dirLightCountId, dirLightCount);
		if (dirLightCount > 0)
		{
			buffer.SetGlobalVectorArray(dirLightColorsId, dirLightColors);
			buffer.SetGlobalVectorArray(
				dirLightDirectionsAndMasksId, dirLightDirectionsAndMasks);
			buffer.SetGlobalVectorArray(
				dirLightShadowDataId, dirLightShadowData);
		}

		buffer.SetGlobalInt(otherLightCountId, otherLightCount);
		if (otherLightCount > 0)
		{
			buffer.SetBufferData(
				otherLightDataBuffer, otherLightData, 0, 0, otherLightCount);
			buffer.SetGlobalBuffer(otherLightDataId, otherLightDataBuffer);
		}

		shadows.Render(context);
		context.renderContext.ExecuteCommandBuffer(buffer);
		buffer.Clear();
	}

	void SetupDirectionalLight(
		int index, int visibleIndex, ref VisibleLight visibleLight, Light light)
	{
		dirLightColors[index] = visibleLight.finalColor;
		Vector4 dirAndMask = -visibleLight.localToWorldMatrix.GetColumn(2);
		dirAndMask.w = light.renderingLayerMask.ReinterpretAsFloat();
		dirLightDirectionsAndMasks[index] = dirAndMask;
		dirLightShadowData[index] =
			shadows.ReserveDirectionalShadows(light, visibleIndex);
	}

	void SetupPointLight(
		int index, int visibleIndex, ref VisibleLight visibleLight, Light light)
	{
		OtherLightData data;
		data.color = visibleLight.finalColor;
		data.position = visibleLight.localToWorldMatrix.GetColumn(3);
		data.position.w =
			1f / Mathf.Max(visibleLight.range * visibleLight.range, 0.00001f);
		data.spotAngle = new Vector4(0f, 1f);
		data.directionAndMask = Vector4.zero;
		data.directionAndMask.w = light.renderingLayerMask.ReinterpretAsFloat();
		data.shadowData = shadows.ReserveOtherShadows(light, visibleIndex);
		otherLightData[index] = data;
	}

	void SetupSpotLight(
		int index, int visibleIndex, ref VisibleLight visibleLight, Light light)
	{
		OtherLightData data;
		data.color = visibleLight.finalColor;
		data.position = visibleLight.localToWorldMatrix.GetColumn(3);
		data.position.w =
			1f / Mathf.Max(visibleLight.range * visibleLight.range, 0.00001f);
		data.directionAndMask = -visibleLight.localToWorldMatrix.GetColumn(2);
		data.directionAndMask.w = light.renderingLayerMask.ReinterpretAsFloat();

		float innerCos = Mathf.Cos(Mathf.Deg2Rad * 0.5f * light.innerSpotAngle);
		float outerCos = Mathf.Cos(
			Mathf.Deg2Rad * 0.5f * visibleLight.spotAngle);
		float angleRangeInv = 1f / Mathf.Max(innerCos - outerCos, 0.001f);
		data.spotAngle = new Vector4(
			angleRangeInv, -outerCos * angleRangeInv
		);
		data.shadowData = shadows.ReserveOtherShadows(light, visibleIndex);
		otherLightData[index] = data;
	}

	public static LightData Record(
		RenderGraph renderGraph,
		CullingResults cullingResults, ShadowSettings shadowSettings,
		bool useLightsPerObject, int renderingLayerMask)
	{
		using RenderGraphBuilder builder = renderGraph.AddRenderPass(
			sampler.name, out LightingPass pass, sampler);
		pass.Setup(cullingResults, shadowSettings,
			useLightsPerObject, renderingLayerMask);
		pass.otherLightDataBuffer = builder.WriteComputeBuffer(
			renderGraph.CreateComputeBuffer(new ComputeBufferDesc
			{
				name = "Other Light Data",
				count = maxOtherLightCount,
				stride = OtherLightData.stride
			}));
		builder.SetRenderFunc<LightingPass>(
			static (pass, context) => pass.Render(context));
		builder.AllowPassCulling(false);
		return new LightData(
			pass.otherLightDataBuffer,
			pass.shadows.GetRenderTextures(renderGraph, builder));
	}
}
