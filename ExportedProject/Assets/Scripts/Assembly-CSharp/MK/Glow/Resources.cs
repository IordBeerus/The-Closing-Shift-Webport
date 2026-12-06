using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace MK.Glow
{
	[Serializable]
	public sealed class Resources : ScriptableObject
	{
		[SerializeField]
		private Texture2D _lensSurfaceDirtTextureDefault;

		[SerializeField]
		private Texture2D _lensSurfaceDiffractionTextureDefault;

		[SerializeField]
		private Texture2D _lensFlareColorRampDefault;

		[SerializeField]
		private Shader _selectiveRenderShader;

		[SerializeField]
		private Shader _sm20Shader;

		[SerializeField]
		private Shader _sm25Shader;

		[SerializeField]
		private Shader _sm30Shader;

		[SerializeField]
		private Shader _sm35Shader;

		[SerializeField]
		private Shader _sm40Shader;

		[SerializeField]
		private Shader _sm40GeometryShader;

		[SerializeField]
		private ComputeShader _computeShader;

		[SerializeField]
		private ComputeShader _computeShaderGles;

		internal Texture2D lensSurfaceDirtTextureDefault => _lensSurfaceDirtTextureDefault;

		internal Texture2D lensSurfaceDiffractionTextureDefault => _lensSurfaceDiffractionTextureDefault;

		internal Texture2D lensFlareColorRampDefault => _lensFlareColorRampDefault;

		internal Shader selectiveRenderShader => _selectiveRenderShader;

		internal Shader sm20Shader => _sm20Shader;

		internal Shader sm25Shader => _sm25Shader;

		internal Shader sm30Shader => _sm30Shader;

		internal Shader sm35Shader => _sm35Shader;

		internal Shader sm40Shader => _sm40Shader;

		internal Shader sm40GeometryShader => _sm40GeometryShader;

		internal ComputeShader computeShader
		{
			get
			{
				if (SystemInfo.graphicsDeviceType != GraphicsDeviceType.OpenGLES3)
				{
					return _computeShader;
				}
				return _computeShaderGles;
			}
		}

		internal static void ResourcesNotAvailableWarning()
		{
			Debug.LogWarning("MK Glow resources asset couldn't be found. Effect will be skipped.");
		}

		internal static Resources LoadResourcesAsset()
		{
			return UnityEngine.Resources.Load<Resources>("MKGlowResources");
		}
	}
}
