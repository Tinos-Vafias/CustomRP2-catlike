using UnityEngine.Experimental.Rendering.RenderGraphModule;

public readonly ref struct LightData
{
	public readonly ComputeBufferHandle
		directionalLightDataBuffer, otherLightDataBuffer;
	
	public readonly ShadowTextures shadowTextures;

	public LightData(
		ComputeBufferHandle directionalLightDataBuffer,
		ComputeBufferHandle otherLightDataBuffer,
		ShadowTextures shadowTextures)
	{
		this.directionalLightDataBuffer = directionalLightDataBuffer;
		this.otherLightDataBuffer = otherLightDataBuffer;
		this.shadowTextures = shadowTextures;
	}
}
