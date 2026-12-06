using UnityEngine;
using UnityEngine.Rendering;

namespace MK.Glow
{
	internal abstract class CameraData
	{
		internal int width = 2;

		internal int height = 2;

		internal bool stereoEnabled;

		internal float aspect = 1f;

		internal Matrix4x4 worldToCameraMatrix = Matrix4x4.identity;

		internal bool overwriteDescriptor;

		internal TextureDimension overweriteDimension = TextureDimension.Tex2D;

		internal int overwriteVolumeDepth = 1;
	}
}
