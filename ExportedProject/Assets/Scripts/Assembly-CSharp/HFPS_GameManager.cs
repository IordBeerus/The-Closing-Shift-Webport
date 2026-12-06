using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class HFPS_GameManager : Singleton<HFPS_GameManager>
{
	private ConfigHandler configHandler;

	[Header("Main")]
	public bool disablePause;

	[HideInInspector]
	public GameObject Player;

	public string m_sceneLoader;

	[HideInInspector]
	public GameObject PlayerCamera;

	private SaveGameHandler saveHandler;

	[HideInInspector]
	public InputController inputManager;

	[HideInInspector]
	public Inventory inventoryScript;

	[HideInInspector]
	public ScriptManager scriptManager;

	[HideInInspector]
	public HealthManager healthManager;

	[Header("Cursor")]
	public bool m_ShowCursor;

	[Header("Game Panels")]
	public GameObject PauseGamePanel;

	public GameObject MainGamePanel;

	public GameObject PlayerDeadPanel;

	public GameObject TabButtonPanel;

	public GameObject OptionsPanel;

	[Header("Pause UI")]
	public KeyCode ShowPauseMenuKey = KeyCode.Escape;

	public bool reallyPause;

	[HideInInspector]
	[Header("Paper UI")]
	public GameObject PaperTextUI;

	public Text PaperReadText;

	[Header("UI Percentagles")]
	public GameObject LightPercentagle;

	private Sprite defaultIcon;

	private Slider lightSlider;

	private Image lightBackground;

	[Header("Valve UI")]
	public Slider ValveSlider;

	[Header("Notification UI")]
	public GameObject NotificationsPanel;

	public GameObject SaveNotification;

	public GameObject NotificationPanel;

	public GameObject NotificationPrefab;

	public Sprite WarningSprite;

	public float saveFadeSpeed;

	private List<GameObject> Notifications = new List<GameObject>();

	private List<GameObject> PickupMessages = new List<GameObject>();

	[Header("Hints UI")]
	public GameObject ExamineNotification;

	public GameObject HintNotification;

	public GameObject HintMessages;

	public GameObject HintTipsPanel;

	public GameObject HintTipPrefab;

	private Text HintText;

	private Text ExamineTxt;

	[Header("UI Amounts")]
	public Text HealthText;

	public GameObject AmmoUI;

	public Text BulletsText;

	public Text MagazinesText;

	[Header("Interact UI")]
	public GameObject InteractUI;

	public GameObject InteractInfoUI;

	public GameObject KeyboardButton1;

	public GameObject KeyboardButton2;

	[Header("Down Examine Buttons")]
	public GameObject DownExamineUI;

	public GameObject ExamineButton1;

	public GameObject ExamineButton2;

	public GameObject ExamineButton3;

	public GameObject ExamineButton4;

	[Header("Down Grab Buttons")]
	public GameObject DownGrabUI;

	public GameObject GrabButton1;

	public GameObject GrabButton2;

	public GameObject GrabButton3;

	public Sprite DefaultSprite;

	[Header("UI Texts")]
	public Text ItemInfo;

	public Text Subtitle;

	[HideInInspector]
	public bool isHeld;

	[HideInInspector]
	public bool canGrab;

	[HideInInspector]
	public bool isGrabbed;

	[HideInInspector]
	public bool isExamining;

	[HideInInspector]
	public bool isCamLocked;

	[HideInInspector]
	public bool isReading;

	private KeyCode UseKey;

	private KeyCode GrabKey;

	private KeyCode ThrowKey;

	private KeyCode RotateKey;

	private KeyCode CursorKey;

	private KeyCode InventoryKey;

	private bool playerLocked;

	private int oldBlurLevel;

	private bool uiInteractive = true;

	private bool isPressed;

	private bool antiSpam;

	[HideInInspector]
	public bool ConfigError;

	[Header("Debugs")]
	private bool isOverlapping;

	public bool isPaused;

	public bool inventoryOpen;

	public int playerFloor;

	public bool isPlayerHiding;

	public bool isPlayerHidden;

	public bool isPlayerCaught;

	public bool isPlayerTalking;

	public bool isPlayerInCutscene;

	public bool isPlayerLocked;

	[HideInInspector]
	public HidableObject playerHidingPlace;

	private UICustomOptions uiOptions;

	private void Awake()
	{
		uiOptions = GetComponent<UICustomOptions>();
		healthManager = Camera.main.transform.root.gameObject.GetComponent<HealthManager>();
		scriptManager = Player.transform.GetChild(0).transform.GetChild(0).GetComponent<ScriptManager>();
		lightSlider = LightPercentagle.GetComponentInChildren<Slider>();
		lightBackground = lightSlider.transform.GetChild(0).GetComponent<Image>();
		defaultIcon = LightPercentagle.transform.GetChild(0).GetComponent<Image>().sprite;
		configHandler = GetComponent<ConfigHandler>();
		saveHandler = GetComponent<SaveGameHandler>();
		inputManager = GetComponent<InputController>();
		inventoryScript = GetComponent<Inventory>();
		uiInteractive = true;
	}

	private void Start()
	{
		SetupUI();
		if (scriptManager == null || scriptManager.GetScript<PlayerFunctions>() == null)
		{
			// Main menu: its Player object is inactive, so the player scripts never initialise.
			// The shipped game threw a NullReferenceException here and skipped the rest of Start;
			// stopping here keeps that behaviour (cursor stays free in the menu) without the error.
			return;
		}
		Unpause();
		if (m_ShowCursor)
		{
			Cursor.visible = true;
			Cursor.lockState = CursorLockMode.None;
		}
		else
		{
			Cursor.visible = false;
			Cursor.lockState = CursorLockMode.Locked;
		}
		Player = Singleton<PlayerController>.Instance.gameObject;
		PlayerCamera = MouseLook.Instance.cmra;
	}

	private void SetupUI()
	{
		TabButtonPanel.SetActive(value: false);
		SaveNotification.SetActive(value: false);
		HideSprites(hideType.Interact);
		HideSprites(hideType.Grab);
		HideSprites(hideType.Examine);
		HintNotification.SetActive(value: false);
		ExamineNotification.SetActive(value: false);
		Color color = HintNotification.GetComponent<Image>().color;
		HintNotification.GetComponent<Image>().color = new Color(color.r, color.g, color.b, 0f);
		Color color2 = ExamineNotification.GetComponent<Image>().color;
		ExamineNotification.GetComponent<Image>().color = new Color(color2.r, color2.g, color2.b, 0f);
		HintText = HintNotification.transform.GetChild(0).GetComponent<Text>();
		ExamineTxt = ExamineNotification.transform.GetChild(0).GetComponent<Text>();
	}

	private void Update()
	{
		if (PlayerDeadPanel.activeSelf)
		{
			LockPlayerControls(Controller: false, Interact: false, CursorVisible: true);
		}
		base.transform.SetSiblingIndex(0);
		if (inputManager.HasInputs())
		{
			UseKey = inputManager.GetInput("Use");
			GrabKey = inputManager.GetInput("Pickup");
			ThrowKey = inputManager.GetInput("Throw");
			RotateKey = inputManager.GetInput("Fire");
			CursorKey = inputManager.GetInput("Zoom");
			InventoryKey = inputManager.GetInput("Inventory");
		}
		if (configHandler.ContainsSectionKey("Game", "Volume"))
		{
			AudioListener.volume = float.Parse(configHandler.Deserialize("Game", "Volume"));
		}
		if (uiInteractive)
		{
			PausePanel();
			TabPanel();
			if (Notifications.Count > 3)
			{
				UnityEngine.Object.Destroy(Notifications[0]);
			}
			Notifications.RemoveAll((GameObject GameObject) => GameObject == null);
		}
	}

	private void TabPanel()
	{
		if (!isPlayerLocked || TabButtonPanel.activeSelf)
		{
			if (Input.GetKeyDown(InventoryKey) && !isPressed && !isPaused && !isOverlapping && !isPlayerHiding && !isPlayerCaught && !isReading && !disablePause && !isPlayerTalking)
			{
				isPressed = true;
				TabButtonPanel.SetActive(!TabButtonPanel.activeSelf);
				inventoryOpen = !inventoryOpen;
				LockPlayerControls(!inventoryOpen, !inventoryOpen, CursorVisible: false);
			}
			else if (isPressed)
			{
				isPressed = false;
			}
			NotificationsPanel.SetActive(!TabButtonPanel.activeSelf);
			if (TabButtonPanel.activeSelf && isPressed)
			{
				GetComponent<FloatingIconManager>().SetAllIconsVisible(state: false);
				LockPlayerControls(Controller: true, Interact: true, CursorVisible: false);
				HideSprites(hideType.Interact);
				HideSprites(hideType.Grab);
				HideSprites(hideType.Examine);
			}
			else if (isPressed)
			{
				LockPlayerControls(Controller: false, Interact: false, CursorVisible: false);
				GetComponent<FloatingIconManager>().SetAllIconsVisible(state: true);
			}
		}
	}

	private void PausePanel()
	{
		if (Input.GetKeyDown(ShowPauseMenuKey))
		{
			if (isPressed)
			{
				Debug.Log("1");
			}
			if (antiSpam)
			{
				Debug.Log("1");
			}
			if (inventoryOpen)
			{
				Debug.Log("1");
			}
			if (isPlayerCaught)
			{
				Debug.Log("1");
			}
			if (disablePause)
			{
				Debug.Log("1");
			}
			if (isPlayerLocked)
			{
				Debug.Log("1");
			}
		}
		if (Input.GetKeyDown(ShowPauseMenuKey) && !isPressed && !antiSpam && !inventoryOpen && !isPlayerCaught && !disablePause && !isPlayerLocked)
		{
			isPressed = true;
			PauseGamePanel.SetActive(!PauseGamePanel.activeSelf);
			MainGamePanel.SetActive(!MainGamePanel.activeSelf);
			if (!PauseGamePanel.activeSelf)
			{
				PauseGamePanel.transform.GetChild(0).gameObject.SetActive(value: true);
			}
			OptionsPanel.SetActive(value: false);
			StartCoroutine(AntiPauseSpam());
			isPaused = !isPaused;
		}
		else if (isPressed)
		{
			isPressed = false;
		}
		else if (Input.GetKeyDown(ShowPauseMenuKey) && inventoryOpen && !isPressed && !antiSpam)
		{
			isPressed = true;
			TabButtonPanel.SetActive(value: false);
			inventoryOpen = false;
			LockPlayerControls(Controller: true);
		}
		if (PauseGamePanel.activeSelf && isPaused && isPressed)
		{
			LockPlayerControls(Controller: false, Interact: false, CursorVisible: true, 0, BlurEnable: true);
			scriptManager.GetScript<PlayerFunctions>().enabled = false;
			GetComponent<FloatingIconManager>().SetAllIconsVisible(state: false);
			if (reallyPause)
			{
				Time.timeScale = 0f;
			}
		}
		else if (isPressed)
		{
			LockPlayerControls(Controller: true, Interact: true, CursorVisible: false);
			scriptManager.GetScript<PlayerFunctions>().enabled = true;
			GetComponent<FloatingIconManager>().SetAllIconsVisible(state: true);
			if (TabButtonPanel.activeSelf)
			{
				TabButtonPanel.SetActive(value: false);
			}
			if (reallyPause)
			{
				Time.timeScale = 1f;
			}
		}
	}

	private IEnumerator AntiPauseSpam()
	{
		antiSpam = true;
		yield return new WaitForSecondsRealtime(0.5f);
		antiSpam = false;
	}

	public void IsPlayerHidden(bool hidden, HidableObject hidePlace)
	{
		isPlayerHiding = hidden;
		isPlayerHidden = hidden;
		playerHidingPlace = hidePlace;
	}

	public void ShowInventory()
	{
		TabButtonPanel.SetActive(value: true);
		NotificationsPanel.SetActive(value: false);
		LockPlayerControls(Controller: false, Interact: false, CursorVisible: true, 0, BlurEnable: true);
		HideSprites(hideType.Interact);
		HideSprites(hideType.Grab);
		HideSprites(hideType.Examine);
	}

	public void Unpause()
	{
		GetComponent<FloatingIconManager>().SetAllIconsVisible(state: true);
		if (TabButtonPanel.activeSelf)
		{
			TabButtonPanel.SetActive(value: false);
		}
		LockPlayerControls(Controller: true, Interact: true, CursorVisible: false);
		PauseGamePanel.SetActive(value: false);
		MainGamePanel.SetActive(value: true);
		isPaused = false;
		if (reallyPause)
		{
			Time.timeScale = 1f;
		}
	}

	public void LockPlayerControls(bool Controller, bool Interact, bool CursorVisible, int BlurLevel = 0, bool BlurEnable = false, bool ResetBlur = false, int ForceLockLevel = 0)
	{
		if (!Controller)
		{
			isPlayerLocked = true;
		}
		else
		{
			isPlayerLocked = false;
		}
		if (!Interact)
		{
			isCamLocked = true;
		}
		else
		{
			isCamLocked = false;
		}
		if (ForceLockLevel == 2)
		{
			playerLocked = false;
		}
		if (!playerLocked)
		{
			Player.GetComponent<PlayerController>().controllable = Controller;
			scriptManager.GetScript<PlayerFunctions>().enabled = Controller;
			scriptManager.ScriptGlobalState = Controller;
			LockScript<MouseLook>(Controller);
			isCamLocked = !Controller;
			scriptManager.GetScript<InteractManager>().inUse = !Interact;
		}
		ShowCursor(CursorVisible);
		if (BlurLevel > 0)
		{
			if (BlurEnable)
			{
				SetBlur(Enable: true, BlurLevel, ResetBlur);
			}
			else if (playerLocked)
			{
				SetBlur(Enable: true, oldBlurLevel, Reset: true);
			}
			else
			{
				SetBlur(Enable: false, BlurLevel);
			}
		}
		if (ForceLockLevel == 1)
		{
			playerLocked = true;
			oldBlurLevel = BlurLevel;
		}
	}

	public void LockPlayerMovementOnly()
	{
		Player.GetComponent<PlayerController>().controllable = false;
		scriptManager.GetScript<PlayerFunctions>().enabled = false;
		scriptManager.ScriptGlobalState = false;
		LockScript<MouseLook>(state: true);
		isCamLocked = false;
		isPlayerLocked = true;
		scriptManager.GetScript<InteractManager>().inUse = true;
	}

	public void LockPlayerControls(bool Controller)
	{
		if (!playerLocked)
		{
			Player.GetComponent<PlayerController>().controllable = Controller;
			scriptManager.GetScript<PlayerFunctions>().enabled = Controller;
			scriptManager.ScriptGlobalState = Controller;
			LockScript<MouseLook>(Controller);
			isCamLocked = !Controller;
			isPlayerLocked = !Controller;
			scriptManager.GetScript<InteractManager>().inUse = !Controller;
		}
	}

	private void SetBlur(bool Enable, int BlurLevel, bool Reset = false)
	{
		if (Reset)
		{
			scriptManager.MainCameraBlur.enabled = false;
			scriptManager.ArmsCameraBlur.enabled = false;
		}
		if (BlurLevel == 1)
		{
			scriptManager.MainCameraBlur.enabled = Enable;
		}
		if (BlurLevel == 2)
		{
			scriptManager.ArmsCameraBlur.enabled = Enable;
		}
		if (BlurLevel == 3)
		{
			scriptManager.MainCameraBlur.enabled = Enable;
			scriptManager.ArmsCameraBlur.enabled = Enable;
		}
	}

	public void LockScript<T>(bool state) where T : MonoBehaviour
	{
		if ((bool)scriptManager.GetScript<T>())
		{
			scriptManager.GetScript<T>().enabled = state;
		}
		else if ((bool)scriptManager.gameObject.GetComponent<T>())
		{
			scriptManager.gameObject.GetComponent<T>().enabled = state;
		}
		else
		{
			Debug.LogError("Script " + typeof(T).Name + " cannot be locked");
		}
	}

	public bool IsEnabled<T>() where T : MonoBehaviour
	{
		if ((bool)scriptManager.GetScript<T>())
		{
			return scriptManager.GetScript<T>().enabled;
		}
		if ((bool)scriptManager.gameObject.GetComponent<T>())
		{
			return scriptManager.gameObject.GetComponent<T>().enabled;
		}
		return false;
	}

	public void UIPreventOverlap(bool State)
	{
		isOverlapping = State;
	}

	public void ShowCursor(bool state)
	{
		if (state)
		{
			Cursor.visible = true;
			Cursor.lockState = CursorLockMode.None;
		}
		else
		{
			Cursor.visible = false;
			Cursor.lockState = CursorLockMode.Locked;
		}
	}

	public void AddPickupMessage(string itemName)
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(NotificationPrefab, NotificationPanel.transform);
		Notifications.Add(gameObject);
		gameObject.GetComponent<Notification>().SetMessage($"Picked up {itemName}");
	}

	public void AddMessage(string message)
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(NotificationPrefab.gameObject, NotificationPanel.transform);
		Notifications.Add(gameObject);
		gameObject.GetComponent<Notification>().SetMessage(message);
	}

	public void AddSingleMessage(string message, string id)
	{
		Debug.Log("Single MSG");
		if (Notifications.Count == 0 || Notifications.Count((GameObject x) => x.GetComponent<Notification>().id == id) == 0)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(NotificationPrefab.gameObject, NotificationPanel.transform);
			Notifications.Add(gameObject);
			gameObject.GetComponent<Notification>().id = id;
			gameObject.GetComponent<Notification>().SetMessage(message);
		}
		foreach (GameObject notification in Notifications)
		{
			Debug.Log(notification.GetComponent<Notification>().id);
		}
	}

	public void WarningMessage(string warning)
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(NotificationPrefab, NotificationPanel.transform);
		Notifications.Add(gameObject);
		gameObject.GetComponent<Notification>().SetMessage(warning, 3f, WarningSprite);
	}

	public void ShowExamineText(string text)
	{
		ExamineTxt.text = text;
		ExamineNotification.SetActive(value: true);
		UIFade uIFade = UIFade.CreateInstance(ExamineNotification, "[UIFader] ExamineNotification");
		uIFade.ResetGraphicsColor();
		uIFade.ImageTextAlpha(0.8f);
		uIFade.fadeOut = false;
		uIFade.FadeInOut(1f, 1.2f, 3f);
		isExamining = false;
	}

	public void ShowHint(string hint, float time = 3f, InteractiveItem.MessageTip[] messageTips = null)
	{
		HintText.text = hint;
		if (PickupMessages.Count > 0)
		{
			foreach (GameObject pickupMessage in PickupMessages)
			{
				UnityEngine.Object.Destroy(pickupMessage);
			}
		}
		if (messageTips != null && messageTips.Length != 0)
		{
			foreach (InteractiveItem.MessageTip messageTip in messageTips)
			{
				GameObject gameObject = UnityEngine.Object.Instantiate(HintTipPrefab, HintTipsPanel.transform);
				PickupMessages.Add(gameObject);
				HintMessageKey component = gameObject.GetComponent<HintMessageKey>();
				component.MessageText.text = messageTip.KeyMessage;
				string text = inputManager.GetInput(messageTip.InputString).ToString();
				if (IsMouseKey(text))
				{
					component.MouseKey.GetComponent<Image>().sprite = GetKeySprite(text);
					component.NormalKey.SetActive(value: false);
					component.MouseKey.SetActive(value: true);
				}
				else
				{
					component.NormalKey.transform.GetChild(0).GetComponent<Text>().text = text;
					component.NormalKey.SetActive(value: true);
					component.MouseKey.SetActive(value: false);
				}
			}
			HintMessages.SetActive(value: true);
		}
		else
		{
			HintMessages.SetActive(value: false);
		}
		UIFade uIFade = UIFade.CreateInstance(HintNotification, "[UIFader] HintNotification");
		uIFade.ResetGraphicsColor();
		uIFade.ImageTextAlpha(0.8f);
		uIFade.FadeInOut(1f, 1.2f, 2.5f, time, SingleFade: false, UIFade.DisableTypeAfter.Disable, UIFade.FadeOutAfter.Time);
		uIFade.onFadeOutEvent += delegate
		{
			foreach (GameObject pickupMessage2 in PickupMessages)
			{
				UnityEngine.Object.Destroy(pickupMessage2);
			}
		};
		isExamining = false;
	}

	public void HideExamine()
	{
		UIFade uIFade = UIFade.FindUIFader(ExamineNotification);
		if (uIFade != null)
		{
			uIFade.fadeOut = true;
		}
	}

	public void NewValveSlider(float start, float time)
	{
		ValveSlider.gameObject.SetActive(value: true);
		StartCoroutine(MoveValveSlide(start, 10f, time));
	}

	public void DisableValveSlider()
	{
		ValveSlider.gameObject.SetActive(value: false);
		StopCoroutine(MoveValveSlide(0f, 0f, 0f));
	}

	public IEnumerator MoveValveSlide(float start, float end, float time)
	{
		float t = 0f;
		while (t < 1f)
		{
			t += Time.deltaTime / (time * 10f);
			ValveSlider.value = Mathf.Lerp(start, end, t);
			yield return null;
		}
	}

	public void ShowLightPercentagle(float start = 0f, bool fadeIn = true, Sprite icon = null)
	{
		UIFade uIFade = UIFade.CreateInstance(LightPercentagle, "[UIFader] LightPercentagle");
		lightSlider.value = PercentToValue(start);
		if (icon != null)
		{
			LightPercentagle.transform.GetChild(0).GetComponent<Image>().sprite = icon;
		}
		else
		{
			LightPercentagle.transform.GetChild(0).GetComponent<Image>().sprite = defaultIcon;
		}
		if (fadeIn)
		{
			uIFade.ResetGraphicsColor();
			uIFade.SetFadeValues(new UIFade.FadeValue[1]
			{
				new UIFade.FadeValue(lightBackground.gameObject, 0.7f)
			});
			uIFade.FadeInOut(1f, 1.5f, 3f);
		}
		else
		{
			uIFade.fadeOut = true;
		}
	}

	public void UpdateLightPercent(float value)
	{
		float currentVelocity = 0f;
		lightSlider.value = Mathf.SmoothDamp(lightSlider.value, PercentToValue(value), ref currentVelocity, Time.deltaTime * 5f);
	}

	private float PercentToValue(float value)
	{
		if (value > 1f)
		{
			return value / 100f;
		}
		return value;
	}

	public void ShowSaveNotification(float time)
	{
		StartCoroutine(FadeInSave(time));
	}

	private IEnumerator FadeInSave(float t)
	{
		SaveNotification.SetActive(value: true);
		Color color = SaveNotification.GetComponent<Image>().color;
		color.a = 0f;
		SaveNotification.GetComponent<Image>().color = color;
		while (SaveNotification.GetComponent<Image>().color.a <= 0.95f)
		{
			color.a += Time.fixedDeltaTime * saveFadeSpeed;
			SaveNotification.GetComponent<Image>().color = color;
			yield return null;
		}
		color.a = 1f;
		SaveNotification.GetComponent<Image>().color = color;
		yield return new WaitForSecondsRealtime(t);
		StartCoroutine(FadeOutSave());
	}

	private IEnumerator FadeOutSave()
	{
		Color color = SaveNotification.GetComponent<Image>().color;
		while ((double)SaveNotification.GetComponent<Image>().color.a >= 0.1)
		{
			color.a -= Time.fixedDeltaTime * saveFadeSpeed;
			SaveNotification.GetComponent<Image>().color = color;
			yield return null;
		}
		color.a = 0f;
		SaveNotification.GetComponent<Image>().color = color;
		SaveNotification.SetActive(value: false);
	}

	public bool CheckController()
	{
		return Player.GetComponent<PlayerController>().controllable;
	}

	private void SetKey(Transform KeyObject, KeyCode Key, string customName = "")
	{
		string text = Key.ToString();
		KeyObject.gameObject.SetActive(value: true);
		if (!string.IsNullOrEmpty(customName))
		{
			KeyObject.GetChild(2).GetComponent<Text>().text = customName;
		}
		if (IsMouseKey(text))
		{
			KeyObject.GetChild(0).GetComponent<Image>().sprite = GetKeySprite(text);
			KeyObject.GetChild(0).gameObject.SetActive(value: true);
			KeyObject.GetChild(1).gameObject.SetActive(value: false);
		}
		else
		{
			KeyObject.GetChild(1).GetChild(0).GetComponent<Text>()
				.text = text;
			KeyObject.GetChild(0).gameObject.SetActive(value: false);
			KeyObject.GetChild(1).gameObject.SetActive(value: true);
		}
	}

	private bool IsMouseKey(string keyString)
	{
		switch (keyString)
		{
		case "Mouse0":
		case "Mouse1":
		case "Mouse2":
			return true;
		default:
			return false;
		}
	}

	public void ShowInteractSprite(int Row, string KeyName, KeyCode Key)
	{
		if (!isHeld)
		{
			InteractUI.SetActive(value: true);
			switch (Row)
			{
			case 1:
				SetKey(KeyboardButton1.transform, Key, KeyName);
				break;
			case 2:
				SetKey(KeyboardButton2.transform, Key, KeyName);
				break;
			}
		}
	}

	public void ShowInteractInfo(string info)
	{
		InteractInfoUI.SetActive(value: true);
		InteractInfoUI.GetComponent<Text>().text = info;
	}

	public void ShowExamineSprites(bool btn1 = true, bool btn2 = true, bool btn3 = true, bool btn4 = true, string PutDownText = "", string UseText = "Take")
	{
		if (btn1)
		{
			SetKey(ExamineButton1.transform, GrabKey, PutDownText);
		}
		else
		{
			ExamineButton1.gameObject.SetActive(value: false);
		}
		if (btn2)
		{
			SetKey(ExamineButton2.transform, UseKey, UseText);
		}
		else
		{
			ExamineButton2.gameObject.SetActive(value: false);
		}
		if (btn3)
		{
			SetKey(ExamineButton3.transform, RotateKey);
		}
		else
		{
			ExamineButton3.gameObject.SetActive(value: false);
		}
		if (btn4)
		{
			SetKey(ExamineButton4.transform, CursorKey);
		}
		else
		{
			ExamineButton4.gameObject.SetActive(value: false);
		}
		DownExamineUI.SetActive(value: true);
	}

	public void ShowExamineSprites(KeyCode ExamineKey, string ExamineText = "")
	{
		SetKey(ExamineButton1.transform, GrabKey);
		SetKey(ExamineButton2.transform, ExamineKey, ExamineText);
		SetKey(ExamineButton3.transform, RotateKey);
		SetKey(ExamineButton4.transform, CursorKey);
		DownExamineUI.SetActive(value: true);
	}

	public void ShowGrabSprites()
	{
		SetKey(GrabButton1.transform, GrabKey);
		SetKey(GrabButton2.transform, RotateKey);
		SetKey(GrabButton3.transform, ThrowKey);
		DownGrabUI.SetActive(value: true);
	}

	public Sprite GetKeySprite(string Key)
	{
		return Resources.Load<Sprite>(Key);
	}

	public void HideSprites(hideType type)
	{
		switch (type)
		{
		case hideType.Interact:
			KeyboardButton1.SetActive(value: false);
			KeyboardButton2.SetActive(value: false);
			InteractInfoUI.SetActive(value: false);
			InteractUI.SetActive(value: false);
			break;
		case hideType.Grab:
			DownGrabUI.SetActive(value: false);
			break;
		case hideType.Examine:
			DownExamineUI.SetActive(value: false);
			break;
		}
	}

	public void ShowDeadPanel()
	{
		LockPlayerControls(Controller: false, Interact: false, CursorVisible: true);
		scriptManager.GetScript<ItemSwitcher>().DisableItems();
		TabButtonPanel.SetActive(value: false);
		inventoryOpen = false;
		PauseGamePanel.SetActive(value: false);
		MainGamePanel.SetActive(value: false);
		PlayerDeadPanel.SetActive(value: true);
		uiInteractive = false;
	}

	public void ChangeScene(string SceneName)
	{
		SceneManager.LoadScene(SceneName);
	}

	public void LoadNextScene(string scene)
	{
		if ((bool)saveHandler && saveHandler.dataBetweenScenes)
		{
			saveHandler.SaveNextSceneData();
			if (!isPaused)
			{
				LockPlayerControls(Controller: false, Interact: false, CursorVisible: false);
			}
			if ((bool)saveHandler.fadeControl)
			{
				saveHandler.fadeControl.FadeIn();
			}
			StartCoroutine(LoadScene(scene, LoadSceneData: false));
		}
	}

	public void QuitApplication()
	{
		Application.Quit();
	}

	public void Retry()
	{
		if ((bool)saveHandler.fadeControl)
		{
			saveHandler.fadeControl.FadeIn();
		}
		StartCoroutine(LoadScene(SceneManager.GetActiveScene().name, LoadSceneData: true));
	}

	private IEnumerator LoadScene(string scene, bool LoadSceneData)
	{
		yield return new WaitUntil(() => !saveHandler.fadeControl.isFading);
		PlayerPrefs.SetString("LoadSaveName", GetComponent<SaveGameHandler>().lastSave);
		PlayerPrefs.SetInt("LoadGame", Convert.ToInt32(LoadSceneData));
		PlayerPrefs.SetString("LevelToLoad", scene);
		SceneManager.LoadScene(m_sceneLoader);
	}
}
