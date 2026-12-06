using UnityEngine;
using UnityEngine.Rendering;

namespace MK.Glow
{
	public static class Compatibility
	{
		private static readonly bool _defaultHDRFormatSupported = SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.DefaultHDR);

		private static readonly bool _11R11G10BFormatSupported = SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.RGB111110Float);

		private static readonly bool _2A10R10G10BFormatSupported = SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.ARGB2101010);

		public static readonly bool IsSupported = _11R11G10BFormatSupported || _2A10R10G10BFormatSupported || (_defaultHDRFormatSupported ? true : false);

		public static bool CheckGeometryShaderSupport()
		{
			bool flag = false;
			switch (SystemInfo.graphicsDeviceType)
			{
			case GraphicsDeviceType.Direct3D11:
			case GraphicsDeviceType.PlayStation4:
			case GraphicsDeviceType.XboxOne:
			case GraphicsDeviceType.OpenGLCore:
			case GraphicsDeviceType.Direct3D12:
			case GraphicsDeviceType.Vulkan:
			case GraphicsDeviceType.XboxOneD3D12:
				flag = true;
				break;
			default:
				flag = false;
				break;
			}
			RuntimePlatform platform = Application.platform;
			if ((uint)platform <= 1u || platform == RuntimePlatform.IPhonePlayer || platform == RuntimePlatform.tvOS)
			{
				flag = false;
			}
			return (SystemInfo.graphicsShaderLevel >= 40) & flag;
		}

		public static bool CheckComputeShaderSupport()
		{
			bool flag = false;
			switch (SystemInfo.graphicsDeviceType)
			{
			case GraphicsDeviceType.Direct3D11:
			case GraphicsDeviceType.PlayStation4:
			case GraphicsDeviceType.XboxOne:
			case GraphicsDeviceType.OpenGLCore:
			case GraphicsDeviceType.Direct3D12:
			case GraphicsDeviceType.Vulkan:
			case GraphicsDeviceType.Switch:
			case GraphicsDeviceType.XboxOneD3D12:
				flag = true;
				break;
			default:
				flag = false;
				break;
			}
			return SystemInfo.supportsComputeShaders & flag;
		}

		public static bool CheckLensFlareFeatureSupport()
		{
			bool flag;
			switch (SystemInfo.graphicsDeviceType)
			{
			case GraphicsDeviceType.Direct3D11:
			case GraphicsDeviceType.OpenGLES3:
			case GraphicsDeviceType.PlayStation4:
			case GraphicsDeviceType.XboxOne:
			case GraphicsDeviceType.Metal:
			case GraphicsDeviceType.OpenGLCore:
			case GraphicsDeviceType.Direct3D12:
			case GraphicsDeviceType.Vulkan:
			case GraphicsDeviceType.Switch:
			case GraphicsDeviceType.XboxOneD3D12:
				flag = true;
				break;
			default:
				flag = false;
				break;
			}
			if ((SystemInfo.graphicsShaderLevel >= 30 && SystemInfo.supportedRenderTargetCount >= 2) & flag)
			{
				return !PipelineProperties.singlePassStereoInstancedEnabled;
			}
			return false;
		}

		public static bool CheckGlareFeatureSupport()
		{
			bool flag;
			switch (SystemInfo.graphicsDeviceType)
			{
			case GraphicsDeviceType.Direct3D11:
			case GraphicsDeviceType.PlayStation4:
			case GraphicsDeviceType.XboxOne:
			case GraphicsDeviceType.Metal:
			case GraphicsDeviceType.OpenGLCore:
			case GraphicsDeviceType.Direct3D12:
			case GraphicsDeviceType.Vulkan:
			case GraphicsDeviceType.Switch:
			case GraphicsDeviceType.XboxOneD3D12:
				flag = true;
				break;
			default:
				flag = false;
				break;
			}
			if ((SystemInfo.graphicsShaderLevel >= 40 && SystemInfo.supportedRenderTargetCount >= 6) & flag)
			{
				return !PipelineProperties.singlePassStereoInstancedEnabled;
			}
			return false;
		}

		internal static RenderTextureFormat CheckSupportedRenderTextureFormat()
		{
			if (!_11R11G10BFormatSupported)
			{
				if (!_2A10R10G10BFormatSupported)
				{
					if (!_defaultHDRFormatSupported)
					{
						return RenderTextureFormat.Default;
					}
					return RenderTextureFormat.DefaultHDR;
				}
				return RenderTextureFormat.ARGB2101010;
			}
			return RenderTextureFormat.RGB111110Float;
		}
	}
}
