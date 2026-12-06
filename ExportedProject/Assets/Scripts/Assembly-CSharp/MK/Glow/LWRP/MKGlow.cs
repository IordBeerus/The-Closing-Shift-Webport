using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.PostProcessing;

namespace MK.Glow.LWRP
{
	[Serializable]
	[PostProcess(typeof(MKGlowRenderer), PostProcessEvent.BeforeStack, "MK/MKGlow", true)]
	public sealed class MKGlow : PostProcessEffectSettings
	{
		[Serializable]
		public sealed class RenderPriorityParameter : ParameterOverride<RenderPriority>
		{
			public override void Interp(RenderPriority from, RenderPriority to, float t)
			{
				value = ((t > 0f) ? to : from);
			}
		}

		[Serializable]
		public sealed class Texture2DParameter : ParameterOverride<Texture2D>
		{
			public override void Interp(Texture2D from, Texture2D to, float t)
			{
				value = ((t > 0f) ? to : from);
			}
		}

		[Serializable]
		public sealed class DebugViewParameter : ParameterOverride<DebugView>
		{
			public override void Interp(DebugView from, DebugView to, float t)
			{
				value = ((t > 0f) ? to : from);
			}
		}

		[Serializable]
		public sealed class QualityParameter : ParameterOverride<Quality>
		{
			public override void Interp(Quality from, Quality to, float t)
			{
				value = ((t > 0f) ? to : from);
			}
		}

		[Serializable]
		public sealed class AntiFlickerModeParameter : ParameterOverride<AntiFlickerMode>
		{
			public override void Interp(AntiFlickerMode from, AntiFlickerMode to, float t)
			{
				value = ((t > 0f) ? to : from);
			}
		}

		[Serializable]
		public sealed class WorkflowParameter : ParameterOverride<Workflow>
		{
			public override void Interp(Workflow from, Workflow to, float t)
			{
				value = ((t > 0f) ? to : from);
			}
		}

		[Serializable]
		public sealed class LayerMaskParameter : ParameterOverride<LayerMask>
		{
			public override void Interp(LayerMask from, LayerMask to, float t)
			{
				value = ((t > 0f) ? to : from);
			}
		}

		[Serializable]
		public sealed class MinMaxRangeParameter : ParameterOverride<MinMaxRange>
		{
			public override void Interp(MinMaxRange from, MinMaxRange to, float t)
			{
				value.minValue = Mathf.Lerp(from.minValue, to.minValue, t);
				value.maxValue = Mathf.Lerp(from.maxValue, to.maxValue, t);
			}
		}

		[Serializable]
		public sealed class GlareStyleParameter : ParameterOverride<GlareStyle>
		{
			public override void Interp(GlareStyle from, GlareStyle to, float t)
			{
				value = ((t > 0f) ? to : from);
			}
		}

		[Serializable]
		public sealed class LensFlareStyleParameter : ParameterOverride<LensFlareStyle>
		{
			public override void Interp(LensFlareStyle from, LensFlareStyle to, float t)
			{
				value = ((t > 0f) ? to : from);
			}
		}

		public BoolParameter allowGeometryShaders = new BoolParameter
		{
			value = true
		};

		public BoolParameter allowComputeShaders = new BoolParameter
		{
			value = true
		};

		public RenderPriorityParameter renderPriority = new RenderPriorityParameter
		{
			value = RenderPriority.Balanced
		};

		public DebugViewParameter debugView = new DebugViewParameter
		{
			value = DebugView.None
		};

		public QualityParameter quality = new QualityParameter
		{
			value = Quality.High
		};

		public AntiFlickerModeParameter antiFlickerMode = new AntiFlickerModeParameter
		{
			value = AntiFlickerMode.Balanced
		};

		public WorkflowParameter workflow = new WorkflowParameter
		{
			value = Workflow.Threshold
		};

		public LayerMaskParameter selectiveRenderLayerMask = new LayerMaskParameter
		{
			value = -1
		};

		[Range(-1f, 1f)]
		public FloatParameter anamorphicRatio = new FloatParameter
		{
			value = 0f
		};

		[Range(0f, 1f)]
		public FloatParameter lumaScale = new FloatParameter
		{
			value = 0.5f
		};

		[Range(0f, 1f)]
		public FloatParameter blooming = new FloatParameter
		{
			value = 0f
		};

		[MinMaxRange(0f, 10f)]
		public MinMaxRangeParameter bloomThreshold = new MinMaxRangeParameter
		{
			value = new MinMaxRange(1.25f, 10f)
		};

		[Range(1f, 10f)]
		public FloatParameter bloomScattering = new FloatParameter
		{
			value = 7f
		};

		public FloatParameter bloomIntensity = new FloatParameter
		{
			value = 0f
		};

		public BoolParameter allowLensSurface = new BoolParameter
		{
			overrideState = true,
			value = false
		};

		public Texture2DParameter lensSurfaceDirtTexture = new Texture2DParameter();

		public FloatParameter lensSurfaceDirtIntensity = new FloatParameter
		{
			value = 0f
		};

		public Texture2DParameter lensSurfaceDiffractionTexture = new Texture2DParameter();

		public FloatParameter lensSurfaceDiffractionIntensity = new FloatParameter
		{
			value = 0f
		};

		public BoolParameter allowLensFlare = new BoolParameter
		{
			overrideState = true,
			value = false
		};

		public LensFlareStyleParameter lensFlareStyle = new LensFlareStyleParameter
		{
			value = LensFlareStyle.Average
		};

		[Range(0f, 25f)]
		public FloatParameter lensFlareGhostFade = new FloatParameter
		{
			value = 10f
		};

		public FloatParameter lensFlareGhostIntensity = new FloatParameter
		{
			value = 0f
		};

		[MinMaxRange(0f, 10f)]
		public MinMaxRangeParameter lensFlareThreshold = new MinMaxRangeParameter
		{
			value = new MinMaxRange(1.3f, 10f)
		};

		[Range(0f, 8f)]
		public FloatParameter lensFlareScattering = new FloatParameter
		{
			value = 5f
		};

		public Texture2DParameter lensFlareColorRamp = new Texture2DParameter();

		[Range(-100f, 100f)]
		public FloatParameter lensFlareChromaticAberration = new FloatParameter
		{
			value = 53f
		};

		[Range(0f, 5f)]
		public IntParameter lensFlareGhostCount = new IntParameter
		{
			value = 3
		};

		[Range(-1f, 1f)]
		public FloatParameter lensFlareGhostDispersal = new FloatParameter
		{
			value = 0.6f
		};

		[Range(0f, 25f)]
		public FloatParameter lensFlareHaloFade = new FloatParameter
		{
			value = 2f
		};

		public FloatParameter lensFlareHaloIntensity = new FloatParameter
		{
			value = 0f
		};

		[Range(0f, 1f)]
		public FloatParameter lensFlareHaloSize = new FloatParameter
		{
			value = 0.4f
		};

		public BoolParameter allowGlare = new BoolParameter
		{
			overrideState = true,
			value = false
		};

		[Range(0f, 1f)]
		public FloatParameter glareBlend = new FloatParameter
		{
			value = 0.33f
		};

		public FloatParameter glareIntensity = new FloatParameter
		{
			value = 1f
		};

		[Range(0f, 360f)]
		public FloatParameter glareAngle = new FloatParameter
		{
			value = 0f
		};

		[MinMaxRange(0f, 10f)]
		public MinMaxRangeParameter glareThreshold = new MinMaxRangeParameter
		{
			value = new MinMaxRange(1.25f, 10f)
		};

		[Range(1f, 4f)]
		public IntParameter glareStreaks = new IntParameter
		{
			value = 4
		};

		[Range(0f, 4f)]
		public FloatParameter glareScattering = new FloatParameter
		{
			value = 2f
		};

		public GlareStyleParameter glareStyle = new GlareStyleParameter
		{
			value = GlareStyle.DistortedCross
		};

		[Range(0f, 10f)]
		public FloatParameter glareSample0Scattering = new FloatParameter
		{
			value = 5f
		};

		[Range(0f, 360f)]
		public FloatParameter glareSample0Angle = new FloatParameter
		{
			value = 0f
		};

		public FloatParameter glareSample0Intensity = new FloatParameter
		{
			value = 0f
		};

		[Range(0f, 10f)]
		public FloatParameter glareSample0Offset = new FloatParameter
		{
			value = 0f
		};

		[Range(0f, 10f)]
		public FloatParameter glareSample1Scattering = new FloatParameter
		{
			value = 5f
		};

		[Range(0f, 360f)]
		public FloatParameter glareSample1Angle = new FloatParameter
		{
			value = 45f
		};

		public FloatParameter glareSample1Intensity = new FloatParameter
		{
			value = 0f
		};

		[Range(0f, 10f)]
		public FloatParameter glareSample1Offset = new FloatParameter
		{
			value = 0f
		};

		[Range(0f, 10f)]
		public FloatParameter glareSample2Scattering = new FloatParameter
		{
			value = 5f
		};

		[Range(0f, 360f)]
		public FloatParameter glareSample2Angle = new FloatParameter
		{
			value = 90f
		};

		public FloatParameter glareSample2Intensity = new FloatParameter
		{
			value = 0f
		};

		[Range(0f, 10f)]
		public FloatParameter glareSample2Offset = new FloatParameter
		{
			value = 0f
		};

		[Range(0f, 10f)]
		public FloatParameter glareSample3Scattering = new FloatParameter
		{
			value = 5f
		};

		[Range(0f, 360f)]
		public FloatParameter glareSample3Angle = new FloatParameter
		{
			value = 135f
		};

		public FloatParameter glareSample3Intensity = new FloatParameter
		{
			value = 0f
		};

		[Range(0f, 10f)]
		public FloatParameter glareSample3Offset = new FloatParameter
		{
			value = 0f
		};

		public override bool IsEnabledAndSupported(PostProcessRenderContext context)
		{
			if ((Workflow)workflow == Workflow.Selective && ((bool)GraphicsSettings.renderPipelineAsset || PipelineProperties.xrEnabled))
			{
				return false;
			}
			if (Compatibility.IsSupported)
			{
				return enabled.value;
			}
			return false;
		}
	}
}
