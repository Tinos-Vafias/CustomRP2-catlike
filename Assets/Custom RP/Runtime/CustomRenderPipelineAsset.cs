using UnityEngine;
using UnityEngine.Rendering;

[CreateAssetMenu(menuName = "Rendering/Custom Render Pipeline")]
public partial class CustomRenderPipelineAsset : RenderPipelineAsset
{
	[SerializeField]
	CustomRenderPipelineSettings settings;

	[Header("Deprecated Settings")]
	[SerializeField]
	CameraBufferSettings cameraBuffer = new()
	{
		allowHDR = true,
		renderScale = 1f,
		fxaa = new()
		{
			fixedThreshold = 0.0833f,
			relativeThreshold = 0.166f,
			subpixelBlending = 0.75f
		}
	};

	[SerializeField]
	bool
		useSRPBatcher = true,
		useLightsPerObject = true;

	[SerializeField]
	ShadowSettings shadows = default;

	[SerializeField]
	PostFXSettings postFXSettings = default;

	public enum ColorLUTResolution
	{ _16 = 16, _32 = 32, _64 = 64 }

	[SerializeField]
	ColorLUTResolution colorLUTResolution = ColorLUTResolution._32;

	[SerializeField]
	Shader cameraRendererShader = default;

	[SerializeField, Tooltip("Dynamic batching is no longer used.")]
	bool useDynamicBatching;

	[SerializeField, Tooltip("GPU instancing is always enabled.")]
	bool useGPUInstancing;

	protected override RenderPipeline CreatePipeline()
	{
		if ((settings == null || settings.cameraRendererShader == null) &&
			cameraRendererShader != null)
		{
			settings = new CustomRenderPipelineSettings
			{
				cameraBuffer = cameraBuffer,
				useSRPBatcher = useSRPBatcher,
				useLightsPerObject = useLightsPerObject,
				shadows = shadows,
				postFXSettings = postFXSettings,
				colorLUTResolution =
					(CustomRenderPipelineSettings.ColorLUTResolution)
					colorLUTResolution,
				cameraRendererShader = cameraRendererShader
			};
		}

		return new CustomRenderPipeline(settings);
	}
}
