using System.Collections.Generic;
using System.Linq;
using BeautifyEffect;
using Colorful;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;
using UnityEngine.UI;

public class UICustomOptions : MonoBehaviour
{
	private ConfigHandler configHandler;

	private InputController inputController;

	public PostProcessVolume postProcessing;

	public GraphicScriptable graphicSettings;

	[Header("Objects")]
	public GameObject DuplicateInputGo;

	public Button ApplyButton;

	public Button BackButton;

	[Header("General")]
	public Slider VolumeSlider;

	public Slider SensitivitySlider;

	public Slider BrightnessSlider;

	public BrightnessContrastGamma brightness;

	[Header("General Graphic")]
	public Toggle GrainToggle;

	public Toggle BloomToggle;

	public Toggle MotionBlurToggle;

	public Toggle AmbientOccToggle;

	public Toggle HeadBobToggle;

	public Toggle FirstPersonToggle;

	private PlayerController playerCtrl;

	[Header("Advanced Graphic")]
	public Dropdown ResolutionDropdown;

	private int ResolutionLevel;

	private bool resChanged;

	public Dropdown QualityDropdown;

	private int QualityLevel;

	private bool qChanged;

	public Dropdown AntialiasingDropdown;

	private int AntialiasingLevel;

	private bool antiaChanged;

	public Dropdown AnisotropicDropdown;

	private int AnisotropicLevel;

	private bool anisoChanged;

	public Dropdown TextureQualityDropdown;

	private int TextureQualityLevel;

	private bool tqChanged;

	public Dropdown BlendWeightsDropdown;

	private int BlendWeightsLevel;

	private bool bwChanged;

	public Dropdown VSyncDropdown;

	private int VSyncLevel;

	private bool vsyncChanged;

	public Dropdown ShadowResolutionDropdown;

	private int ShadowResolutionLevel;

	private bool swResChanged;

	public Dropdown ShadowQualityDropdown;

	private int ShadowQualityLevel;

	private bool swQChanged;

	public Dropdown ShadowCascadesDropdown;

	private int ShadowCascadesLevel;

	private bool swCasChanged;

	public Dropdown ShadowProjecionDropdown;

	private int ShadowProjecionLevel;

	private bool swProjChanged;

	public Dropdown ScreenSpaceReflectionDropDown;

	private int ScreenSpaceReflectionLevel;

	private bool ScreenSpaceReflectionChanged;

	public Slider ShadowDistanceSlider;

	public Toggle FullscreenToggle;

	private bool fullscreenChanged;

	public Text shadowDistanceText;

	public Toggle DepthOfField;

	public Toggle VHSEffect;

	[Header("Other settings")]
	public postVHSPro vhsFilter;

	public Grain _Grain;

	public ScreenSpaceReflections _SSR;

	private Beautify beautify;

	[HideInInspector]
	public string RewriteKeycode;

	private bool fullscreen;

	private bool custom;

	private bool isLoaded;

	private Resolution[] Resolutions;

	private void Awake()
	{
		brightness = Camera.main.GetComponent<BrightnessContrastGamma>();
		if (vhsFilter == null)
		{
			vhsFilter = Object.FindObjectOfType<postVHSPro>();
		}
		beautify = Object.FindObjectOfType<Beautify>();
		Resolutions = Screen.resolutions.Select((Resolution resolution) => new Resolution
		{
			width = resolution.width,
			height = resolution.height
		}).Distinct().Reverse()
			.ToArray();
		if ((bool)GetComponent<ConfigHandler>() && (bool)GetComponent<InputController>())
		{
			configHandler = GetComponent<ConfigHandler>();
			inputController = GetComponent<InputController>();
		}
		else
		{
			Debug.LogError("Options Error: UICustomOptions does not work without ConfigHandler and InputController script!");
		}
		if (postProcessing != null)
		{
			postProcessing.profile.TryGetSettings<Grain>(out _Grain);
			postProcessing.profile.TryGetSettings<ScreenSpaceReflections>(out _SSR);
		}
	}

	private void Start()
	{
		playerCtrl = Singleton<HFPS_GameManager>.Instance.Player.GetComponent<PlayerController>();
		if ((bool)configHandler || (bool)inputController)
		{
			SetResolutions();
			SetQualities();
			UpdateOptions(!GetComponent<HFPS_GameManager>());
			SetDropdownListeners();
			ResolutionDropdown.value = GetCurrentResolution();
			FullscreenToggle.isOn = Screen.fullScreen;
			fullscreen = Screen.fullScreen;
			if ((bool)postProcessing)
			{
				GrainToggle.isOn = _Grain.active;
			}
			resChanged = false;
			fullscreenChanged = false;
			HeadBobToggle.isOn = playerCtrl.headbob;
			SetDefaultGeneral();
			ApplyAllSettings();
		}
	}

	private void Update()
	{
		if ((bool)configHandler || (bool)inputController)
		{
			shadowDistanceText.text = ShadowDistanceSlider.value.ToString();
			if (!qChanged && isLoaded && (antiaChanged || anisoChanged || tqChanged || bwChanged || vsyncChanged || swResChanged || swQChanged || swCasChanged || swProjChanged))
			{
				custom = true;
				QualityLevel = GetCustomQuality();
				QualityDropdown.value = GetCustomQuality();
			}
			SetVHS();
			SetDepthOfField();
		}
	}

	public void SetVHS()
	{
		if (VHSEffect.isOn)
		{
			vhsFilter.enabled = true;
		}
		else
		{
			vhsFilter.enabled = false;
		}
	}

	public void SetDepthOfField()
	{
		if (DepthOfField.isOn)
		{
			beautify.depthOfField = true;
		}
		else
		{
			beautify.depthOfField = false;
		}
	}

	private void SetResolutions()
	{
		ResolutionDropdown.options.Clear();
		for (int i = 0; i < Resolutions.Length; i++)
		{
			ResolutionDropdown.options.Add(new Dropdown.OptionData(Resolutions[i].width + "x" + Resolutions[i].height));
		}
		ResolutionDropdown.RefreshShownValue();
	}

	private int GetCurrentResolution()
	{
		for (int i = 0; i < ResolutionDropdown.options.Count; i++)
		{
			string[] array = ResolutionDropdown.options[i].text.Split('x');
			if (Screen.width.ToString() == array[0] && Screen.height.ToString() == array[1])
			{
				return i;
			}
		}
		return 0;
	}

	private void SetQualities()
	{
		QualityDropdown.options.Clear();
		for (int i = 0; i < graphicSettings.qualityLevels.Count; i++)
		{
			QualityDropdown.options.Add(new Dropdown.OptionData(graphicSettings.qualityLevels[i].QualityName));
		}
		QualityDropdown.options.Add(new Dropdown.OptionData("Custom"));
		QualityDropdown.RefreshShownValue();
	}

	private int GetCustomQuality()
	{
		return QualityDropdown.options.Count - 1;
	}

	private void UpdateOptions(bool Apply)
	{
		if (configHandler.ContainsSection("Graphic") && configHandler.ContainsSection("Game"))
		{
			DeserializeSettings(Apply);
			return;
		}
		QualityDropdown.value = QualitySettings.GetQualityLevel();
		QualityLevel = QualitySettings.GetQualityLevel();
		AntialiasingDropdown.value = DDAntialiasingLevel(QualitySettings.antiAliasing);
		AnisotropicDropdown.value = (int)QualitySettings.anisotropicFiltering;
		TextureQualityDropdown.value = DDTextureQuality(QualitySettings.masterTextureLimit);
		BlendWeightsDropdown.value = DDBlendWeightsLevel((int)QualitySettings.skinWeights);
		VSyncDropdown.value = QualitySettings.vSyncCount;
		ShadowResolutionDropdown.value = (int)QualitySettings.shadowResolution;
		ShadowQualityDropdown.value = (int)QualitySettings.shadows;
		ShadowCascadesDropdown.value = DDSCascadesLevel(QualitySettings.shadowCascades);
		ShadowProjecionDropdown.value = (int)QualitySettings.shadowProjection;
		ShadowDistanceSlider.value = QualitySettings.shadowDistance;
		ScreenSpaceReflectionDropDown.value = (int)_SSR.preset.value;
		SerializeGraphic();
		isLoaded = true;
	}

	private void SetDropdownListeners()
	{
		ResolutionDropdown.onValueChanged.AddListener(delegate
		{
			OnResolutionDropdownChange(ResolutionDropdown);
		});
		QualityDropdown.onValueChanged.AddListener(delegate
		{
			OnQualityDropdownChange(QualityDropdown);
		});
		AntialiasingDropdown.onValueChanged.AddListener(delegate
		{
			OnAntialiasingDropdownChange(AntialiasingDropdown);
		});
		AnisotropicDropdown.onValueChanged.AddListener(delegate
		{
			OnAnisotropicDropdownChange(AnisotropicDropdown);
		});
		TextureQualityDropdown.onValueChanged.AddListener(delegate
		{
			OnTextureQualityDropdownChange(TextureQualityDropdown);
		});
		BlendWeightsDropdown.onValueChanged.AddListener(delegate
		{
			OnBlendWeightsDropdownChange(BlendWeightsDropdown);
		});
		VSyncDropdown.onValueChanged.AddListener(delegate
		{
			OnVSyncDropdownChange(VSyncDropdown);
		});
		ShadowResolutionDropdown.onValueChanged.AddListener(delegate
		{
			OnShadowResolutionDropdownChange(ShadowResolutionDropdown);
		});
		ShadowQualityDropdown.onValueChanged.AddListener(delegate
		{
			OnShadowQualityDropdownChange(ShadowQualityDropdown);
		});
		ShadowCascadesDropdown.onValueChanged.AddListener(delegate
		{
			OnShadowCascadesDropdownChange(ShadowCascadesDropdown);
		});
		ShadowProjecionDropdown.onValueChanged.AddListener(delegate
		{
			OnShadowProjecionDropdownChange(ShadowProjecionDropdown);
		});
		FullscreenToggle.onValueChanged.AddListener(delegate
		{
			OnFullscreenChange(FullscreenToggle);
		});
		ScreenSpaceReflectionDropDown.onValueChanged.AddListener(delegate
		{
			OnScreenSpaceReflectionDropdownChange(ScreenSpaceReflectionDropDown);
		});
	}

	private void OnDestroy()
	{
		if (ResolutionDropdown != null)
		{
			ResolutionDropdown.onValueChanged.RemoveAllListeners();
		}
		if (QualityDropdown != null)
		{
			QualityDropdown.onValueChanged.RemoveAllListeners();
		}
		if (AntialiasingDropdown != null)
		{
			AntialiasingDropdown.onValueChanged.RemoveAllListeners();
		}
		if (AnisotropicDropdown != null)
		{
			AnisotropicDropdown.onValueChanged.RemoveAllListeners();
		}
		if (TextureQualityDropdown != null)
		{
			TextureQualityDropdown.onValueChanged.RemoveAllListeners();
		}
		if (BlendWeightsDropdown != null)
		{
			BlendWeightsDropdown.onValueChanged.RemoveAllListeners();
		}
		if (VSyncDropdown != null)
		{
			VSyncDropdown.onValueChanged.RemoveAllListeners();
		}
		if (ShadowResolutionDropdown != null)
		{
			ShadowResolutionDropdown.onValueChanged.RemoveAllListeners();
		}
		if (ShadowQualityDropdown != null)
		{
			ShadowQualityDropdown.onValueChanged.RemoveAllListeners();
		}
		if (ShadowCascadesDropdown != null)
		{
			ShadowCascadesDropdown.onValueChanged.RemoveAllListeners();
		}
		if (ShadowProjecionDropdown != null)
		{
			ShadowProjecionDropdown.onValueChanged.RemoveAllListeners();
		}
		if (ScreenSpaceReflectionDropDown != null)
		{
			ScreenSpaceReflectionDropDown.onValueChanged.RemoveAllListeners();
		}
	}

	public void Rewrite()
	{
		inputController.Rewrite(RewriteKeycode);
		DuplicateInputGo.SetActive(value: false);
	}

	public void BackRewrite()
	{
		inputController.BackRewrite();
		DuplicateInputGo.SetActive(value: false);
	}

	public void ApplyAllSettings()
	{
		ApplyGeneral();
		ApplyGraphic(Serialize: true);
		ApplyControls();
		configHandler.ShowSpinner(1.5f);
	}

	public void SetDefaultGeneral()
	{
		VolumeSlider.value = 1f;
		SensitivitySlider.value = 2f;
		BrightnessSlider.value = -40f;
		playerCtrl.headbob = true;
	}

	public void SetDefaultGraphics(bool Serialize)
	{
		if (!Serialize)
		{
			antiaChanged = true;
			anisoChanged = true;
			tqChanged = true;
			bwChanged = true;
			vsyncChanged = true;
			swResChanged = true;
			swQChanged = true;
			swCasChanged = true;
			swProjChanged = true;
			fullscreenChanged = true;
			resChanged = true;
		}
		if ((bool)postProcessing)
		{
			_Grain.active = GrainToggle.isOn;
		}
		if (antiaChanged)
		{
			QualitySettings.antiAliasing = ConvertAALevel(AntialiasingLevel);
			antiaChanged = false;
		}
		if (anisoChanged)
		{
			QualitySettings.anisotropicFiltering = (AnisotropicFiltering)AnisotropicLevel;
			anisoChanged = false;
		}
		if (tqChanged)
		{
			QualitySettings.masterTextureLimit = ConvertTQLevel(TextureQualityLevel);
			tqChanged = false;
		}
		if (bwChanged)
		{
			QualitySettings.skinWeights = (SkinWeights)ConvertBWLevel(BlendWeightsLevel);
			bwChanged = false;
		}
		if (swResChanged)
		{
			QualitySettings.shadowResolution = (ShadowResolution)ShadowResolutionLevel;
			swResChanged = false;
		}
		if (swQChanged)
		{
			QualitySettings.shadows = (ShadowQuality)ShadowQualityLevel;
			swQChanged = false;
		}
		if (swCasChanged)
		{
			QualitySettings.shadowCascades = ConvertSCLevel(ShadowCascadesLevel);
			swCasChanged = false;
		}
		if (swProjChanged)
		{
			QualitySettings.shadowProjection = (ShadowProjection)ShadowProjecionLevel;
			swProjChanged = false;
		}
		if (fullscreenChanged)
		{
			FullscreenToggle.isOn = true;
			fullscreen = true;
			Screen.fullScreen = fullscreen;
			fullscreenChanged = false;
		}
		if (resChanged)
		{
			Resolution resolution = Resolutions[0];
			Screen.SetResolution(resolution.width, resolution.height, fullscreen);
			ResolutionDropdown.value = 0;
			resChanged = false;
		}
		if (vsyncChanged)
		{
			VSyncLevel = 0;
			QualitySettings.vSyncCount = VSyncLevel;
			VSyncDropdown.value = VSyncLevel;
			vsyncChanged = false;
		}
		DepthOfField.isOn = true;
		VHSEffect.isOn = true;
		vhsFilter.enabled = true;
		if (Serialize)
		{
			SerializeGraphic();
		}
	}

	public void SetDefaultControls()
	{
		for (int i = 0; i < inputController.InputGOList.Count; i++)
		{
			Object.Destroy(inputController.InputGOList[i]);
		}
		inputController.InputGOList.Clear();
		inputController.InputsList.Clear();
		inputController.GenerateInputs(useDefault: true);
	}

	private void ApplyGeneral()
	{
		if ((bool)configHandler)
		{
			configHandler.Serialize("Game", "Volume", VolumeSlider.value.ToString());
			configHandler.Serialize("Game", "Sensitivity", SensitivitySlider.value.ToString());
			configHandler.Serialize("Game", "Brightness", BrightnessSlider.value.ToString());
			configHandler.Serialize("Game", "HeadBob", HeadBobToggle.isOn.ToString());
			configHandler.Serialize("Game", "FirstPerson", FirstPersonToggle.isOn.ToString());
		}
		playerCtrl.headbob = HeadBobToggle.isOn;
		brightness.Brightness = BrightnessSlider.value;
	}

	private void ApplyGraphic(bool Serialize)
	{
		if (!Serialize)
		{
			antiaChanged = true;
			anisoChanged = true;
			tqChanged = true;
			bwChanged = true;
			vsyncChanged = true;
			swResChanged = true;
			swQChanged = true;
			swCasChanged = true;
			swProjChanged = true;
		}
		if ((bool)postProcessing)
		{
			_Grain.active = GrainToggle.isOn;
		}
		if (antiaChanged)
		{
			QualitySettings.antiAliasing = ConvertAALevel(AntialiasingLevel);
			antiaChanged = false;
		}
		if (anisoChanged)
		{
			QualitySettings.anisotropicFiltering = (AnisotropicFiltering)AnisotropicLevel;
			anisoChanged = false;
		}
		if (tqChanged)
		{
			QualitySettings.masterTextureLimit = ConvertTQLevel(TextureQualityLevel);
			tqChanged = false;
		}
		if (bwChanged)
		{
			QualitySettings.skinWeights = (SkinWeights)ConvertBWLevel(BlendWeightsLevel);
			bwChanged = false;
		}
		if (swResChanged)
		{
			QualitySettings.shadowResolution = (ShadowResolution)ShadowResolutionLevel;
			swResChanged = false;
		}
		if (swQChanged)
		{
			QualitySettings.shadows = (ShadowQuality)ShadowQualityLevel;
			swQChanged = false;
		}
		if (swCasChanged)
		{
			QualitySettings.shadowCascades = ConvertSCLevel(ShadowCascadesLevel);
			swCasChanged = false;
		}
		if (swProjChanged)
		{
			QualitySettings.shadowProjection = (ShadowProjection)ShadowProjecionLevel;
			swProjChanged = false;
		}
		if (fullscreenChanged)
		{
			Screen.fullScreen = fullscreen;
			fullscreenChanged = false;
		}
		if (ScreenSpaceReflectionChanged)
		{
			_SSR.preset.value = (ScreenSpaceReflectionPreset)ScreenSpaceReflectionLevel;
			ScreenSpaceReflectionChanged = false;
		}
		if (resChanged)
		{
			Resolution resolution = Resolutions[ResolutionLevel];
			Screen.SetResolution(resolution.width, resolution.height, fullscreen);
			resChanged = false;
		}
		if (vsyncChanged)
		{
			QualitySettings.vSyncCount = VSyncLevel;
			vsyncChanged = false;
		}
		if (Serialize)
		{
			SerializeGraphic();
		}
	}

	private void ApplyControls()
	{
		if ((bool)GetComponent<InputController>())
		{
			GetComponent<InputController>().RefreshInputs();
		}
		else
		{
			Debug.LogError("Options Error: InputController script does not found!");
		}
	}

	public void SetGraphicSettings(int GraphicLevel)
	{
		string text = QualityDropdown.options[QualityDropdown.value].text;
		foreach (GraphicScriptable.QualityLevels qualityLevel in graphicSettings.qualityLevels)
		{
			if (qualityLevel.QualityName == text)
			{
				AntialiasingDropdown.value = (int)qualityLevel.m_Antialiasing;
				AnisotropicDropdown.value = (int)qualityLevel.m_AnisotropicFiltering;
				TextureQualityDropdown.value = (int)qualityLevel.m_TextureQuality;
				BlendWeightsDropdown.value = (int)qualityLevel.m_BlendWeights;
				VSyncDropdown.value = (int)qualityLevel.m_VSync;
				ShadowResolutionDropdown.value = (int)qualityLevel.m_ShadowResolution;
				ShadowQualityDropdown.value = (int)qualityLevel.m_ShadowQuality;
				ShadowCascadesDropdown.value = (int)qualityLevel.m_ShadowCascades;
				ShadowProjecionDropdown.value = (int)qualityLevel.m_ShadowProjection;
				ShadowDistanceSlider.value = qualityLevel.m_ShadowDistance;
			}
		}
	}

	private void SerializeGraphic()
	{
		configHandler.Serialize("Graphic", new Dictionary<string, string>
		{
			{
				"PostP_Grain",
				GrainToggle.isOn.ToString()
			},
			{
				"PostP_Bloom",
				BloomToggle.isOn.ToString()
			},
			{
				"PostP_MotionBlur",
				MotionBlurToggle.isOn.ToString()
			},
			{
				"PostP_AmbientOcclusion",
				AmbientOccToggle.isOn.ToString()
			},
			{
				"GraphicQuality",
				QualityDropdown.value.ToString()
			},
			{
				"Antialiasing",
				AntialiasingDropdown.value.ToString()
			},
			{
				"Anisotropic",
				AnisotropicDropdown.value.ToString()
			},
			{
				"TextureQuality",
				TextureQualityDropdown.value.ToString()
			},
			{
				"BlendWeight",
				BlendWeightsDropdown.value.ToString()
			},
			{
				"VSync",
				VSyncDropdown.value.ToString()
			},
			{
				"ShadowResolution",
				ShadowResolutionDropdown.value.ToString()
			},
			{
				"ScreenSpaceResolution",
				ScreenSpaceReflectionDropDown.value.ToString()
			},
			{
				"ShadowQuality",
				ShadowQualityDropdown.value.ToString()
			},
			{
				"ShadowCascades",
				ShadowCascadesDropdown.value.ToString()
			},
			{
				"ShadowProjecion",
				ShadowProjecionDropdown.value.ToString()
			},
			{
				"ShadowDistance",
				ShadowDistanceSlider.value.ToString()
			},
			{
				"HeadBob",
				HeadBobToggle.isOn.ToString()
			},
			{
				"FirstPerson",
				FirstPersonToggle.isOn.ToString()
			}
		});
	}

	private void DeserializeSettings(bool Apply)
	{
		GrainToggle.isOn = configHandler.Deserialize<bool>("Graphic", "PostP_Grain");
		BloomToggle.isOn = configHandler.Deserialize<bool>("Graphic", "PostP_Bloom");
		MotionBlurToggle.isOn = configHandler.Deserialize<bool>("Graphic", "PostP_MotionBlur");
		AmbientOccToggle.isOn = configHandler.Deserialize<bool>("Graphic", "PostP_AmbientOcclusion");
		QualityLevel = configHandler.Deserialize<int>("Graphic", "GraphicQuality");
		QualityDropdown.value = QualityLevel;
		AntialiasingLevel = configHandler.Deserialize<int>("Graphic", "Antialiasing");
		AntialiasingDropdown.value = AntialiasingLevel;
		AnisotropicLevel = configHandler.Deserialize<int>("Graphic", "Anisotropic");
		AnisotropicDropdown.value = AnisotropicLevel;
		TextureQualityLevel = configHandler.Deserialize<int>("Graphic", "TextureQuality");
		TextureQualityDropdown.value = TextureQualityLevel;
		BlendWeightsLevel = configHandler.Deserialize<int>("Graphic", "BlendWeight");
		BlendWeightsDropdown.value = BlendWeightsLevel;
		VSyncLevel = configHandler.Deserialize<int>("Graphic", "VSync");
		VSyncDropdown.value = VSyncLevel;
		ShadowResolutionLevel = configHandler.Deserialize<int>("Graphic", "ShadowResolution");
		ShadowResolutionDropdown.value = ShadowResolutionLevel;
		ShadowQualityLevel = configHandler.Deserialize<int>("Graphic", "ShadowQuality");
		ShadowQualityDropdown.value = ShadowQualityLevel;
		ScreenSpaceReflectionLevel = configHandler.Deserialize<int>("Graphic", "ScreenSpaceResolution");
		ShadowQualityDropdown.value = ScreenSpaceReflectionLevel;
		ShadowCascadesLevel = configHandler.Deserialize<int>("Graphic", "ShadowCascades");
		ShadowCascadesDropdown.value = ShadowCascadesLevel;
		ShadowProjecionLevel = configHandler.Deserialize<int>("Graphic", "ShadowProjecion");
		ShadowProjecionDropdown.value = ShadowProjecionLevel;
		ShadowDistanceSlider.value = configHandler.Deserialize<int>("Graphic", "ShadowDistance");
		VolumeSlider.value = configHandler.Deserialize<float>("Game", "Volume");
		SensitivitySlider.value = configHandler.Deserialize<float>("Game", "Sensitivity");
		BrightnessSlider.value = configHandler.Deserialize<float>("Game", "Brightness");
		HeadBobToggle.isOn = configHandler.Deserialize<bool>("Game", "Headbob");
		FirstPersonToggle.isOn = configHandler.Deserialize<bool>("Game", "FirstPerson");
		ApplyGraphic(Apply);
		isLoaded = true;
	}

	private int ConvertAALevel(int Level)
	{
		return Level switch
		{
			0 => 0, 
			1 => 2, 
			2 => 4, 
			3 => 8, 
			_ => 0, 
		};
	}

	private int ConvertTQLevel(int Level)
	{
		return Level switch
		{
			0 => 0, 
			1 => 1, 
			2 => 2, 
			3 => 3, 
			_ => 0, 
		};
	}

	private int ConvertBWLevel(int Level)
	{
		return Level switch
		{
			0 => 1, 
			1 => 2, 
			2 => 4, 
			_ => 0, 
		};
	}

	private int ConvertSCLevel(int Level)
	{
		return Level switch
		{
			0 => 0, 
			1 => 2, 
			2 => 4, 
			_ => 0, 
		};
	}

	private int DDAntialiasingLevel(int Level)
	{
		return Level switch
		{
			0 => 0, 
			2 => 1, 
			4 => 2, 
			8 => 3, 
			_ => 0, 
		};
	}

	private int DDTextureQuality(int Level)
	{
		return Level switch
		{
			0 => 3, 
			1 => 2, 
			2 => 1, 
			3 => 0, 
			_ => 0, 
		};
	}

	private int DDBlendWeightsLevel(int Level)
	{
		return Level switch
		{
			1 => 0, 
			2 => 1, 
			4 => 2, 
			_ => 0, 
		};
	}

	private int DDSCascadesLevel(int Level)
	{
		return Level switch
		{
			0 => 0, 
			2 => 1, 
			4 => 2, 
			_ => 0, 
		};
	}

	public void OnFullscreenChange(Toggle toggle)
	{
		fullscreen = toggle.isOn;
		fullscreenChanged = true;
	}

	public void OnResolutionDropdownChange(Dropdown dropdown)
	{
		ResolutionLevel = dropdown.value;
		resChanged = true;
	}

	public void OnQualityDropdownChange(Dropdown dropdown)
	{
		if (!custom)
		{
			SetGraphicSettings(QualityLevel);
			qChanged = true;
		}
		QualityLevel = dropdown.value;
	}

	public void OnAntialiasingDropdownChange(Dropdown dropdown)
	{
		AntialiasingLevel = dropdown.value;
		antiaChanged = true;
	}

	public void OnAnisotropicDropdownChange(Dropdown dropdown)
	{
		AnisotropicLevel = dropdown.value;
		anisoChanged = true;
	}

	public void OnTextureQualityDropdownChange(Dropdown dropdown)
	{
		TextureQualityLevel = dropdown.value;
		tqChanged = true;
	}

	public void OnBlendWeightsDropdownChange(Dropdown dropdown)
	{
		BlendWeightsLevel = dropdown.value;
		bwChanged = true;
	}

	public void OnVSyncDropdownChange(Dropdown dropdown)
	{
		VSyncLevel = dropdown.value;
		vsyncChanged = true;
	}

	public void OnShadowResolutionDropdownChange(Dropdown dropdown)
	{
		ShadowResolutionLevel = dropdown.value;
		swResChanged = true;
	}

	public void OnShadowQualityDropdownChange(Dropdown dropdown)
	{
		ShadowQualityLevel = dropdown.value;
		swQChanged = true;
	}

	public void OnShadowCascadesDropdownChange(Dropdown dropdown)
	{
		ShadowCascadesLevel = dropdown.value;
		swCasChanged = true;
	}

	public void OnShadowProjecionDropdownChange(Dropdown dropdown)
	{
		ShadowProjecionLevel = dropdown.value;
		swProjChanged = true;
	}

	public void OnScreenSpaceReflectionDropdownChange(Dropdown dropdown)
	{
		ScreenSpaceReflectionLevel = dropdown.value;
		ScreenSpaceReflectionChanged = true;
	}
}
