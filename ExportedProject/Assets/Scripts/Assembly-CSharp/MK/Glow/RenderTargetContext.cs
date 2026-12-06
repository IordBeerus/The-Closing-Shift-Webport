using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace MK.Glow
{
	internal static class RenderTargetContext
	{
		private static int _renderTargetCount;

		private static RenderTargetSetup[] _mrtBindingsLegacy;

		private static RenderTargetBinding[] _mrtBindingsSRP;

		internal static void SetRenderTargetContext(this CommandBuffer cmd, List<RenderTarget> renderTargets)
		{
			_renderTargetCount = renderTargets.Count - 1;
			for (int i = 0; i <= _renderTargetCount; i++)
			{
				_mrtBindingsSRP[_renderTargetCount].colorRenderTargets[i] = renderTargets[i].renderTargetIdentifier;
			}
			_mrtBindingsSRP[_renderTargetCount].depthRenderTarget = _mrtBindingsSRP[_renderTargetCount].colorRenderTargets[0];
			cmd.SetRenderTarget(_mrtBindingsSRP[_renderTargetCount], 0, CubemapFace.Unknown, -1);
		}

		internal static void SetRenderTargetContext(List<RenderTarget> renderTargets)
		{
			_renderTargetCount = renderTargets.Count - 1;
			for (int i = 0; i <= _renderTargetCount; i++)
			{
				_mrtBindingsLegacy[_renderTargetCount].color[i] = renderTargets[i].renderTexture.colorBuffer;
			}
			_mrtBindingsLegacy[_renderTargetCount].depth = renderTargets[_renderTargetCount].renderTexture.depthBuffer;
			Graphics.SetRenderTarget(_mrtBindingsLegacy[_renderTargetCount]);
		}

		static RenderTargetContext()
		{
			RenderTargetSetup[] array = new RenderTargetSetup[6];
			RenderTargetSetup renderTargetSetup = new RenderTargetSetup(new RenderBuffer[1], default, 0, CubemapFace.Unknown, new RenderBufferLoadAction[1] { RenderBufferLoadAction.DontCare }, new RenderBufferStoreAction[1], RenderBufferLoadAction.DontCare, RenderBufferStoreAction.Store)
			{
				depthSlice = -1
			};
			array[0] = renderTargetSetup;
			renderTargetSetup = new RenderTargetSetup(new RenderBuffer[2], default, 0, CubemapFace.Unknown, new RenderBufferLoadAction[2]
			{
				RenderBufferLoadAction.DontCare,
				RenderBufferLoadAction.DontCare
			}, new RenderBufferStoreAction[2], RenderBufferLoadAction.DontCare, RenderBufferStoreAction.Store)
			{
				depthSlice = -1
			};
			array[1] = renderTargetSetup;
			renderTargetSetup = new RenderTargetSetup(new RenderBuffer[3], default, 0, CubemapFace.Unknown, new RenderBufferLoadAction[3]
			{
				RenderBufferLoadAction.DontCare,
				RenderBufferLoadAction.DontCare,
				RenderBufferLoadAction.DontCare
			}, new RenderBufferStoreAction[3], RenderBufferLoadAction.DontCare, RenderBufferStoreAction.Store)
			{
				depthSlice = -1
			};
			array[2] = renderTargetSetup;
			renderTargetSetup = new RenderTargetSetup(new RenderBuffer[4], default, 0, CubemapFace.Unknown, new RenderBufferLoadAction[4]
			{
				RenderBufferLoadAction.DontCare,
				RenderBufferLoadAction.DontCare,
				RenderBufferLoadAction.DontCare,
				RenderBufferLoadAction.DontCare
			}, new RenderBufferStoreAction[4], RenderBufferLoadAction.DontCare, RenderBufferStoreAction.Store)
			{
				depthSlice = -1
			};
			array[3] = renderTargetSetup;
			renderTargetSetup = new RenderTargetSetup(new RenderBuffer[5], default, 0, CubemapFace.Unknown, new RenderBufferLoadAction[5]
			{
				RenderBufferLoadAction.DontCare,
				RenderBufferLoadAction.DontCare,
				RenderBufferLoadAction.DontCare,
				RenderBufferLoadAction.DontCare,
				RenderBufferLoadAction.DontCare
			}, new RenderBufferStoreAction[5], RenderBufferLoadAction.DontCare, RenderBufferStoreAction.Store)
			{
				depthSlice = -1
			};
			array[4] = renderTargetSetup;
			renderTargetSetup = new RenderTargetSetup(new RenderBuffer[6], default, 0, CubemapFace.Unknown, new RenderBufferLoadAction[6]
			{
				RenderBufferLoadAction.DontCare,
				RenderBufferLoadAction.DontCare,
				RenderBufferLoadAction.DontCare,
				RenderBufferLoadAction.DontCare,
				RenderBufferLoadAction.DontCare,
				RenderBufferLoadAction.DontCare
			}, new RenderBufferStoreAction[6], RenderBufferLoadAction.DontCare, RenderBufferStoreAction.Store)
			{
				depthSlice = -1
			};
			array[5] = renderTargetSetup;
			_mrtBindingsLegacy = array;
			_mrtBindingsSRP = new RenderTargetBinding[6]
			{
				new RenderTargetBinding(new RenderTargetIdentifier[1], new RenderBufferLoadAction[1] { RenderBufferLoadAction.DontCare }, new RenderBufferStoreAction[1], 0, RenderBufferLoadAction.DontCare, RenderBufferStoreAction.Store),
				new RenderTargetBinding(new RenderTargetIdentifier[2], new RenderBufferLoadAction[2]
				{
					RenderBufferLoadAction.DontCare,
					RenderBufferLoadAction.DontCare
				}, new RenderBufferStoreAction[2], 0, RenderBufferLoadAction.DontCare, RenderBufferStoreAction.Store),
				new RenderTargetBinding(new RenderTargetIdentifier[3], new RenderBufferLoadAction[3]
				{
					RenderBufferLoadAction.DontCare,
					RenderBufferLoadAction.DontCare,
					RenderBufferLoadAction.DontCare
				}, new RenderBufferStoreAction[3], 0, RenderBufferLoadAction.DontCare, RenderBufferStoreAction.Store),
				new RenderTargetBinding(new RenderTargetIdentifier[4], new RenderBufferLoadAction[4]
				{
					RenderBufferLoadAction.DontCare,
					RenderBufferLoadAction.DontCare,
					RenderBufferLoadAction.DontCare,
					RenderBufferLoadAction.DontCare
				}, new RenderBufferStoreAction[4], 0, RenderBufferLoadAction.DontCare, RenderBufferStoreAction.Store),
				new RenderTargetBinding(new RenderTargetIdentifier[5], new RenderBufferLoadAction[5]
				{
					RenderBufferLoadAction.DontCare,
					RenderBufferLoadAction.DontCare,
					RenderBufferLoadAction.DontCare,
					RenderBufferLoadAction.DontCare,
					RenderBufferLoadAction.DontCare
				}, new RenderBufferStoreAction[5], 0, RenderBufferLoadAction.DontCare, RenderBufferStoreAction.Store),
				new RenderTargetBinding(new RenderTargetIdentifier[6], new RenderBufferLoadAction[6]
				{
					RenderBufferLoadAction.DontCare,
					RenderBufferLoadAction.DontCare,
					RenderBufferLoadAction.DontCare,
					RenderBufferLoadAction.DontCare,
					RenderBufferLoadAction.DontCare,
					RenderBufferLoadAction.DontCare
				}, new RenderBufferStoreAction[6], 0, RenderBufferLoadAction.DontCare, RenderBufferStoreAction.Store)
			};
		}
	}
}
