using System.Collections;
using System.Collections.Generic;
using Colorful;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Rendering.PostProcessing;
using UnityEngine.UI;

public class MenuManager : MonoBehaviour
{
	public bool gamePaused;

	public static MenuManager Instance;

	public string SettingsFileName = "Settings.es3";

	[Header("GAMEPLAY SETTINGS")]
	public GameObject menu;

	public Slider mouseSensitivity;

	public Toggle mouseInvert;

	public Slider volume;

	public Slider brightness;

	public Toggle vhs;

	public Toggle headbob;

	[Header("GRAPHICS SETTINGS")]
	public Dropdown resolutionDropDown;

	public Dropdown textureQuality;

	public Toggle volumetricLight;

	public Toggle bloom;

	public Toggle vSync;

	public Toggle postProcess;

	public Toggle windowedMode;

	[Header("Related Components")]
	public PostProcessVolume ppVolume;

	[Header("On Menu Close")]
	public UnityEvent MenuClose;

	private Camera mainCam;

	private PlayerController player;

	private HFPS_GameManager gameManager;

	private MouseLook playerCam;

	private InputController ufpsInput;

	private BrightnessContrastGamma brightnessFX;

	private ScreenSpaceReflections ssr;

	private AM_Inventory inventory;

	private ReadingMaterialsManager readMatManager;

	private DialogueManager diaManager;

	public Vector3 defaultBobPosRate = new Vector3(0f, 1f, 0f);

	public Vector3 defaultBobPosAmp = new Vector3(0f, 50f, 0f);

	public float defaultBobRate = 0.5f;

	private Resolution[] resolutions;

	private int currentResolution;

	private int defaultResolutionIndex;

	private bool volumeChanged;

	private bool volumeChange;

	[HideInInspector]
	public bool ForcePaused;

	private void Awake()
	{
		Instance = this;
	}

	public void ForcePause(bool freezeTime)
	{
		if (player == null)
		{
			Start();
		}
		ForcePaused = true;
		Singleton<HFPS_GameManager>.Instance.LockPlayerControls(Controller: false, Interact: false, CursorVisible: false);
		if (freezeTime)
		{
			Time.timeScale = 0f;
		}
	}

	public void ForceUnPause(bool unFreezeTime)
	{
		if (player == null)
		{
			Start();
		}
		ForcePaused = false;
		Singleton<HFPS_GameManager>.Instance.LockPlayerControls(Controller: true, Interact: true, CursorVisible: false);
		if (unFreezeTime)
		{
			Time.timeScale = 1f;
		}
	}

	private void SetupResolutionSettings()
	{
		resolutions = Screen.resolutions;
		resolutionDropDown.ClearOptions();
		List<string> list = new List<string>();
		defaultResolutionIndex = 0;
		for (int i = 0; i < resolutions.Length; i++)
		{
			string item = resolutions[i].width + " x " + resolutions[i].height;
			if (!list.Contains(item))
			{
				list.Add(item);
			}
			if (resolutions[i].width == Screen.currentResolution.width && resolutions[i].height == Screen.currentResolution.height)
			{
				defaultResolutionIndex = i;
			}
		}
		resolutionDropDown.AddOptions(list);
		resolutionDropDown.value = defaultResolutionIndex;
		resolutionDropDown.RefreshShownValue();
	}

	private void Start()
	{
		SetupResolutionSettings();
		ppVolume.profile.TryGetSettings<ScreenSpaceReflections>(out ssr);
		player = Singleton<PlayerController>.Instance;
		ufpsInput = Singleton<InputController>.Instance;
		mainCam = Camera.main;
		brightnessFX = mainCam.GetComponent<BrightnessContrastGamma>();
		playerCam = MouseLook.Instance;
		inventory = AM_Inventory.Instance;
		readMatManager = ReadingMaterialsManager.Instance;
		diaManager = DialogueManager.Instance;
		gameManager = Singleton<HFPS_GameManager>.Instance;
		LoadPlayerSettings();
		ApplySettings();
		if (!volumeChange)
		{
			AudioListener.volume = 0f;
		}
	}

	private void LoadPlayerSettings()
	{
		mouseSensitivity.value = ES3.Load("mouseSensitivity", SettingsFileName, 1.5f);
		volume.value = ES3.Load("audioVolume", SettingsFileName, 1f);
		brightness.value = ES3.Load("brightness", SettingsFileName, 1f);
		vhs.isOn = ES3.Load("vhs", SettingsFileName, defaultValue: true);
		headbob.isOn = ES3.Load("headbob", SettingsFileName, defaultValue: true);
		mouseInvert.isOn = ES3.Load("mouseInvert", SettingsFileName, defaultValue: false);
		resolutionDropDown.value = ES3.Load("resolution", SettingsFileName, defaultResolutionIndex);
		textureQuality.value = ES3.Load("textureQuality", SettingsFileName, 0);
		volumetricLight.isOn = ES3.Load("volumetricLight", SettingsFileName, defaultValue: true);
		bloom.isOn = ES3.Load("bloom", SettingsFileName, defaultValue: true);
		vSync.isOn = ES3.Load("vSync", SettingsFileName, defaultValue: true);
		postProcess.isOn = ES3.Load("postProcess", SettingsFileName, defaultValue: false);
		windowedMode.isOn = ES3.Load("windowedMode", SettingsFileName, defaultValue: false);
	}

	private void SavePlayerPref()
	{
		SaveGraphicsSettings();
		SaveGameplaySettings();
	}

	private void SaveGraphicsSettings()
	{
		ES3.Save("resolution", resolutionDropDown.value, SettingsFileName);
		ES3.Save("textureQuality", textureQuality.value, SettingsFileName);
		ES3.Save("volumetricLight", volumetricLight.isOn, SettingsFileName);
		ES3.Save("bloom", bloom.isOn, SettingsFileName);
		ES3.Save("vSync", vSync.isOn, SettingsFileName);
		ES3.Save("postProcess", postProcess.isOn, SettingsFileName);
		ES3.Save("windowedMode", windowedMode.isOn, SettingsFileName);
	}

	private void SaveGameplaySettings()
	{
		ES3.Save("mouseSensitivity", mouseSensitivity.value, SettingsFileName);
		ES3.Save("mouseInvert", mouseInvert.isOn, SettingsFileName);
		ES3.Save("audioVolume", volume.value, SettingsFileName);
		ES3.Save("brightness", brightness.value, SettingsFileName);
		ES3.Save("vhs", vhs.isOn, SettingsFileName);
		ES3.Save("headbob", headbob.isOn, SettingsFileName);
	}

	public void GameplayDefault()
	{
		mouseSensitivity.value = 1f;
		mouseInvert.isOn = false;
		volume.value = 1f;
		brightness.value = 1f;
		vhs.isOn = true;
		headbob.isOn = true;
		vhs.isOn = true;
		headbob.isOn = true;
		mouseInvert.isOn = false;
		SavePlayerPref();
	}

	public void GraphicsDefault()
	{
		resolutionDropDown.value = defaultResolutionIndex;
		textureQuality.value = 0;
		volumetricLight.isOn = true;
		bloom.isOn = true;
		vSync.isOn = true;
		postProcess.isOn = false;
		SavePlayerPref();
	}

	private bool CheckPlayerState()
	{
		bool result = false;
		if (!menu.activeSelf)
		{
			if (!inventory.isOpen && !gameManager.isPlayerLocked && !readMatManager.reading && !diaManager.dialogueShown)
			{
				result = true;
			}
		}
		else
		{
			result = true;
		}
		if (inventory.isOpen)
		{
			inventory.InventoryClose();
		}
		if (ForcePaused)
		{
			result = false;
		}
		return result;
	}

	private IEnumerator FadeInSound()
	{
		volumeChange = true;
		yield return new WaitForSeconds(7f);
		volumeChanged = true;
		AudioListener.volume = volume.value;
	}

	private void Update()
	{
		if (!volumeChange)
		{
			StartCoroutine(FadeInSound());
		}
		if (!volumeChanged)
		{
			AudioListener.volume += Time.deltaTime * 0.15f;
		}
		if (Input.GetKeyDown(KeyCode.Escape) && CheckPlayerState())
		{
			gamePaused = true;
			menu.SetActive(!menu.activeSelf);
			Cursor.lockState = CursorLockMode.None;
			Cursor.visible = true;
			Time.timeScale = 0f;
			if (!menu.activeSelf)
			{
				Time.timeScale = 1f;
				gamePaused = false;
				MenuClose.Invoke();
				Cursor.lockState = CursorLockMode.Locked;
				Cursor.visible = false;
				SavePlayerPref();
				gameManager.LockPlayerControls(Controller: true, Interact: true, CursorVisible: false);
			}
			else
			{
				gameManager.LockPlayerControls(Controller: false, Interact: false, CursorVisible: false);
			}
		}
	}

	public void ApplySettings()
	{
		SetGameplay();
		SetGraphics();
	}

	public void SetResolution(int resolutionIndex)
	{
		Resolution resolution = resolutions[resolutionIndex];
		Screen.SetResolution(resolution.width, resolution.height, Screen.fullScreen);
		Debug.Log(resolution.width + " " + resolution.height);
	}

	public void SetGraphics()
	{
		Resolution resolution = resolutions[resolutionDropDown.value];
		Screen.SetResolution(resolution.width, resolution.height, Screen.fullScreen);
		QualitySettings.masterTextureLimit = textureQuality.value;
		if (vSync.isOn)
		{
			QualitySettings.vSyncCount = 1;
		}
		else
		{
			QualitySettings.vSyncCount = 0;
		}
		if (postProcess.isOn)
		{
			ssr.enabled.value = true;
		}
		else
		{
			ssr.enabled.value = false;
		}
		if (windowedMode.isOn)
		{
			Screen.SetResolution(Screen.currentResolution.width, Screen.currentResolution.height, fullscreen: false);
		}
		else
		{
			Screen.SetResolution(Screen.currentResolution.width, Screen.currentResolution.height, fullscreen: true);
		}
	}

	public void SetGameplay()
	{
		_ = headbob.isOn;
		playerCam.sensitivityX = mouseSensitivity.value;
		playerCam.sensitivityY = mouseSensitivity.value;
		if (mouseInvert.isOn)
		{
			Debug.Log("invert = true");
		}
		else
		{
			Debug.Log("invert = false");
		}
		brightnessFX.Brightness = brightness.value;
		AudioListener.volume = volume.value;
	}
}
