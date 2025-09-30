using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;

public class CopyAttachmentsPass
{
	static readonly ProfilingSampler sampler = new("Copy Attachments");

	static readonly int
		colorCopyID = Shader.PropertyToID("_CameraColorTexture"),
		depthCopyID = Shader.PropertyToID("_CameraDepthTexture");

	bool isDepth;

	CameraRendererCopier copier;

	TextureHandle source;


	void Render(RasterGraphContext context)
	{
		copier.Copy(context.cmd, source, isDepth);
	}

	public static void Record(
		RenderGraph renderGraph,
		bool copyColor,
		bool copyDepth,
		CameraRendererCopier copier,
		in CameraRendererTextures textures)
	{
		if (copyColor)
		{
			Record(renderGraph, false, copier, textures);
		}
		if (copyDepth)
		{
			Record(renderGraph, true, copier, textures);
		}
	}

	static void Record(
		RenderGraph renderGraph,
		bool isDepth,
		CameraRendererCopier copier,
		in CameraRendererTextures textures)
	{
		using IRasterRenderGraphBuilder builder =
			renderGraph.AddRasterRenderPass(
				sampler.name, out CopyAttachmentsPass pass, sampler);

		pass.isDepth = isDepth;
		pass.copier = copier;
		
		TextureHandle target;
		int targetId;
		if (isDepth)
		{
			pass.source = textures.depthAttachment;
			target = textures.depthCopy;
			targetId = depthCopyID;
			builder.SetRenderAttachmentDepth(target, AccessFlags.WriteAll);
		}
		else
		{
			pass.source = textures.colorAttachment;
			target = textures.colorCopy;
			targetId = colorCopyID;
			builder.SetRenderAttachment(target, 0, AccessFlags.WriteAll);
		}
		builder.UseTexture(pass.source);
		builder.SetGlobalTextureAfterPass(target, targetId);
		builder.AllowGlobalStateModification(true);
		builder.AllowPassCulling(true);
		builder.SetRenderFunc<CopyAttachmentsPass>(
			static (pass, context) => pass.Render(context));
	}
}
