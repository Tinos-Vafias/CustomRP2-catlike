using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;

public class SkyboxPass
{
	static readonly ProfilingSampler sampler = new("Skybox");

	RendererListHandle list;

	void Render(RasterGraphContext context)
	{
		context.cmd.DrawRendererList(list);
	}

	public static void Record(
		RenderGraph renderGraph,
		Camera camera,
		in CameraRendererTextures textures)
	{
		if (camera.clearFlags == CameraClearFlags.Skybox)
		{
			using IRasterRenderGraphBuilder builder =
				renderGraph.AddRasterRenderPass(
					sampler.name, out SkyboxPass pass, sampler);
			pass.list = renderGraph.CreateSkyboxRendererList(camera);
			builder.UseRendererList(pass.list);
			builder.AllowPassCulling(false);
			builder.SetRenderAttachment(
				textures.colorAttachment, 0, AccessFlags.ReadWrite);
			builder.SetRenderAttachmentDepth(
				textures.depthAttachment, AccessFlags.Read);
			builder.SetRenderFunc<SkyboxPass>(
				static (pass, context) => pass.Render(context));
		}
	}
}
