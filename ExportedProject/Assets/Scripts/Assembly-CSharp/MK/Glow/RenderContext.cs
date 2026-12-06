using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.XR;

namespace MK.Glow
{
	internal sealed class RenderContext : IDimension
	{
		private RenderTextureDescriptor _descriptor;

		public RenderTextureDescriptor descriptor => _descriptor;

		public RenderDimension renderDimension => new RenderDimension(_descriptor.width, _descriptor.height);

		public bool enableRandomWrite => _descriptor.enableRandomWrite;

		public int width => _descriptor.width;

		public int height => _descriptor.height;

		internal RenderContext()
		{
			_descriptor = (XRSettings.enabled ? XRSettings.eyeTextureDesc : default(RenderTextureDescriptor));
			_descriptor.msaaSamples = 1;
			_descriptor.useMipMap = false;
			_descriptor.autoGenerateMips = false;
			_descriptor.shadowSamplingMode = ShadowSamplingMode.None;
			_descriptor.mipCount = 1;
		}

		internal void SinglePassStereoAdjustWidth(bool stereoEnabled)
		{
			_descriptor.width = ((stereoEnabled && PipelineProperties.singlePassStereoDoubleWideEnabled) ? (_descriptor.width * 2) : _descriptor.width);
		}

		internal void UpdateRenderContext(CameraData cameraData, RenderTextureFormat format, int depthBufferBits, bool enableRandomWrite, RenderDimension dimension)
		{
			if (cameraData.overwriteDescriptor)
			{
				_descriptor.dimension = cameraData.overweriteDimension;
				_descriptor.vrUsage = (cameraData.stereoEnabled ? XRSettings.eyeTextureDesc.vrUsage : VRTextureUsage.None);
				_descriptor.volumeDepth = cameraData.overwriteVolumeDepth;
			}
			else
			{
				_descriptor.dimension = (cameraData.stereoEnabled ? XRSettings.eyeTextureDesc.dimension : TextureDimension.Tex2D);
				_descriptor.vrUsage = (cameraData.stereoEnabled ? XRSettings.eyeTextureDesc.vrUsage : VRTextureUsage.None);
				_descriptor.volumeDepth = ((!cameraData.stereoEnabled) ? 1 : XRSettings.eyeTextureDesc.volumeDepth);
			}
			_descriptor.colorFormat = format;
			_descriptor.depthBufferBits = depthBufferBits;
			_descriptor.enableRandomWrite = enableRandomWrite;
			_descriptor.width = dimension.width;
			_descriptor.height = dimension.height;
			_descriptor.memoryless = RenderTextureMemoryless.None;
			_descriptor.sRGB = true;
		}
	}
}
