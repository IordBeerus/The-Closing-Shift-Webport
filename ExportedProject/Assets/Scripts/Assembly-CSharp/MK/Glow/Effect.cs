using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace MK.Glow
{
	internal sealed class Effect
	{
		internal enum ShaderRenderPass
		{
			Presample = 0,
			Downsample = 1,
			Upsample = 2,
			Composite = 3,
			Debug = 4
		}

		internal enum MaterialKeywords
		{
			Bloom = 0,
			LensSurface = 1,
			LensFlare = 2,
			Glare1 = 3,
			DebugRawBloom = 4,
			DebugRawLensFlare = 5,
			DebugRawGlare = 6,
			DebugBloom = 7,
			DebugLensFlare = 8,
			DebugGlare = 9,
			DebugComposite = 10,
			LegacyBlit = 11,
			RenderPriorityQuality = 12,
			Natural = 13,
			Glare2 = 14,
			Glare3 = 15,
			Glare4 = 16,
			Null = 17,
			RenderPriorityBalanced = 18,
			HQAntiFlickerFilter = 19
		}

		internal struct Keyword
		{
			internal string name;

			internal bool enabled;

			internal Keyword(string name, bool enabled)
			{
				this.name = name;
				this.enabled = enabled;
			}
		}

		private static Resources _resources;

		private static readonly Vector2 _referenceResolution = new Vector2(3840f, 2160f);

		private static readonly float _referenceAspectRatio = 0.5625f;

		private static readonly Vector2 _selectiveWorkflowThreshold = new Vector2(0.1f, 10f);

		private static readonly int _cArgBufferSize = 66;

		private static readonly int _glareIterationsBase = 3;

		private static readonly RenderDimension _directComputeSize = new RenderDimension(8, 7);

		private static readonly float naturalIntensityMult = 0.1f;

		private static readonly string _selectiveReplacementTag = "RenderType";

		private static readonly string _selectiveGlowCameraObjectName = "selectiveGlowCameraObject";

		private GameObject _selectiveGlowCameraObject;

		private Camera _selectiveGlowCamera;

		private ComputeShaderVariants _presampleComputeVariants = new ComputeShaderVariants(0);

		private ComputeShaderVariants _downsampleComputeVariants = new ComputeShaderVariants(240);

		private ComputeShaderVariants _upsampleComputeVariants = new ComputeShaderVariants(480);

		private CommandBuffer _commandBuffer;

		private bool _finalBlit = true;

		private RenderTarget _selectiveRenderTarget;

		private MipBuffer _bloomDownsampleBuffer;

		private MipBuffer _bloomUpsampleBuffer;

		private MipBuffer _lensFlareDownsampleBuffer;

		private MipBuffer _lensFlareUpsampleBuffer;

		private MipBuffer _glareDownsampleBuffer0;

		private MipBuffer _glareDownsampleBuffer1;

		private MipBuffer _glareDownsampleBuffer2;

		private MipBuffer _glareDownsampleBuffer3;

		private MipBuffer _glareUpsampleBuffer0;

		private MipBuffer _glareUpsampleBuffer1;

		private MipBuffer _glareUpsampleBuffer2;

		private MipBuffer _glareUpsampleBuffer3;

		private RenderTarget _sourceFrameBuffer;

		private RenderTarget _destinationFrameBuffer;

		private Keyword[] _shaderKeywords = new Keyword[20]
		{
			new Keyword("_NORMALMAP", enabled: false),
			new Keyword("_ALPHATEST_ON", enabled: false),
			new Keyword("_ALPHABLEND_ON", enabled: false),
			new Keyword("_ALPHAPREMULTIPLY_ON", enabled: false),
			new Keyword("_EMISSION", enabled: false),
			new Keyword("_METALLICGLOSSMAP", enabled: false),
			new Keyword("_DETAIL_MULX2", enabled: false),
			new Keyword("_SMOOTHNESS_TEXTURE_ALBEDO_CHANNEL_A", enabled: false),
			new Keyword("_SPECULARHIGHLIGHTS_OFF", enabled: false),
			new Keyword("_GLOSSYREFLECTIONS_OFF", enabled: false),
			new Keyword("EDITOR_VISUALIZATION", enabled: false),
			new Keyword("_COLOROVERLAY_ON", enabled: false),
			new Keyword("_COLORCOLOR_ON", enabled: false),
			new Keyword("UNDERLAY_ON", enabled: false),
			new Keyword("BILLBOARD_FACE_CAMERA_POS", enabled: false),
			new Keyword("LOD_FADE_CROSSFADE", enabled: false),
			new Keyword("_SUNDISK_NONE", enabled: false),
			new Keyword("", enabled: false),
			new Keyword("OUTLINE_ON", enabled: false),
			new Keyword("UNDERLAY_INNER", enabled: false)
		};

		private bool _useGeometryShaders;

		private bool _useComputeShaders;

		private bool _useLensSurface;

		private bool _useLensFlare;

		private bool _useGlare;

		private List<RenderTarget> _renderTargetsBundle;

		private List<MaterialKeywords> _renderKeywordsBundle;

		private int _bloomIterations;

		private int _lensFlareIterations;

		private int _minIterations;

		private int _glareIterations;

		private int _currentRenderIndex;

		private float bloomUpsampleSpread;

		private float _lensFlareUpsampleSpread;

		private float _glareScatteringMult;

		private Vector2 _resolutionScale;

		private Vector2[] glareAngles = new Vector2[4];

		private RenderTextureFormat _renderTextureFormat;

		private ComputeShaderVariants.KeywordState computeShaderFeatures = new ComputeShaderVariants.KeywordState(0, 0, 0, 0, 0, 0);

		private RenderContext[] _sourceContext;

		private RenderContext[] _renderContext;

		private RenderContext _selectiveRenderContext;

		private Camera _renderingCamera;

		private CameraData _cameraData;

		private RenderPipeline _renderPipeline;

		private Material _renderMaterialNoGeometry;

		private Material _renderMaterialGeometry;

		private float[] _cArgArray = new float[_cArgBufferSize];

		private ComputeBuffer _cArgsComputeBuffer;

		private RenderDimension _computeThreadGroups;

		private Settings _settings;

		private RenderTarget sourceFrameBuffer
		{
			get
			{
				if (_settings.workflow != Workflow.Selective || _settings.debugView == DebugView.None)
				{
					return _sourceFrameBuffer;
				}
				return _selectiveRenderTarget;
			}
		}

		internal int currentRenderIndex => _currentRenderIndex;

		internal RenderTextureFormat renderTextureFormat => _renderTextureFormat;

		internal Material renderMaterialNoGeometry => _renderMaterialNoGeometry;

		private GameObject selectiveGlowCameraObject
		{
			get
			{
				if (!_selectiveGlowCameraObject)
				{
					_selectiveGlowCameraObject = new GameObject(_selectiveGlowCameraObjectName);
					_selectiveGlowCameraObject.AddComponent<Camera>();
					_selectiveGlowCameraObject.hideFlags = HideFlags.HideAndDontSave;
				}
				return _selectiveGlowCameraObject;
			}
		}

		private Camera selectiveGlowCamera
		{
			get
			{
				if (_selectiveGlowCamera == null)
				{
					_selectiveGlowCamera = selectiveGlowCameraObject.GetComponent<Camera>();
					_selectiveGlowCamera.hideFlags = HideFlags.HideAndDontSave;
					_selectiveGlowCamera.enabled = false;
				}
				return _selectiveGlowCamera;
			}
		}

		internal Effect()
		{
		}

		internal void Enable(RenderPipeline renderPipeline, Shader shaderOverwrite = null, Shader shaderGeometryOverwrite = null)
		{
			_resources = Resources.LoadResourcesAsset();
			_renderTextureFormat = Compatibility.CheckSupportedRenderTextureFormat();
			_renderPipeline = renderPipeline;
			_sourceContext = new RenderContext[1]
			{
				new RenderContext()
			};
			_renderContext = new RenderContext[PipelineProperties.renderBufferSize];
			for (int i = 0; i < PipelineProperties.renderBufferSize; i++)
			{
				_renderContext[i] = new RenderContext();
			}
			_selectiveRenderContext = new RenderContext();
			if (shaderOverwrite == null)
			{
				_renderMaterialNoGeometry = new Material(_resources.sm40Shader)
				{
					hideFlags = HideFlags.HideAndDontSave
				};
				_renderMaterialGeometry = new Material(_resources.sm40Shader)
				{
					hideFlags = HideFlags.HideAndDontSave
				};
			}
			else
			{
				_renderMaterialNoGeometry = new Material(shaderOverwrite)
				{
					hideFlags = HideFlags.HideAndDontSave
				};
				_renderMaterialGeometry = new Material(shaderOverwrite)
				{
					hideFlags = HideFlags.HideAndDontSave
				};
			}
			_renderTargetsBundle = new List<RenderTarget>();
			_renderKeywordsBundle = new List<MaterialKeywords>();
			_bloomDownsampleBuffer = new MipBuffer(PipelineProperties.CommandBufferProperties.bloomDownsampleBuffer, _renderPipeline);
			_bloomUpsampleBuffer = new MipBuffer(PipelineProperties.CommandBufferProperties.bloomUpsampleBuffer, _renderPipeline);
			_lensFlareDownsampleBuffer = new MipBuffer(PipelineProperties.CommandBufferProperties.lensFlareDownsampleBuffer, _renderPipeline);
			_lensFlareUpsampleBuffer = new MipBuffer(PipelineProperties.CommandBufferProperties.lensFlareUpsampleBuffer, _renderPipeline);
			_glareDownsampleBuffer0 = new MipBuffer(PipelineProperties.CommandBufferProperties.glareDownsampleBuffer0, _renderPipeline);
			_glareDownsampleBuffer1 = new MipBuffer(PipelineProperties.CommandBufferProperties.glareDownsampleBuffer1, _renderPipeline);
			_glareDownsampleBuffer2 = new MipBuffer(PipelineProperties.CommandBufferProperties.glareDownsampleBuffer2, _renderPipeline);
			_glareDownsampleBuffer3 = new MipBuffer(PipelineProperties.CommandBufferProperties.glareDownsampleBuffer3, _renderPipeline);
			_glareUpsampleBuffer0 = new MipBuffer(PipelineProperties.CommandBufferProperties.glareUpsampleBuffer0, _renderPipeline);
			_glareUpsampleBuffer1 = new MipBuffer(PipelineProperties.CommandBufferProperties.glareUpsampleBuffer1, _renderPipeline);
			_glareUpsampleBuffer2 = new MipBuffer(PipelineProperties.CommandBufferProperties.glareUpsampleBuffer2, _renderPipeline);
			_glareUpsampleBuffer3 = new MipBuffer(PipelineProperties.CommandBufferProperties.glareUpsampleBuffer3, _renderPipeline);
		}

		~Effect()
		{
			_cArgsComputeBuffer = null;
		}

		internal void Disable()
		{
			_currentRenderIndex = 0;
			_renderTargetsBundle.Clear();
			_renderKeywordsBundle.Clear();
			UnityEngine.Object.DestroyImmediate(_selectiveGlowCamera);
			UnityEngine.Object.DestroyImmediate(_selectiveGlowCameraObject);
			UnityEngine.Object.DestroyImmediate(_renderMaterialNoGeometry);
			UnityEngine.Object.DestroyImmediate(_renderMaterialGeometry);
		}

		private void PrepareScattering(float Scattering, float scale, ref int iterations, ref float spread)
		{
			float num = scale + Mathf.Clamp(Scattering, 1f, 10f) - 10f;
			iterations = Mathf.Max(Mathf.FloorToInt(num), 1);
			spread = ((num > 1f) ? (0.5f + num - (float)iterations) : 0.5f);
		}

		private void UpdateRenderBuffers()
		{
			RenderDimension dimension = new RenderDimension(_cameraData.width, _cameraData.height);
			_sourceContext[0].UpdateRenderContext(_cameraData, _renderTextureFormat, 0, _useComputeShaders, dimension);
			_sourceContext[0].SinglePassStereoAdjustWidth(_cameraData.stereoEnabled);
			Vector2 vector = new Vector2((_settings.anamorphicRatio < 0f) ? (0f - _settings.anamorphicRatio) : 0f, (_settings.anamorphicRatio > 0f) ? _settings.anamorphicRatio : 0f);
			switch (_settings.quality)
			{
			case Quality.Ultra:
				vector *= 0.5f;
				break;
			case Quality.Medium:
				vector *= 2f;
				break;
			case Quality.Low:
				vector *= 4f;
				break;
			case Quality.VeryLow:
				vector *= 6f;
				break;
			}
			dimension = new RenderDimension(Mathf.CeilToInt((float)_sourceContext[0].width / ((float)_settings.quality - vector.x)), Mathf.CeilToInt((float)_sourceContext[0].height / ((float)_settings.quality - vector.y)));
			float scale = Mathf.Log(Mathf.FloorToInt(Mathf.Max(dimension.width, dimension.height)), 2f);
			PrepareScattering(_settings.bloomScattering, scale, ref _bloomIterations, ref bloomUpsampleSpread);
			_minIterations = _bloomIterations;
			if (_useLensFlare)
			{
				PrepareScattering(_settings.lensFlareScattering, scale, ref _lensFlareIterations, ref _lensFlareUpsampleSpread);
				if (_lensFlareIterations > _minIterations)
				{
					_minIterations = _lensFlareIterations;
				}
			}
			if (_useGlare)
			{
				Quality quality = _settings.quality;
				if (quality == Quality.High || quality == Quality.Medium || quality == Quality.Low)
				{
					_glareIterations = _glareIterationsBase;
					_glareScatteringMult = 1f;
				}
				else
				{
					_glareIterations = _glareIterationsBase;
					_glareScatteringMult = 1f;
				}
				if (_glareIterations > _minIterations)
				{
					_minIterations = _glareIterations;
				}
			}
			_cameraData.UpdateMipRenderContext(_renderContext, dimension, _minIterations + 1, _renderTextureFormat, 0, _useComputeShaders);
		}

		private void SetupSelectiveGlowCamera()
		{
			selectiveGlowCamera.CopyFrom(_renderingCamera);
			selectiveGlowCamera.targetTexture = _selectiveRenderTarget.renderTexture;
			selectiveGlowCamera.clearFlags = CameraClearFlags.Color;
			selectiveGlowCamera.rect = new Rect(0f, 0f, 1f, 1f);
			selectiveGlowCamera.backgroundColor = new Color(0f, 0f, 0f, 1f);
			selectiveGlowCamera.cullingMask = _settings.selectiveRenderLayerMask;
			selectiveGlowCamera.renderingPath = RenderingPath.VertexLit;
		}

		private void CheckFeatureSupport()
		{
			if (_settings.allowLensSurface)
			{
				_useLensSurface = true;
			}
			else
			{
				_useLensSurface = false;
			}
			if (_settings.allowLensFlare && Compatibility.CheckLensFlareFeatureSupport() && _settings.quality <= Quality.Medium)
			{
				_useLensFlare = true;
			}
			else
			{
				_useLensFlare = false;
			}
			if (_settings.allowGlare && Compatibility.CheckGlareFeatureSupport() && _settings.quality <= Quality.Medium)
			{
				_useGlare = true;
			}
			else
			{
				_useGlare = false;
			}
			if (_settings.debugView != DebugView.None && ((!_useLensFlare && (_settings.debugView == DebugView.LensFlare || _settings.debugView == DebugView.RawLensFlare)) || (!_useGlare && (_settings.debugView == DebugView.Glare || _settings.debugView == DebugView.RawGlare))))
			{
				_settings.debugView = DebugView.None;
			}
			_useComputeShaders = false;
			_useGeometryShaders = false;
		}

		private void BeginProfileSample(string text)
		{
			if (_renderPipeline == RenderPipeline.SRP)
			{
				_commandBuffer.BeginSample(text);
			}
		}

		private void EndProfileSample(string text)
		{
			if (_renderPipeline == RenderPipeline.SRP)
			{
				_commandBuffer.EndSample(text);
			}
		}

		internal void Build(RenderTarget source, RenderTarget destination, Settings settings, CommandBuffer cmd, CameraData cameraData, Camera renderingCamera = null, bool finalBlit = true)
		{
			_commandBuffer = cmd;
			_finalBlit = finalBlit;
			_settings = settings;
			_renderingCamera = renderingCamera;
			_cameraData = cameraData;
			BeginProfileSample(PipelineProperties.CommandBufferProperties.samplePrepare);
			CheckFeatureSupport();
			_sourceFrameBuffer = source;
			_destinationFrameBuffer = destination;
			UpdateRenderBuffers();
			EndProfileSample(PipelineProperties.CommandBufferProperties.samplePrepare);
			if (_settings.workflow == Workflow.Selective)
			{
				BeginProfileSample(PipelineProperties.CommandBufferProperties.sampleReplacement);
				_selectiveRenderContext.UpdateRenderContext(_cameraData, _renderTextureFormat, 16, enableRandomWrite: false, _sourceContext[0].renderDimension);
				_selectiveRenderTarget.renderTexture = RenderTexture.GetTemporary(_cameraData.width / (int)_settings.quality, _cameraData.height / (int)_settings.quality, 16, _renderTextureFormat, RenderTextureReadWrite.Default, 1);
				SetupSelectiveGlowCamera();
				selectiveGlowCamera.RenderWithShader(_resources.selectiveRenderShader, _selectiveReplacementTag);
				EndProfileSample(PipelineProperties.CommandBufferProperties.sampleReplacement);
			}
			BeginProfileSample(PipelineProperties.CommandBufferProperties.sampleSetup);
			_resolutionScale = new Vector2((float)_renderContext[0].width / _referenceResolution.x * (float)_renderContext[0].height / (float)_renderContext[0].width / _referenceAspectRatio, (float)_renderContext[0].height / _referenceResolution.y);
			UpdateConstantBuffers();
			EndProfileSample(PipelineProperties.CommandBufferProperties.sampleSetup);
			PreSample();
			Downsample();
			Upsample();
			Composite();
		}

		private void UpdateConstantBuffers()
		{
			SetVector(PipelineProperties.ShaderProperties.screenSize, new Vector2(_cameraData.width, _cameraData.height), forcePixelShader: true);
			SetFloat(PipelineProperties.ShaderProperties.singlePassStereoScale, (!PipelineProperties.singlePassStereoDoubleWideEnabled) ? 1 : 2);
			SetFloat(PipelineProperties.ShaderProperties.lumaScale, _settings.lumaScale);
			SetFloat(PipelineProperties.ShaderProperties.blooming, _settings.blooming, forcePixelShader: true);
			SetVector(PipelineProperties.ShaderProperties.resolutionScale, _resolutionScale);
			SetVector(PipelineProperties.ShaderProperties.resolutionScale, _resolutionScale, forcePixelShader: true);
			SetVector(PipelineProperties.ShaderProperties.renderTargetSize, new Vector2(_cameraData.width, _cameraData.height), forcePixelShader: true);
			Matrix4x4 worldToCameraMatrix = _cameraData.worldToCameraMatrix;
			if (_useComputeShaders)
			{
				SetVector(PipelineProperties.ShaderProperties.viewMatrix, worldToCameraMatrix.GetRow(0), forcePixelShader: true);
				SetVector(PipelineProperties.ShaderProperties.viewMatrix, worldToCameraMatrix.GetRow(1), forcePixelShader: true);
				SetVector(PipelineProperties.ShaderProperties.viewMatrix, worldToCameraMatrix.GetRow(2), forcePixelShader: true);
				SetVector(PipelineProperties.ShaderProperties.viewMatrix, worldToCameraMatrix.GetRow(3), forcePixelShader: true);
			}
			else
			{
				Shader.SetGlobalMatrix(PipelineProperties.ShaderProperties.viewMatrix.id, worldToCameraMatrix);
			}
			SetFloat(PipelineProperties.ShaderProperties.bloomIntensity, ConvertGammaValue(_settings.bloomIntensity * ((_settings.workflow == Workflow.Natural) ? naturalIntensityMult : 1f)), forcePixelShader: true);
			SetFloat(PipelineProperties.ShaderProperties.bloomSpread, bloomUpsampleSpread);
			SetFloat(PipelineProperties.ShaderProperties.bloomSpread, bloomUpsampleSpread, forcePixelShader: true);
			SetVector(PipelineProperties.ShaderProperties.bloomThreshold, (_settings.workflow == Workflow.Selective) ? _selectiveWorkflowThreshold : new Vector2(ConvertGammaValue(_settings.bloomThreshold.minValue), ConvertGammaValue(_settings.bloomThreshold.maxValue)), _settings.debugView == DebugView.RawBloom);
			if (_useLensSurface)
			{
				SetFloat(PipelineProperties.ShaderProperties.lensSurfaceDirtIntensity, ConvertGammaValue(_settings.lensSurfaceDirtIntensity * ((_settings.workflow == Workflow.Natural) ? naturalIntensityMult : 1f)), forcePixelShader: true);
				SetFloat(PipelineProperties.ShaderProperties.lensSurfaceDiffractionIntensity, ConvertGammaValue(_settings.lensSurfaceDiffractionIntensity * ((_settings.workflow == Workflow.Natural) ? naturalIntensityMult : 1f)), forcePixelShader: true);
				float num = (float)(_settings.lensSurfaceDirtTexture ? _settings.lensSurfaceDirtTexture.width : _resources.lensSurfaceDirtTextureDefault.width) / (float)(_settings.lensSurfaceDirtTexture ? _settings.lensSurfaceDirtTexture.height : _resources.lensSurfaceDirtTextureDefault.height);
				float num2 = _cameraData.aspect / num;
				float num3 = num / _cameraData.aspect;
				SetVector(PipelineProperties.ShaderProperties.lensSurfaceDirtTexST, (num > _cameraData.aspect) ? new Vector4(num2, 1f, (1f - num2) * 0.5f, 0f) : new Vector4(1f, num3, 0f, (1f - num3) * 0.5f), forcePixelShader: true);
			}
			if (_useLensFlare)
			{
				SetVector(PipelineProperties.ShaderProperties.lensFlareThreshold, (_settings.workflow == Workflow.Selective) ? _selectiveWorkflowThreshold : new Vector2(ConvertGammaValue(_settings.lensFlareThreshold.minValue), ConvertGammaValue(_settings.lensFlareThreshold.maxValue)), _settings.debugView == DebugView.RawLensFlare);
				SetVector(PipelineProperties.ShaderProperties.lensFlareGhostParams, new Vector4(_settings.lensFlareGhostCount, _settings.lensFlareGhostDispersal, _settings.lensFlareGhostFade, ConvertGammaValue(_settings.lensFlareGhostIntensity * ((_settings.workflow == Workflow.Natural) ? naturalIntensityMult : 1f))));
				SetVector(PipelineProperties.ShaderProperties.lensFlareHaloParams, new Vector3(_settings.lensFlareHaloSize, _settings.lensFlareHaloFade, ConvertGammaValue(_settings.lensFlareHaloIntensity * ((_settings.workflow == Workflow.Natural) ? naturalIntensityMult : 1f))));
				SetFloat(PipelineProperties.ShaderProperties.lensFlareSpread, _lensFlareUpsampleSpread);
				SetFloat(PipelineProperties.ShaderProperties.lensFlareChromaticAberration, _settings.lensFlareChromaticAberration, forcePixelShader: true);
			}
			if (_useGlare)
			{
				SetVector(PipelineProperties.ShaderProperties.glareThreshold, (_settings.workflow == Workflow.Selective) ? _selectiveWorkflowThreshold : new Vector2(ConvertGammaValue(_settings.glareThreshold.minValue), ConvertGammaValue(_settings.glareThreshold.maxValue)), _settings.debugView == DebugView.RawGlare);
				SetFloat(PipelineProperties.ShaderProperties.glareBlend, _settings.glareBlend, forcePixelShader: true);
				SetVector(PipelineProperties.ShaderProperties.glareIntensity, ConvertGammaValue(new Vector4(_settings.glareSample0Intensity, _settings.glareSample1Intensity, _settings.glareSample2Intensity, _settings.glareSample3Intensity)), forcePixelShader: true);
				Vector4 value = new Vector4(_settings.glareSample0Scattering * _glareScatteringMult * _settings.glareScattering, _settings.glareSample1Scattering * _glareScatteringMult * _settings.glareScattering, _settings.glareSample2Scattering * _glareScatteringMult * _settings.glareScattering, _settings.glareSample3Scattering * _glareScatteringMult * _settings.glareScattering);
				glareAngles[0] = AngleToDirection(_settings.glareSample0Angle + _settings.glareAngle);
				glareAngles[1] = AngleToDirection(_settings.glareSample1Angle + _settings.glareAngle);
				glareAngles[2] = AngleToDirection(_settings.glareSample2Angle + _settings.glareAngle);
				glareAngles[3] = AngleToDirection(_settings.glareSample3Angle + _settings.glareAngle);
				Vector4 value2 = new Vector4(glareAngles[0].x, glareAngles[0].y, glareAngles[1].x, glareAngles[1].y);
				Vector4 value3 = new Vector4(glareAngles[2].x, glareAngles[2].y, glareAngles[3].x, glareAngles[3].y);
				Vector4 value4 = new Vector4(_settings.glareSample0Offset, _settings.glareSample1Offset, _settings.glareSample2Offset, _settings.glareSample3Offset);
				SetVector(PipelineProperties.ShaderProperties.glareScattering, value);
				SetVector(PipelineProperties.ShaderProperties.glareDirection01, value2);
				SetVector(PipelineProperties.ShaderProperties.glareDirection23, value3);
				SetVector(PipelineProperties.ShaderProperties.glareOffset, value4);
				SetVector(PipelineProperties.ShaderProperties.glareScattering, value, forcePixelShader: true);
				SetVector(PipelineProperties.ShaderProperties.glareDirection01, value2, forcePixelShader: true);
				SetVector(PipelineProperties.ShaderProperties.glareDirection23, value3, forcePixelShader: true);
				SetVector(PipelineProperties.ShaderProperties.glareOffset, value4, forcePixelShader: true);
				SetFloat(PipelineProperties.ShaderProperties.glareGlobalIntensity, ConvertGammaValue(_settings.glareIntensity) * ((_settings.workflow == Workflow.Natural) ? naturalIntensityMult : 1f), forcePixelShader: true);
			}
			if (_useComputeShaders)
			{
				_cArgsComputeBuffer.SetData(_cArgArray);
			}
		}

		private void SetKeyword(MaterialKeywords keyword, bool enable)
		{
			if (_renderPipeline == RenderPipeline.SRP)
			{
				_commandBuffer.SetKeyword(_shaderKeywords[(int)keyword].name, enable);
			}
			else
			{
				PipelineExtensions.SetKeyword(_shaderKeywords[(int)keyword].name, enable);
			}
			_shaderKeywords[(int)keyword].enabled = enable;
		}

		private Vector2 AngleToDirection(float angleDegree)
		{
			return new Vector2(Mathf.Sin(angleDegree * ((float)Math.PI / 180f)), Mathf.Cos(angleDegree * ((float)Math.PI / 180f)));
		}

		private float ConvertGammaValue(float gammaSpacedValue)
		{
			if (QualitySettings.activeColorSpace == ColorSpace.Linear)
			{
				return Mathf.GammaToLinearSpace(gammaSpacedValue);
			}
			return gammaSpacedValue;
		}

		private Vector4 ConvertGammaValue(Vector4 gammaSpacedVector)
		{
			if (QualitySettings.activeColorSpace == ColorSpace.Linear)
			{
				gammaSpacedVector.x = ConvertGammaValue(gammaSpacedVector.x);
				gammaSpacedVector.y = ConvertGammaValue(gammaSpacedVector.y);
				gammaSpacedVector.z = ConvertGammaValue(gammaSpacedVector.z);
				gammaSpacedVector.w = ConvertGammaValue(gammaSpacedVector.w);
				return gammaSpacedVector;
			}
			return gammaSpacedVector;
		}

		private void UpdateComputeShaderThreadGroups(RenderDimension renderDimension)
		{
			_computeThreadGroups.width = Mathf.Max(1, Mathf.FloorToInt((renderDimension.width + _directComputeSize.height) / _directComputeSize.width));
			_computeThreadGroups.height = Mathf.Max(1, Mathf.FloorToInt((renderDimension.height + _directComputeSize.height) / _directComputeSize.width));
		}

		private void UpdateRenderIndex(int v)
		{
			_currentRenderIndex = v;
		}

		private void UpdateRenderIndex(ComputeShaderVariants variants, ComputeShaderVariants.KeywordState features)
		{
			variants.GetVariantNumber(features, out _currentRenderIndex);
		}

		private void AttachCArgBufferToComputeKernel()
		{
			if (_renderPipeline == RenderPipeline.SRP)
			{
				_commandBuffer.SetComputeBufferParam(_resources.computeShader, _currentRenderIndex, PipelineProperties.ShaderProperties.cArgBuffer.id, _cArgsComputeBuffer);
			}
			else
			{
				_resources.computeShader.SetBuffer(_currentRenderIndex, PipelineProperties.ShaderProperties.cArgBuffer.id, _cArgsComputeBuffer);
			}
		}

		private void SetFloat(PipelineProperties.ShaderProperties.CBufferProperty property, float value, bool forcePixelShader = false)
		{
			if (_useComputeShaders && !forcePixelShader)
			{
				_cArgArray[property.index] = value;
			}
			else if (_renderPipeline == RenderPipeline.SRP)
			{
				_commandBuffer.SetGlobalFloat(property.id, value);
			}
			else
			{
				Shader.SetGlobalFloat(property.id, value);
			}
		}

		private void SetVector(PipelineProperties.ShaderProperties.CBufferProperty property, Vector4 value, bool forcePixelShader = false)
		{
			if (_useComputeShaders && !forcePixelShader)
			{
				_cArgArray[property.index] = value.x;
				_cArgArray[property.index + 1] = value.y;
				_cArgArray[property.index + 2] = value.z;
				_cArgArray[property.index + 3] = value.w;
			}
			else if (_renderPipeline == RenderPipeline.SRP)
			{
				_commandBuffer.SetGlobalVector(property.id, value);
			}
			else
			{
				Shader.SetGlobalVector(property.id, value);
			}
		}

		private void SetVector(PipelineProperties.ShaderProperties.CBufferProperty property, Vector3 value, bool forcePixelShader = false)
		{
			if (_useComputeShaders && !forcePixelShader)
			{
				_cArgArray[property.index] = value.x;
				_cArgArray[property.index + 1] = value.y;
				_cArgArray[property.index + 2] = value.z;
			}
			else if (_renderPipeline == RenderPipeline.SRP)
			{
				_commandBuffer.SetGlobalVector(property.id, value);
			}
			else
			{
				Shader.SetGlobalVector(property.id, value);
			}
		}

		private void SetVector(PipelineProperties.ShaderProperties.CBufferProperty property, Vector2 value, bool forcePixelShader = false)
		{
			if (_useComputeShaders && !forcePixelShader)
			{
				_cArgArray[property.index] = value.x;
				_cArgArray[property.index + 1] = value.y;
			}
			else if (_renderPipeline == RenderPipeline.SRP)
			{
				_commandBuffer.SetGlobalVector(property.id, value);
			}
			else
			{
				Shader.SetGlobalVector(property.id, value);
			}
		}

		private void SetTexture(PipelineProperties.ShaderProperties.DefaultProperty property, RenderTarget rt, bool forcePixelShader = false)
		{
			if (_useComputeShaders && !forcePixelShader)
			{
				if (_renderPipeline == RenderPipeline.SRP)
				{
					_commandBuffer.SetComputeTextureParam(_resources.computeShader, _currentRenderIndex, property.id, rt.renderTargetIdentifier);
				}
				else
				{
					_resources.computeShader.SetTexture(_currentRenderIndex, property.id, rt.renderTexture);
				}
			}
			else if (_renderPipeline == RenderPipeline.SRP)
			{
				_commandBuffer.SetGlobalTexture(property.id, rt.renderTargetIdentifier);
			}
			else
			{
				Shader.SetGlobalTexture(property.id, rt.renderTexture);
			}
		}

		private void SetTexture(PipelineProperties.ShaderProperties.DefaultProperty property, Texture tex, bool forcePixelShader = false)
		{
			if (_useComputeShaders && !forcePixelShader)
			{
				if (_renderPipeline == RenderPipeline.SRP)
				{
					_commandBuffer.SetComputeTextureParam(_resources.computeShader, _currentRenderIndex, property.id, tex);
				}
				else
				{
					_resources.computeShader.SetTexture(_currentRenderIndex, property.id, tex);
				}
			}
			else if (_renderPipeline == RenderPipeline.SRP)
			{
				_commandBuffer.SetGlobalTexture(property.id, tex);
			}
			else
			{
				Shader.SetGlobalTexture(property.id, tex);
			}
		}

		private void PrepareDraw(int variant, RenderDimension renderDimension, bool forcePixelShader = false)
		{
			if (_useComputeShaders && !forcePixelShader)
			{
				UpdateRenderIndex(variant);
				AttachCArgBufferToComputeKernel();
				UpdateComputeShaderThreadGroups(renderDimension);
				return;
			}
			SetRenderPriority();
			UpdateRenderIndex(variant);
			DisableRenderKeywords();
			foreach (MaterialKeywords item in _renderKeywordsBundle)
			{
				SetKeyword(item, enable: true);
			}
			_renderKeywordsBundle.Clear();
		}

		private void PrepareDraw(int materialPass, ComputeShaderVariants variants, bool enableBloom, bool enableLensflare, bool enableGlare, RenderDimension renderDimension)
		{
			if (_useComputeShaders)
			{
				computeShaderFeatures.bloom = (enableBloom ? 1 : 0);
				computeShaderFeatures.lensSurface = (_settings.allowLensSurface ? 1 : 0);
				computeShaderFeatures.lensFlare = (enableLensflare ? 1 : 0);
				computeShaderFeatures.glare = (enableGlare ? _settings.glareStreaks : 0);
				computeShaderFeatures.natural = ((_settings.workflow == Workflow.Natural) ? 1 : 0);
				computeShaderFeatures.renderPriority = ((_settings.renderPriority > RenderPriority.Quality) ? ((_settings.renderPriority == RenderPriority.Balanced) ? 1 : 2) : 0);
				UpdateRenderIndex(variants, computeShaderFeatures);
				AttachCArgBufferToComputeKernel();
				UpdateComputeShaderThreadGroups(renderDimension);
				return;
			}
			SetRenderPriority();
			UpdateRenderIndex(materialPass);
			DisableRenderKeywords();
			foreach (MaterialKeywords item in _renderKeywordsBundle)
			{
				SetKeyword(item, enable: true);
			}
			_renderKeywordsBundle.Clear();
		}

		private void Draw(RenderDimension dimension, bool forcePixelShader = false)
		{
			if (_renderPipeline == RenderPipeline.SRP)
			{
				if (_useComputeShaders && !forcePixelShader)
				{
					_commandBuffer.Draw(_renderTargetsBundle, _resources.computeShader, _currentRenderIndex, _computeThreadGroups);
				}
				else
				{
					_commandBuffer.Draw(_renderTargetsBundle, _useGeometryShaders ? _renderMaterialGeometry : _renderMaterialNoGeometry, _useGeometryShaders, _currentRenderIndex, new Rect(0f, 0f, dimension.width, dimension.height));
				}
			}
			else if (_useComputeShaders && !forcePixelShader)
			{
				PipelineExtensions.Draw(_renderTargetsBundle, _resources.computeShader, _currentRenderIndex, _computeThreadGroups);
			}
			else
			{
				PipelineExtensions.Draw(_renderTargetsBundle, _useGeometryShaders ? _renderMaterialGeometry : _renderMaterialNoGeometry, _useGeometryShaders, _currentRenderIndex);
			}
			_renderTargetsBundle.Clear();
		}

		private MaterialKeywords GetGlareKeyword(int streaks)
		{
			return streaks switch
			{
				1 => MaterialKeywords.Glare1, 
				2 => MaterialKeywords.Glare2, 
				3 => MaterialKeywords.Glare3, 
				4 => MaterialKeywords.Glare4, 
				_ => MaterialKeywords.Null, 
			};
		}

		private void DisableRenderKeywords()
		{
			SetKeyword(MaterialKeywords.Bloom, enable: false);
			SetKeyword(MaterialKeywords.LensSurface, enable: false);
			SetKeyword(MaterialKeywords.LensFlare, enable: false);
			SetKeyword(MaterialKeywords.Glare1, enable: false);
			SetKeyword(MaterialKeywords.Glare2, enable: false);
			SetKeyword(MaterialKeywords.Glare3, enable: false);
			SetKeyword(MaterialKeywords.Glare4, enable: false);
			SetKeyword(MaterialKeywords.RenderPriorityBalanced, enable: false);
			SetKeyword(MaterialKeywords.RenderPriorityQuality, enable: false);
			SetKeyword(MaterialKeywords.Natural, enable: false);
			SetKeyword(MaterialKeywords.HQAntiFlickerFilter, enable: false);
		}

		private void DisableDebugKeywords()
		{
			SetKeyword(MaterialKeywords.DebugRawBloom, enable: false);
			SetKeyword(MaterialKeywords.DebugRawLensFlare, enable: false);
			SetKeyword(MaterialKeywords.DebugRawGlare, enable: false);
			SetKeyword(MaterialKeywords.DebugBloom, enable: false);
			SetKeyword(MaterialKeywords.DebugLensFlare, enable: false);
			SetKeyword(MaterialKeywords.DebugGlare, enable: false);
			SetKeyword(MaterialKeywords.DebugComposite, enable: false);
		}

		private void SetRenderPriority()
		{
			if (_settings.renderPriority == RenderPriority.Quality)
			{
				_renderKeywordsBundle.Add(MaterialKeywords.RenderPriorityQuality);
			}
			else if (_settings.renderPriority == RenderPriority.Balanced)
			{
				_renderKeywordsBundle.Add(MaterialKeywords.RenderPriorityBalanced);
			}
		}

		private void PreSample()
		{
			BeginProfileSample(PipelineProperties.CommandBufferProperties.samplePreSample);
			_bloomDownsampleBuffer.CreateTemporary(_renderContext, 0, _commandBuffer, _renderTextureFormat, _useComputeShaders, _renderPipeline);
			if (_settings.antiFlickerMode == AntiFlickerMode.Strong)
			{
				_renderKeywordsBundle.Add(MaterialKeywords.HQAntiFlickerFilter);
			}
			_renderKeywordsBundle.Add(MaterialKeywords.Bloom);
			if (_settings.workflow == Workflow.Natural)
			{
				_renderKeywordsBundle.Add(MaterialKeywords.Natural);
			}
			_renderTargetsBundle.Add(_bloomDownsampleBuffer.renderTargets[0]);
			if (_useLensFlare)
			{
				_lensFlareDownsampleBuffer.CreateTemporary(_renderContext, 0, _commandBuffer, _renderTextureFormat, _useComputeShaders, _renderPipeline);
				_renderKeywordsBundle.Add(MaterialKeywords.LensFlare);
				_renderTargetsBundle.Add(_lensFlareDownsampleBuffer.renderTargets[0]);
			}
			if (_useGlare)
			{
				_glareDownsampleBuffer0.CreateTemporary(_renderContext, 0, _commandBuffer, _renderTextureFormat, _useComputeShaders, _renderPipeline);
				_glareDownsampleBuffer1.CreateTemporary(_renderContext, 0, _commandBuffer, _renderTextureFormat, _useComputeShaders, _renderPipeline);
				_glareDownsampleBuffer2.CreateTemporary(_renderContext, 0, _commandBuffer, _renderTextureFormat, _useComputeShaders, _renderPipeline);
				_glareDownsampleBuffer3.CreateTemporary(_renderContext, 0, _commandBuffer, _renderTextureFormat, _useComputeShaders, _renderPipeline);
				_renderKeywordsBundle.Add(GetGlareKeyword(_settings.glareStreaks));
				_renderTargetsBundle.Add(_glareDownsampleBuffer0.renderTargets[0]);
				_renderTargetsBundle.Add(_glareDownsampleBuffer1.renderTargets[0]);
				_renderTargetsBundle.Add(_glareDownsampleBuffer2.renderTargets[0]);
				_renderTargetsBundle.Add(_glareDownsampleBuffer3.renderTargets[0]);
			}
			PrepareDraw(0, _presampleComputeVariants, enableBloom: true, _useLensFlare, _useGlare, _renderContext[0].renderDimension);
			if (_useComputeShaders)
			{
				SetTexture(PipelineProperties.ShaderProperties.bloomTargetTex, _bloomDownsampleBuffer.renderTargets[0]);
			}
			if (_settings.workflow == Workflow.Selective)
			{
				SetTexture(PipelineProperties.ShaderProperties.sourceTex, _selectiveRenderTarget.renderTexture);
			}
			else
			{
				SetTexture(PipelineProperties.ShaderProperties.sourceTex, sourceFrameBuffer);
			}
			if (_useLensFlare)
			{
				SetTexture(PipelineProperties.ShaderProperties.lensFlareColorRamp, _settings.lensFlareColorRamp ? _settings.lensFlareColorRamp : _resources.lensFlareColorRampDefault);
				if (_useComputeShaders)
				{
					SetTexture(PipelineProperties.ShaderProperties.lensFlareTargetTex, _lensFlareDownsampleBuffer.renderTargets[0]);
				}
			}
			if (_useGlare && _useComputeShaders)
			{
				SetTexture(PipelineProperties.ShaderProperties.glare0TargetTex, _glareDownsampleBuffer0.renderTargets[0]);
				SetTexture(PipelineProperties.ShaderProperties.glare1TargetTex, _glareDownsampleBuffer1.renderTargets[0]);
				SetTexture(PipelineProperties.ShaderProperties.glare2TargetTex, _glareDownsampleBuffer2.renderTargets[0]);
				SetTexture(PipelineProperties.ShaderProperties.glare3TargetTex, _glareDownsampleBuffer3.renderTargets[0]);
			}
			Draw(_renderContext[0].renderDimension);
			if (_settings.workflow == Workflow.Selective)
			{
				RenderTexture.ReleaseTemporary(_selectiveRenderTarget.renderTexture);
			}
			EndProfileSample(PipelineProperties.CommandBufferProperties.samplePreSample);
		}

		private void Downsample()
		{
			BeginProfileSample(PipelineProperties.CommandBufferProperties.sampleDownsample);
			for (int i = 0; i < _minIterations; i++)
			{
				bool flag = i < _bloomIterations;
				bool flag2 = _useLensFlare && i < _lensFlareIterations;
				bool flag3 = _useGlare && i < _glareIterations;
				if (flag)
				{
					_bloomDownsampleBuffer.CreateTemporary(_renderContext, i + 1, _commandBuffer, _renderTextureFormat, _useComputeShaders, _renderPipeline);
					_renderKeywordsBundle.Add(MaterialKeywords.Bloom);
					_renderTargetsBundle.Add(_bloomDownsampleBuffer.renderTargets[i + 1]);
				}
				if (flag2)
				{
					_lensFlareDownsampleBuffer.CreateTemporary(_renderContext, i + 1, _commandBuffer, _renderTextureFormat, _useComputeShaders, _renderPipeline);
					_renderKeywordsBundle.Add(MaterialKeywords.LensFlare);
					_renderTargetsBundle.Add(_lensFlareDownsampleBuffer.renderTargets[i + 1]);
				}
				if (flag3)
				{
					_glareDownsampleBuffer0.CreateTemporary(_renderContext, i + 1, _commandBuffer, _renderTextureFormat, _useComputeShaders, _renderPipeline);
					_glareDownsampleBuffer1.CreateTemporary(_renderContext, i + 1, _commandBuffer, _renderTextureFormat, _useComputeShaders, _renderPipeline);
					_glareDownsampleBuffer2.CreateTemporary(_renderContext, i + 1, _commandBuffer, _renderTextureFormat, _useComputeShaders, _renderPipeline);
					_glareDownsampleBuffer3.CreateTemporary(_renderContext, i + 1, _commandBuffer, _renderTextureFormat, _useComputeShaders, _renderPipeline);
					_renderKeywordsBundle.Add(GetGlareKeyword(_settings.glareStreaks));
					_renderTargetsBundle.Add(_glareDownsampleBuffer0.renderTargets[i + 1]);
					_renderTargetsBundle.Add(_glareDownsampleBuffer1.renderTargets[i + 1]);
					_renderTargetsBundle.Add(_glareDownsampleBuffer2.renderTargets[i + 1]);
					_renderTargetsBundle.Add(_glareDownsampleBuffer3.renderTargets[i + 1]);
				}
				PrepareDraw(1, _downsampleComputeVariants, flag, flag2, flag3, _renderContext[i + 1].renderDimension);
				if (flag)
				{
					SetTexture(PipelineProperties.ShaderProperties.bloomTex, _bloomDownsampleBuffer.renderTargets[i]);
					if (_useComputeShaders)
					{
						SetTexture(PipelineProperties.ShaderProperties.bloomTargetTex, _bloomDownsampleBuffer.renderTargets[i + 1]);
					}
				}
				if (flag2)
				{
					SetTexture(PipelineProperties.ShaderProperties.lensFlareTex, _lensFlareDownsampleBuffer.renderTargets[i]);
					if (_useComputeShaders)
					{
						SetTexture(PipelineProperties.ShaderProperties.lensFlareTargetTex, _lensFlareDownsampleBuffer.renderTargets[i + 1]);
					}
				}
				if (flag3)
				{
					SetTexture(PipelineProperties.ShaderProperties.glare0Tex, _glareDownsampleBuffer0.renderTargets[i]);
					SetTexture(PipelineProperties.ShaderProperties.glare1Tex, _glareDownsampleBuffer1.renderTargets[i]);
					SetTexture(PipelineProperties.ShaderProperties.glare2Tex, _glareDownsampleBuffer2.renderTargets[i]);
					SetTexture(PipelineProperties.ShaderProperties.glare3Tex, _glareDownsampleBuffer3.renderTargets[i]);
					if (_useComputeShaders)
					{
						SetTexture(PipelineProperties.ShaderProperties.glare0TargetTex, _glareDownsampleBuffer0.renderTargets[i + 1]);
						SetTexture(PipelineProperties.ShaderProperties.glare1TargetTex, _glareDownsampleBuffer1.renderTargets[i + 1]);
						SetTexture(PipelineProperties.ShaderProperties.glare2TargetTex, _glareDownsampleBuffer2.renderTargets[i + 1]);
						SetTexture(PipelineProperties.ShaderProperties.glare3TargetTex, _glareDownsampleBuffer3.renderTargets[i + 1]);
					}
				}
				Draw(_renderContext[i + 1].renderDimension);
			}
			EndProfileSample(PipelineProperties.CommandBufferProperties.sampleDownsample);
		}

		private void Upsample()
		{
			BeginProfileSample(PipelineProperties.CommandBufferProperties.sampleUpsample);
			for (int num = _minIterations; num > 0; num--)
			{
				bool flag = num <= _bloomIterations;
				bool flag2 = _useLensFlare && num <= _lensFlareIterations;
				bool flag3 = _useGlare && num <= _glareIterations;
				if (flag)
				{
					_bloomUpsampleBuffer.CreateTemporary(_renderContext, num - 1, _commandBuffer, _renderTextureFormat, _useComputeShaders, _renderPipeline);
					_renderKeywordsBundle.Add(MaterialKeywords.Bloom);
					_renderTargetsBundle.Add(_bloomUpsampleBuffer.renderTargets[num - 1]);
				}
				if (flag2)
				{
					_lensFlareUpsampleBuffer.CreateTemporary(_renderContext, num - 1, _commandBuffer, _renderTextureFormat, _useComputeShaders, _renderPipeline);
					_renderKeywordsBundle.Add(MaterialKeywords.LensFlare);
					_renderTargetsBundle.Add(_lensFlareUpsampleBuffer.renderTargets[num - 1]);
				}
				if (flag3)
				{
					if (_settings.glareStreaks >= 1)
					{
						_glareUpsampleBuffer0.CreateTemporary(_renderContext, num - 1, _commandBuffer, _renderTextureFormat, _useComputeShaders, _renderPipeline);
						_renderTargetsBundle.Add(_glareUpsampleBuffer0.renderTargets[num - 1]);
					}
					if (_settings.glareStreaks >= 2)
					{
						_glareUpsampleBuffer1.CreateTemporary(_renderContext, num - 1, _commandBuffer, _renderTextureFormat, _useComputeShaders, _renderPipeline);
						_renderTargetsBundle.Add(_glareUpsampleBuffer1.renderTargets[num - 1]);
					}
					if (_settings.glareStreaks >= 3)
					{
						_glareUpsampleBuffer2.CreateTemporary(_renderContext, num - 1, _commandBuffer, _renderTextureFormat, _useComputeShaders, _renderPipeline);
						_renderTargetsBundle.Add(_glareUpsampleBuffer2.renderTargets[num - 1]);
					}
					if (_settings.glareStreaks >= 4)
					{
						_glareUpsampleBuffer3.CreateTemporary(_renderContext, num - 1, _commandBuffer, _renderTextureFormat, _useComputeShaders, _renderPipeline);
						_renderTargetsBundle.Add(_glareUpsampleBuffer3.renderTargets[num - 1]);
					}
					_renderKeywordsBundle.Add(GetGlareKeyword(_settings.glareStreaks));
				}
				PrepareDraw(2, _upsampleComputeVariants, flag, flag2, flag3, _renderContext[num - 1].renderDimension);
				if (flag)
				{
					SetTexture(PipelineProperties.ShaderProperties.higherMipBloomTex, _bloomDownsampleBuffer.renderTargets[num - 1]);
					SetTexture(PipelineProperties.ShaderProperties.bloomTex, (num >= _bloomIterations) ? _bloomDownsampleBuffer.renderTargets[num] : _bloomUpsampleBuffer.renderTargets[num]);
					if (_useComputeShaders)
					{
						SetTexture(PipelineProperties.ShaderProperties.bloomTargetTex, _bloomUpsampleBuffer.renderTargets[num - 1]);
					}
				}
				if (flag2)
				{
					SetTexture(PipelineProperties.ShaderProperties.lensFlareTex, (num >= _lensFlareIterations) ? _lensFlareDownsampleBuffer.renderTargets[num] : _lensFlareUpsampleBuffer.renderTargets[num]);
					if (_useComputeShaders)
					{
						SetTexture(PipelineProperties.ShaderProperties.lensFlareTargetTex, _lensFlareUpsampleBuffer.renderTargets[num - 1]);
					}
				}
				if (flag3)
				{
					if (_settings.glareStreaks >= 1)
					{
						SetTexture(PipelineProperties.ShaderProperties.glare0Tex, (num >= _glareIterations) ? _glareDownsampleBuffer0.renderTargets[num] : _glareUpsampleBuffer0.renderTargets[num]);
					}
					if (_settings.glareStreaks >= 2)
					{
						SetTexture(PipelineProperties.ShaderProperties.glare1Tex, (num >= _glareIterations) ? _glareDownsampleBuffer1.renderTargets[num] : _glareUpsampleBuffer1.renderTargets[num]);
					}
					if (_settings.glareStreaks >= 3)
					{
						SetTexture(PipelineProperties.ShaderProperties.glare2Tex, (num >= _glareIterations) ? _glareDownsampleBuffer2.renderTargets[num] : _glareUpsampleBuffer2.renderTargets[num]);
					}
					if (_settings.glareStreaks >= 4)
					{
						SetTexture(PipelineProperties.ShaderProperties.glare3Tex, (num >= _glareIterations) ? _glareDownsampleBuffer3.renderTargets[num] : _glareUpsampleBuffer3.renderTargets[num]);
					}
					if (_useComputeShaders)
					{
						if (_settings.glareStreaks >= 1)
						{
							SetTexture(PipelineProperties.ShaderProperties.glare0TargetTex, _glareUpsampleBuffer0.renderTargets[num - 1]);
						}
						if (_settings.glareStreaks >= 2)
						{
							SetTexture(PipelineProperties.ShaderProperties.glare1TargetTex, _glareUpsampleBuffer1.renderTargets[num - 1]);
						}
						if (_settings.glareStreaks >= 3)
						{
							SetTexture(PipelineProperties.ShaderProperties.glare2TargetTex, _glareUpsampleBuffer2.renderTargets[num - 1]);
						}
						if (_settings.glareStreaks >= 4)
						{
							SetTexture(PipelineProperties.ShaderProperties.glare3TargetTex, _glareUpsampleBuffer3.renderTargets[num - 1]);
						}
					}
				}
				Draw(_renderContext[num - 1].renderDimension);
				if (flag)
				{
					if (num >= _bloomIterations)
					{
						_bloomDownsampleBuffer.ClearTemporary(_commandBuffer, num, _renderPipeline);
					}
					else
					{
						_bloomDownsampleBuffer.ClearTemporary(_commandBuffer, num, _renderPipeline);
						_bloomUpsampleBuffer.ClearTemporary(_commandBuffer, num, _renderPipeline);
					}
				}
				if (flag2)
				{
					if (num >= _lensFlareIterations)
					{
						_lensFlareDownsampleBuffer.ClearTemporary(_commandBuffer, num, _renderPipeline);
					}
					else
					{
						_lensFlareDownsampleBuffer.ClearTemporary(_commandBuffer, num, _renderPipeline);
						_lensFlareUpsampleBuffer.ClearTemporary(_commandBuffer, num, _renderPipeline);
					}
				}
				if (flag3)
				{
					if (num >= _glareIterations)
					{
						_glareDownsampleBuffer0.ClearTemporary(_commandBuffer, num, _renderPipeline);
						_glareDownsampleBuffer1.ClearTemporary(_commandBuffer, num, _renderPipeline);
						_glareDownsampleBuffer2.ClearTemporary(_commandBuffer, num, _renderPipeline);
						_glareDownsampleBuffer3.ClearTemporary(_commandBuffer, num, _renderPipeline);
					}
					else
					{
						_glareDownsampleBuffer0.ClearTemporary(_commandBuffer, num, _renderPipeline);
						_glareDownsampleBuffer1.ClearTemporary(_commandBuffer, num, _renderPipeline);
						_glareDownsampleBuffer2.ClearTemporary(_commandBuffer, num, _renderPipeline);
						_glareDownsampleBuffer3.ClearTemporary(_commandBuffer, num, _renderPipeline);
						if (_settings.glareStreaks >= 1)
						{
							_glareUpsampleBuffer0.ClearTemporary(_commandBuffer, num, _renderPipeline);
						}
						if (_settings.glareStreaks >= 2)
						{
							_glareUpsampleBuffer1.ClearTemporary(_commandBuffer, num, _renderPipeline);
						}
						if (_settings.glareStreaks >= 3)
						{
							_glareUpsampleBuffer2.ClearTemporary(_commandBuffer, num, _renderPipeline);
						}
						if (_settings.glareStreaks >= 4)
						{
							_glareUpsampleBuffer3.ClearTemporary(_commandBuffer, num, _renderPipeline);
						}
					}
				}
			}
			_bloomDownsampleBuffer.ClearTemporary(_commandBuffer, 0, _renderPipeline);
			if (_useLensFlare)
			{
				_lensFlareDownsampleBuffer.ClearTemporary(_commandBuffer, 0, _renderPipeline);
			}
			if (_useGlare)
			{
				_glareDownsampleBuffer0.ClearTemporary(_commandBuffer, 0, _renderPipeline);
				_glareDownsampleBuffer1.ClearTemporary(_commandBuffer, 0, _renderPipeline);
				_glareDownsampleBuffer2.ClearTemporary(_commandBuffer, 0, _renderPipeline);
				_glareDownsampleBuffer3.ClearTemporary(_commandBuffer, 0, _renderPipeline);
			}
			EndProfileSample(PipelineProperties.CommandBufferProperties.sampleUpsample);
		}

		private void Composite()
		{
			BeginProfileSample(PipelineProperties.CommandBufferProperties.sampleComposite);
			int variant;
			switch (_settings.debugView)
			{
			case DebugView.RawBloom:
				_renderKeywordsBundle.Add(MaterialKeywords.DebugRawBloom);
				variant = 4;
				break;
			case DebugView.RawLensFlare:
				_renderKeywordsBundle.Add(MaterialKeywords.DebugRawLensFlare);
				variant = 4;
				break;
			case DebugView.RawGlare:
				_renderKeywordsBundle.Add(MaterialKeywords.DebugRawGlare);
				variant = 4;
				break;
			case DebugView.Bloom:
				_renderKeywordsBundle.Add(MaterialKeywords.DebugBloom);
				variant = 4;
				break;
			case DebugView.LensFlare:
				_renderKeywordsBundle.Add(MaterialKeywords.DebugLensFlare);
				variant = 4;
				break;
			case DebugView.Glare:
				_renderKeywordsBundle.Add(MaterialKeywords.DebugGlare);
				_renderKeywordsBundle.Add(GetGlareKeyword(_settings.glareStreaks));
				variant = 4;
				break;
			case DebugView.Composite:
				if (_settings.workflow == Workflow.Natural)
				{
					_renderKeywordsBundle.Add(MaterialKeywords.Natural);
				}
				if (_useLensSurface)
				{
					_renderKeywordsBundle.Add(MaterialKeywords.LensSurface);
				}
				if (_useLensFlare)
				{
					_renderKeywordsBundle.Add(MaterialKeywords.LensFlare);
				}
				if (_useGlare)
				{
					_renderKeywordsBundle.Add(GetGlareKeyword(_settings.glareStreaks));
				}
				_renderKeywordsBundle.Add(MaterialKeywords.DebugComposite);
				variant = 4;
				break;
			default:
				if (_settings.workflow == Workflow.Natural)
				{
					_renderKeywordsBundle.Add(MaterialKeywords.Natural);
				}
				if (_useLensSurface)
				{
					_renderKeywordsBundle.Add(MaterialKeywords.LensSurface);
				}
				if (_useLensFlare)
				{
					_renderKeywordsBundle.Add(MaterialKeywords.LensFlare);
				}
				if (_useGlare)
				{
					_renderKeywordsBundle.Add(GetGlareKeyword(_settings.glareStreaks));
				}
				variant = 3;
				break;
			}
			if (_settings.workflow == Workflow.Natural)
			{
				_renderKeywordsBundle.Add(MaterialKeywords.Natural);
			}
			PrepareDraw(variant, _sourceContext[0].renderDimension, forcePixelShader: true);
			if (_settings.workflow == Workflow.Selective && (_settings.debugView == DebugView.RawBloom || _settings.debugView == DebugView.RawLensFlare || _settings.debugView == DebugView.RawGlare))
			{
				SetTexture(PipelineProperties.ShaderProperties.sourceTex, sourceFrameBuffer.renderTexture, forcePixelShader: true);
			}
			else
			{
				SetTexture(PipelineProperties.ShaderProperties.sourceTex, _sourceFrameBuffer, forcePixelShader: true);
				SetTexture(PipelineProperties.ShaderProperties.bloomTex, _bloomUpsampleBuffer.renderTargets[0], forcePixelShader: true);
			}
			if (_useLensSurface)
			{
				SetTexture(PipelineProperties.ShaderProperties.lensSurfaceDirtTex, _settings.lensSurfaceDirtTexture ? _settings.lensSurfaceDirtTexture : _resources.lensSurfaceDirtTextureDefault, forcePixelShader: true);
				SetTexture(PipelineProperties.ShaderProperties.lensSurfaceDiffractionTex, _settings.lensSurfaceDiffractionTexture ? _settings.lensSurfaceDiffractionTexture : _resources.lensSurfaceDiffractionTextureDefault, forcePixelShader: true);
			}
			if (_useLensFlare)
			{
				SetTexture(PipelineProperties.ShaderProperties.lensFlareTex, _lensFlareUpsampleBuffer.renderTargets[0], forcePixelShader: true);
			}
			if (_useGlare)
			{
				if (_settings.glareStreaks >= 1)
				{
					SetTexture(PipelineProperties.ShaderProperties.glare0Tex, _glareUpsampleBuffer0.renderTargets[0], forcePixelShader: true);
				}
				if (_settings.glareStreaks >= 2)
				{
					SetTexture(PipelineProperties.ShaderProperties.glare1Tex, _glareUpsampleBuffer1.renderTargets[0], forcePixelShader: true);
				}
				if (_settings.glareStreaks >= 3)
				{
					SetTexture(PipelineProperties.ShaderProperties.glare2Tex, _glareUpsampleBuffer2.renderTargets[0], forcePixelShader: true);
				}
				if (_settings.glareStreaks >= 4)
				{
					SetTexture(PipelineProperties.ShaderProperties.glare3Tex, _glareUpsampleBuffer3.renderTargets[0], forcePixelShader: true);
				}
			}
			if (_finalBlit)
			{
				_renderTargetsBundle.Add(_destinationFrameBuffer);
				Draw(_sourceContext[0].renderDimension, forcePixelShader: true);
				AfterCompositeCleanup();
			}
			else
			{
				PipelineExtensions.SetKeyword(_shaderKeywords[11].name, enable: true);
				_renderTargetsBundle.Clear();
			}
			EndProfileSample(PipelineProperties.CommandBufferProperties.sampleComposite);
		}

		internal void AfterCompositeCleanup()
		{
			_bloomUpsampleBuffer.ClearTemporary(_commandBuffer, 0, _renderPipeline);
			if (_useLensFlare)
			{
				_lensFlareUpsampleBuffer.ClearTemporary(_commandBuffer, 0, _renderPipeline);
			}
			if (_useGlare)
			{
				if (_settings.glareStreaks >= 1)
				{
					_glareUpsampleBuffer0.ClearTemporary(_commandBuffer, 0, _renderPipeline);
				}
				if (_settings.glareStreaks >= 2)
				{
					_glareUpsampleBuffer1.ClearTemporary(_commandBuffer, 0, _renderPipeline);
				}
				if (_settings.glareStreaks >= 3)
				{
					_glareUpsampleBuffer2.ClearTemporary(_commandBuffer, 0, _renderPipeline);
				}
				if (_settings.glareStreaks >= 4)
				{
					_glareUpsampleBuffer3.ClearTemporary(_commandBuffer, 0, _renderPipeline);
				}
			}
			DisableDebugKeywords();
			DisableRenderKeywords();
			if (_renderPipeline == RenderPipeline.Legacy)
			{
				PipelineExtensions.SetKeyword(_shaderKeywords[11].name, enable: false);
			}
		}
	}
}
