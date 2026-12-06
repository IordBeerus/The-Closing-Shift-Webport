using UnityEngine;

namespace MK.Glow.LWRP
{
	internal class CameraDataPPSv2 : CameraData
	{
		public static implicit operator CameraDataPPSv2(Camera input)
		{
			return new CameraDataPPSv2
			{
				width = input.pixelWidth,
				height = input.pixelHeight,
				stereoEnabled = input.stereoEnabled,
				aspect = input.aspect,
				worldToCameraMatrix = input.worldToCameraMatrix
			};
		}
	}
}
