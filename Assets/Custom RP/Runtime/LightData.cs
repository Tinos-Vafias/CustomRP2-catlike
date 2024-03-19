using UnityEngine.Experimental.Rendering.RenderGraphModule;

public readonly ref struct LightData
{
	public readonly ComputeBufferHandle otherLightDataBuffer;
	
	public readonly ShadowTextures shadowTextures;

	public LightData(
		ComputeBufferHandle otherLightDataBuffer,
		ShadowTextures shadowTextures)
	{
		this.otherLightDataBuffer = otherLightDataBuffer;
		this.shadowTextures = shadowTextures;
	}
}
