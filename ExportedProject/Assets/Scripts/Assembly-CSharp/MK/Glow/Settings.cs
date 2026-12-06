using UnityEngine;

namespace MK.Glow
{
	internal abstract class Settings
	{
		protected bool _allowGeometryShaders;

		protected bool _allowComputeShaders;

		protected RenderPriority _renderPriority;

		protected DebugView _debugView;

		protected Quality _quality;

		protected AntiFlickerMode _antiFlickerMode;

		protected Workflow _workflow;

		protected LayerMask _selectiveRenderLayerMask;

		protected float _anamorphicRatio;

		protected float _lumaScale;

		protected float _blooming;

		protected MinMaxRange _bloomThreshold;

		protected float _bloomScattering;

		protected float _bloomIntensity;

		protected bool _allowLensSurface;

		protected Texture2D _lensSurfaceDirtTexture;

		protected float _lensSurfaceDirtIntensity;

		protected Texture2D _lensSurfaceDirtDistortionTexture;

		protected float _lensSurfaceDirtDistortion;

		protected Texture2D _lensSurfaceDiffractionTexture;

		protected float _lensSurfaceDiffractionIntensity;

		protected bool _allowLensFlare;

		protected LensFlareStyle _lensFlareStyle;

		protected float _lensFlareGhostFade;

		protected float _lensFlareGhostIntensity;

		protected MinMaxRange _lensFlareThreshold;

		protected float _lensFlareScattering;

		protected Texture2D _lensFlareColorRamp;

		protected float _lensFlareChromaticAberration;

		protected int _lensFlareGhostCount;

		protected float _lensFlareGhostDispersal;

		protected float _lensFlareHaloFade;

		protected float _lensFlareHaloIntensity;

		protected float _lensFlareHaloSize;

		protected bool _allowGlare;

		protected float _glareBlend;

		protected float _glareIntensity;

		protected float _glareAngle;

		protected MinMaxRange _glareThreshold;

		protected int _glareStreaks;

		protected float _glareScattering;

		protected GlareStyle _glareStyle;

		protected float _glareSample0Scattering;

		protected float _glareSample0Angle;

		protected float _glareSample0Intensity;

		protected float _glareSample0Offset;

		protected float _glareSample1Scattering;

		protected float _glareSample1Angle;

		protected float _glareSample1Intensity;

		protected float _glareSample1Offset;

		protected float _glareSample2Scattering;

		protected float _glareSample2Angle;

		protected float _glareSample2Intensity;

		protected float _glareSample2Offset;

		protected float _glareSample3Scattering;

		protected float _glareSample3Angle;

		protected float _glareSample3Intensity;

		protected float _glareSample3Offset;

		internal bool allowGeometryShaders
		{
			get
			{
				return _allowGeometryShaders;
			}
			set
			{
				_allowGeometryShaders = value;
			}
		}

		internal bool allowComputeShaders
		{
			get
			{
				return _allowComputeShaders;
			}
			set
			{
				_allowComputeShaders = value;
			}
		}

		internal RenderPriority renderPriority
		{
			get
			{
				return _renderPriority;
			}
			set
			{
				_renderPriority = value;
			}
		}

		internal DebugView debugView
		{
			get
			{
				return _debugView;
			}
			set
			{
				_debugView = value;
			}
		}

		internal Quality quality
		{
			get
			{
				return _quality;
			}
			set
			{
				_quality = value;
			}
		}

		internal AntiFlickerMode antiFlickerMode
		{
			get
			{
				return _antiFlickerMode;
			}
			set
			{
				_antiFlickerMode = value;
			}
		}

		internal Workflow workflow
		{
			get
			{
				return _workflow;
			}
			set
			{
				_workflow = value;
			}
		}

		internal LayerMask selectiveRenderLayerMask
		{
			get
			{
				return _selectiveRenderLayerMask;
			}
			set
			{
				_selectiveRenderLayerMask = value;
			}
		}

		internal float anamorphicRatio
		{
			get
			{
				return _anamorphicRatio;
			}
			set
			{
				_anamorphicRatio = Mathf.Clamp(value, -1f, 1f);
			}
		}

		internal float lumaScale
		{
			get
			{
				return _lumaScale;
			}
			set
			{
				_lumaScale = Mathf.Clamp01(value);
			}
		}

		internal float blooming
		{
			get
			{
				return _blooming;
			}
			set
			{
				_blooming = Mathf.Clamp01(value);
			}
		}

		internal MinMaxRange bloomThreshold
		{
			get
			{
				return _bloomThreshold;
			}
			set
			{
				_bloomThreshold = value;
			}
		}

		internal float bloomScattering
		{
			get
			{
				return _bloomScattering;
			}
			set
			{
				_bloomScattering = Mathf.Clamp(value, 0f, 10f);
			}
		}

		internal float bloomIntensity
		{
			get
			{
				return _bloomIntensity;
			}
			set
			{
				_bloomIntensity = Mathf.Max(0f, value);
			}
		}

		internal bool allowLensSurface
		{
			get
			{
				return _allowLensSurface;
			}
			set
			{
				_allowLensSurface = value;
			}
		}

		internal Texture2D lensSurfaceDirtTexture
		{
			get
			{
				return _lensSurfaceDirtTexture;
			}
			set
			{
				_lensSurfaceDirtTexture = value;
			}
		}

		internal float lensSurfaceDirtIntensity
		{
			get
			{
				return _lensSurfaceDirtIntensity;
			}
			set
			{
				_lensSurfaceDirtIntensity = Mathf.Max(0f, value);
			}
		}

		internal Texture2D lensSurfaceDirtDistortionTexture
		{
			get
			{
				return _lensSurfaceDirtDistortionTexture;
			}
			set
			{
				_lensSurfaceDirtDistortionTexture = value;
			}
		}

		internal float lensSurfaceDirtDistortion
		{
			get
			{
				return _lensSurfaceDirtDistortion;
			}
			set
			{
				_lensSurfaceDirtDistortion = Mathf.Max(0f, value);
			}
		}

		internal Texture2D lensSurfaceDiffractionTexture
		{
			get
			{
				return _lensSurfaceDiffractionTexture;
			}
			set
			{
				_lensSurfaceDiffractionTexture = value;
			}
		}

		internal float lensSurfaceDiffractionIntensity
		{
			get
			{
				return _lensSurfaceDiffractionIntensity;
			}
			set
			{
				_lensSurfaceDiffractionIntensity = Mathf.Max(0f, value);
			}
		}

		internal bool allowLensFlare
		{
			get
			{
				return _allowLensFlare;
			}
			set
			{
				_allowLensFlare = value;
			}
		}

		internal LensFlareStyle lensFlareStyle
		{
			get
			{
				return _lensFlareStyle;
			}
			set
			{
				_lensFlareStyle = value;
			}
		}

		internal float lensFlareGhostFade
		{
			get
			{
				return _lensFlareGhostFade;
			}
			set
			{
				_lensFlareGhostFade = Mathf.Max(0f, value);
			}
		}

		internal float lensFlareGhostIntensity
		{
			get
			{
				return _lensFlareGhostIntensity;
			}
			set
			{
				_lensFlareGhostIntensity = Mathf.Max(0f, value);
			}
		}

		internal MinMaxRange lensFlareThreshold
		{
			get
			{
				return _lensFlareThreshold;
			}
			set
			{
				_lensFlareThreshold = value;
			}
		}

		internal float lensFlareScattering
		{
			get
			{
				return _lensFlareScattering;
			}
			set
			{
				_lensFlareScattering = Mathf.Clamp(value, 0f, 10f);
			}
		}

		internal Texture2D lensFlareColorRamp
		{
			get
			{
				return _lensFlareColorRamp;
			}
			set
			{
				_lensFlareColorRamp = value;
			}
		}

		internal float lensFlareChromaticAberration
		{
			get
			{
				return _lensFlareChromaticAberration;
			}
			set
			{
				_lensFlareChromaticAberration = value;
			}
		}

		internal int lensFlareGhostCount
		{
			get
			{
				return _lensFlareGhostCount;
			}
			set
			{
				_lensFlareGhostCount = Mathf.Clamp(value, 0, 5);
			}
		}

		internal float lensFlareGhostDispersal
		{
			get
			{
				return _lensFlareGhostDispersal;
			}
			set
			{
				_lensFlareGhostDispersal = Mathf.Clamp(value, -1f, 1f);
			}
		}

		internal float lensFlareHaloFade
		{
			get
			{
				return _lensFlareHaloFade;
			}
			set
			{
				_lensFlareHaloFade = Mathf.Max(0f, value);
			}
		}

		internal float lensFlareHaloIntensity
		{
			get
			{
				return _lensFlareHaloIntensity;
			}
			set
			{
				_lensFlareHaloIntensity = Mathf.Max(0f, value);
			}
		}

		internal float lensFlareHaloSize
		{
			get
			{
				return _lensFlareHaloSize;
			}
			set
			{
				_lensFlareHaloSize = Mathf.Clamp01(value);
			}
		}

		internal bool allowGlare
		{
			get
			{
				return _allowGlare;
			}
			set
			{
				_allowGlare = value;
			}
		}

		internal float glareBlend
		{
			get
			{
				return _glareBlend;
			}
			set
			{
				_glareBlend = Mathf.Clamp01(value);
			}
		}

		internal float glareIntensity
		{
			get
			{
				return _glareIntensity;
			}
			set
			{
				_glareIntensity = Mathf.Max(0f, value);
			}
		}

		internal float glareAngle
		{
			get
			{
				return _glareAngle;
			}
			set
			{
				_glareAngle = Mathf.Clamp(value, 0f, 360f);
			}
		}

		internal MinMaxRange glareThreshold
		{
			get
			{
				return _glareThreshold;
			}
			set
			{
				_glareThreshold = value;
			}
		}

		internal int glareStreaks
		{
			get
			{
				return _glareStreaks;
			}
			set
			{
				_glareStreaks = Mathf.Clamp(value, 1, 4);
			}
		}

		internal float glareScattering
		{
			get
			{
				return _glareScattering;
			}
			set
			{
				_glareScattering = Mathf.Max(0f, value);
			}
		}

		internal GlareStyle glareStyle
		{
			get
			{
				return _glareStyle;
			}
			set
			{
				_glareStyle = value;
			}
		}

		internal float glareSample0Scattering
		{
			get
			{
				return _glareSample0Scattering;
			}
			set
			{
				_glareSample0Scattering = value;
			}
		}

		internal float glareSample0Angle
		{
			get
			{
				return _glareSample0Angle;
			}
			set
			{
				_glareSample0Angle = value;
			}
		}

		internal float glareSample0Intensity
		{
			get
			{
				return _glareSample0Intensity;
			}
			set
			{
				_glareSample0Intensity = Mathf.Max(0f, value);
			}
		}

		internal float glareSample0Offset
		{
			get
			{
				return _glareSample0Offset;
			}
			set
			{
				_glareSample0Offset = value;
			}
		}

		internal float glareSample1Scattering
		{
			get
			{
				return _glareSample1Scattering;
			}
			set
			{
				_glareSample1Scattering = value;
			}
		}

		internal float glareSample1Angle
		{
			get
			{
				return _glareSample1Angle;
			}
			set
			{
				_glareSample1Angle = value;
			}
		}

		internal float glareSample1Intensity
		{
			get
			{
				return _glareSample1Intensity;
			}
			set
			{
				_glareSample1Intensity = Mathf.Max(0f, value);
			}
		}

		internal float glareSample1Offset
		{
			get
			{
				return _glareSample1Offset;
			}
			set
			{
				_glareSample1Offset = value;
			}
		}

		internal float glareSample2Scattering
		{
			get
			{
				return _glareSample2Scattering;
			}
			set
			{
				_glareSample2Scattering = value;
			}
		}

		internal float glareSample2Angle
		{
			get
			{
				return _glareSample2Angle;
			}
			set
			{
				_glareSample2Angle = value;
			}
		}

		internal float glareSample2Intensity
		{
			get
			{
				return _glareSample2Intensity;
			}
			set
			{
				_glareSample2Intensity = Mathf.Max(0f, value);
			}
		}

		internal float glareSample2Offset
		{
			get
			{
				return _glareSample2Offset;
			}
			set
			{
				_glareSample2Offset = value;
			}
		}

		internal float glareSample3Scattering
		{
			get
			{
				return _glareSample3Scattering;
			}
			set
			{
				_glareSample3Scattering = value;
			}
		}

		internal float glareSample3Angle
		{
			get
			{
				return _glareSample3Angle;
			}
			set
			{
				_glareSample3Angle = value;
			}
		}

		internal float glareSample3Intensity
		{
			get
			{
				return _glareSample3Intensity;
			}
			set
			{
				_glareSample3Intensity = Mathf.Max(0f, value);
			}
		}

		internal float glareSample3Offset
		{
			get
			{
				return _glareSample3Offset;
			}
			set
			{
				_glareSample3Offset = value;
			}
		}

		internal void SetLensFlarePreset(LensFlareStyle lensFlareStyle)
		{
			switch (lensFlareStyle)
			{
			case LensFlareStyle.Average:
				lensFlareGhostFade = 7.5f;
				lensFlareGhostCount = 3;
				lensFlareGhostDispersal = 0.67f;
				lensFlareHaloFade = 7.5f;
				lensFlareHaloSize = 0.5f;
				break;
			case LensFlareStyle.MultiAverage:
				lensFlareGhostFade = 7.5f;
				lensFlareGhostCount = 4;
				lensFlareGhostDispersal = 0.4f;
				lensFlareHaloFade = 7.5f;
				lensFlareHaloSize = 0.5f;
				break;
			case LensFlareStyle.Old:
				lensFlareGhostFade = 7.5f;
				lensFlareGhostCount = 3;
				lensFlareGhostDispersal = -1f;
				lensFlareHaloFade = 7.5f;
				lensFlareHaloSize = 0.5f;
				break;
			case LensFlareStyle.OldFocused:
				lensFlareGhostFade = 7.5f;
				lensFlareGhostCount = 3;
				lensFlareGhostDispersal = -0.75f;
				lensFlareHaloFade = 7.5f;
				lensFlareHaloSize = 0.2f;
				break;
			case LensFlareStyle.Distorted:
				lensFlareGhostFade = 7.5f;
				lensFlareGhostCount = 3;
				lensFlareGhostDispersal = 0.62f;
				lensFlareHaloFade = 7.5f;
				lensFlareHaloSize = 0.56f;
				break;
			}
		}

		internal void SetGlarePreset(GlareStyle glareStyle)
		{
			switch (glareStyle)
			{
			case GlareStyle.Line:
				glareStreaks = 1;
				glareSample0Angle = 90f;
				glareSample0Scattering = 5f;
				glareSample0Offset = 0f;
				glareSample0Intensity = 1f;
				break;
			case GlareStyle.Tri:
				glareStreaks = 3;
				glareSample0Angle = 0f;
				glareSample0Scattering = 2.5f;
				glareSample0Offset = 2.5f;
				glareSample0Intensity = 1f;
				glareSample1Angle = 120f;
				glareSample1Scattering = 2.5f;
				glareSample1Offset = 2.5f;
				glareSample1Intensity = 1f;
				glareSample2Angle = 240f;
				glareSample2Scattering = 2.5f;
				glareSample2Offset = 2.5f;
				glareSample2Intensity = 1f;
				break;
			case GlareStyle.Cross:
				glareStreaks = 2;
				glareSample0Angle = 45f;
				glareSample0Scattering = 5f;
				glareSample0Offset = 0f;
				glareSample0Intensity = 1f;
				glareSample1Angle = 135f;
				glareSample1Scattering = 5f;
				glareSample1Offset = 0f;
				glareSample1Intensity = 1f;
				break;
			default:
				glareStreaks = 2;
				glareSample0Angle = 60f;
				glareSample0Scattering = 5f;
				glareSample0Offset = 0f;
				glareSample0Intensity = 1f;
				glareSample1Angle = 120f;
				glareSample1Scattering = 5f;
				glareSample1Offset = 0f;
				glareSample1Intensity = 1f;
				break;
			case GlareStyle.Star:
				glareStreaks = 3;
				glareSample0Angle = 0f;
				glareSample0Scattering = 5f;
				glareSample0Offset = 0f;
				glareSample0Intensity = 1f;
				glareSample1Angle = 60f;
				glareSample1Scattering = 5f;
				glareSample1Offset = 0f;
				glareSample1Intensity = 1f;
				glareSample2Angle = 120f;
				glareSample2Scattering = 5f;
				glareSample2Offset = 0f;
				glareSample2Intensity = 1f;
				break;
			case GlareStyle.Flake:
				glareStreaks = 4;
				glareSample0Angle = 45f;
				glareSample0Scattering = 5f;
				glareSample0Offset = 0f;
				glareSample0Intensity = 1f;
				glareSample1Angle = 90f;
				glareSample1Scattering = 5f;
				glareSample1Offset = 0f;
				glareSample1Intensity = 1f;
				glareSample2Angle = 135f;
				glareSample2Scattering = 5f;
				glareSample2Offset = 0f;
				glareSample2Intensity = 1f;
				glareSample3Angle = 180f;
				glareSample3Scattering = 5f;
				glareSample3Offset = 0f;
				glareSample3Intensity = 1f;
				break;
			case GlareStyle.Custom:
				break;
			}
		}
	}
}
