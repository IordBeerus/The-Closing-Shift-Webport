using UnityEngine;
using UnityEngine.Rendering;

namespace MK.Glow
{
	internal sealed class MipBuffer
	{
		private RenderTarget[] _renderTargets = new RenderTarget[PipelineProperties.renderBufferSize];

		internal RenderTarget[] renderTargets => _renderTargets;

		public MipBuffer(string name, RenderPipeline renderPipeline)
		{
			if (renderPipeline == RenderPipeline.SRP)
			{
				for (int i = 0; i < PipelineProperties.renderBufferSize; i++)
				{
					_renderTargets[i].identifier = Shader.PropertyToID(name + i);
					_renderTargets[i].renderTargetIdentifier = new RenderTargetIdentifier(renderTargets[i].identifier, 0, CubemapFace.Unknown, -1);
				}
			}
			else
			{
				for (int j = 0; j < PipelineProperties.renderBufferSize; j++)
				{
					renderTargets[j].identifier = Shader.PropertyToID(name + j);
				}
			}
		}

		internal void CreateTemporary(RenderContext[] renderContext, int level, CommandBuffer cmd, RenderTextureFormat format, bool useComputeShaders, RenderPipeline renderPipeline)
		{
			if (renderPipeline == RenderPipeline.SRP)
			{
				cmd.GetTemporaryRT(renderTargets[level].identifier, renderContext[level].descriptor, FilterMode.Bilinear);
			}
			else
			{
				renderTargets[level].renderTexture = PipelineExtensions.GetTemporary(renderContext[level], format);
			}
		}

		internal void ClearTemporary(CommandBuffer cmd, int level, RenderPipeline renderPipeline)
		{
			if (renderPipeline == RenderPipeline.SRP)
			{
				cmd.ReleaseTemporaryRT(renderTargets[level].identifier);
			}
			else
			{
				RenderTexture.ReleaseTemporary(renderTargets[level].renderTexture);
			}
		}
	}
}
