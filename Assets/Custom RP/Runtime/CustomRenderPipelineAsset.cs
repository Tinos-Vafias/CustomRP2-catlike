using System;
using UnityEngine;
using UnityEngine.Rendering;

[CreateAssetMenu(menuName = "Rendering/Custom Render Pipeline")]
public partial class CustomRenderPipelineAsset : RenderPipelineAsset
{
	[SerializeField]
	CustomRenderPipelineSettings settings;

	[SerializeField, Tooltip("Moved to settings."), HideInInspector]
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

	[SerializeField, Tooltip("Moved to settings."), HideInInspector]
	bool
		useSRPBatcher = true,
		useLightsPerObject = true;

	[SerializeField, Tooltip("Moved to settings."), HideInInspector]
	ShadowSettings shadows = default;

	[SerializeField, Tooltip("Moved to settings."), HideInInspector]
	PostFXSettings postFXSettings = default;

	public enum ColorLUTResolution
	{ _16 = 16, _32 = 32, _64 = 64 }

	[SerializeField, Tooltip("Moved to settings."), HideInInspector]
	ColorLUTResolution colorLUTResolution = ColorLUTResolution._32;

	[SerializeField, Tooltip("Moved to settings."), HideInInspector]
	Shader cameraRendererShader = default;

	/// <summary>
	/// Resolve warning: You must either inherit from RenderPipelineAsset<TRenderPipeline> or override pipelineType property.
	/// </summary>
	public override Type pipelineType => typeof(CustomRenderPipeline);

	/// <summary>
	/// Resolve warning: The property renderPipelineShaderTag has not been overridden. At build time, any shader variants that use any RenderPipeline tag will be stripped.
	/// </summary>
	public override string renderPipelineShaderTag => string.Empty;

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

		if (postFXSettings != null)
		{
			postFXSettings = null;
		}
		if (cameraRendererShader != null)
		{
			cameraRendererShader = null;
		}

		return new CustomRenderPipeline(settings);
	}
}
