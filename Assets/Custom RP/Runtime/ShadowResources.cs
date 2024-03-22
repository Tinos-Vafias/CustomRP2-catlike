using UnityEngine.Experimental.Rendering.RenderGraphModule;

public readonly ref struct ShadowResources
{
	public readonly TextureHandle directionalAtlas, otherAtlas;

	public readonly ComputeBufferHandle
		cascadeBuffer, directionalShadowMatricesBuffer, otherShadowDataBuffer;

	public ShadowResources(
		TextureHandle directionalAtlas,
		TextureHandle otherAtlas,
		ComputeBufferHandle cascadeBuffer,
		ComputeBufferHandle directionalShadowMatricesBuffer,
		ComputeBufferHandle otherShadowDataBuffer)
	{
		this.directionalAtlas = directionalAtlas;
		this.otherAtlas = otherAtlas;
		this.cascadeBuffer = cascadeBuffer;
		this.directionalShadowMatricesBuffer = directionalShadowMatricesBuffer;
		this.otherShadowDataBuffer = otherShadowDataBuffer;
	}
}
