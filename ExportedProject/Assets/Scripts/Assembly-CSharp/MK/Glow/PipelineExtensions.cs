using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace MK.Glow
{
	internal static class PipelineExtensions
	{
		private static Mesh _screenMesh;

		private static Mesh screenMesh
		{
			get
			{
				if (_screenMesh == null)
				{
					_screenMesh = new Mesh
					{
						name = "MKGlowScreenMesh"
					};
					_screenMesh.SetVertices(new List<Vector3>
					{
						new Vector3(-1f, -1f, 0f),
						new Vector3(3f, -1f, 0f),
						new Vector3(-1f, 3f, 0f)
					});
					_screenMesh.SetIndices(new int[3] { 0, 1, 2 }, MeshTopology.Triangles, 0, calculateBounds: false);
					_screenMesh.UploadMeshData(markNoLongerReadable: false);
				}
				return _screenMesh;
			}
		}

		internal static void SetKeyword(this CommandBuffer cmd, string keyword, bool enable)
		{
			if (enable)
			{
				cmd.EnableShaderKeyword(keyword);
			}
			else
			{
				cmd.DisableShaderKeyword(keyword);
			}
		}

		internal static void SetKeyword(string keyword, bool enable)
		{
			if (enable)
			{
				Shader.EnableKeyword(keyword);
			}
			else
			{
				Shader.DisableKeyword(keyword);
			}
		}

		internal static void Draw(this CommandBuffer cmd, List<RenderTarget> destinations, Material material, bool useGeometryShader, int pass, Rect viewport)
		{
			cmd.SetRenderTargetContext(destinations);
			cmd.SetViewport(viewport);
			if (useGeometryShader)
			{
				cmd.DrawProcedural(Matrix4x4.identity, material, pass, MeshTopology.Points, 1);
			}
			else
			{
				cmd.DrawMesh(screenMesh, Matrix4x4.identity, material, 0, pass);
			}
		}

		internal static void Draw(List<RenderTarget> destinations, Material material, bool useGeometryShader, int pass)
		{
			RenderTargetContext.SetRenderTargetContext(destinations);
			if (useGeometryShader)
			{
				material.SetPass(pass);
				Graphics.DrawProceduralNow(MeshTopology.Points, 1);
			}
			else
			{
				material.SetPass(pass);
				Graphics.DrawMeshNow(screenMesh, Vector3.zero, Quaternion.identity);
			}
		}

		internal static void Draw(this CommandBuffer cmd, List<RenderTarget> destinations, ComputeShader computeShader, int kernelIndex, RenderDimension computeThreadGroups)
		{
			cmd.DispatchCompute(computeShader, kernelIndex, computeThreadGroups.width, computeThreadGroups.height, 1);
		}

		internal static void Draw(List<RenderTarget> destinations, ComputeShader computeShader, int kernelIndex, RenderDimension computeThreadGroups)
		{
			computeShader.Dispatch(kernelIndex, computeThreadGroups.width, computeThreadGroups.height, 1);
		}

		private static int SinglePassStereoDownscale(bool cameraIsStereo, int size, int scale)
		{
			if (!cameraIsStereo || !PipelineProperties.singlePassStereoDoubleWideEnabled || size / 2 % 2 <= 0)
			{
				return size / scale;
			}
			return 1 + size / scale;
		}

		internal static void UpdateMipRenderContext(this CameraData cameraData, RenderContext[] renderContexts, RenderDimension rawDimension, int levels, RenderTextureFormat format, int depthBufferBits, bool enableRandomWrite)
		{
			for (int i = 0; i < levels; i++)
			{
				renderContexts[i].UpdateRenderContext(cameraData, format, depthBufferBits, enableRandomWrite, rawDimension);
				rawDimension.width = Mathf.Max(SinglePassStereoDownscale(cameraData.stereoEnabled, rawDimension.width, 2), 1);
				rawDimension.height = Mathf.Max(rawDimension.height / 2, 1);
			}
		}

		internal static RenderTexture GetTemporary(RenderContext renderContext, RenderTextureFormat format)
		{
			return RenderTexture.GetTemporary(renderContext.descriptor);
		}
	}
}
