using System.Collections;
using System.Collections.Generic;
using Newtonsoft.Json.Linq;
using UnityEngine;

public class FlashlightScript : MonoBehaviour, ISwitcher, ISaveableArmsItem
{
	private ScriptManager scriptManager;

	private InputController inputManager;

	private ItemSwitcher switcher;

	private HFPS_GameManager gameManager;

	private Inventory inventory;

	private Animation AnimationComp;

	[Header("Setup")]
	public int FlashlightInventoryID;

	public Light LightObject;

	public AudioSource audioSource;

	[Header("Flashlight Settings")]
	public AudioClip ClickSound;

	public float batteryLifeInSec = 300f;

	public float batteryPercentage = 100f;

	public float canReloadPercent;

	[Header("Animation")]
	public GameObject FlashlightGO;

	public string DrawAnim;

	[Range(0f, 5f)]
	public float DrawSpeed = 1f;

	public string HideAnim;

	[Range(0f, 5f)]
	public float HideSpeed = 1f;

	public string ReloadAnim;

	[Range(0f, 5f)]
	public float ReloadSpeed = 1f;

	public string IdleAnim;

	[Header("Extra Animations")]
	public string ScareAnim;

	[Range(0f, 5f)]
	public float ScareAnimSpeed = 1f;

	public string NoPowerAnim;

	[Range(0f, 5f)]
	public float NoPowerAnimSpeed = 1f;

	private KeyCode UseItemKey;

	[HideInInspector]
	public bool CanReload;

	private bool isOn;

	private bool isSelected;

	private bool isReloading;

	private bool isPressed;

	private bool noPower;

	private bool scare;

	private float defaultLightPercentagle;

	private int switcherID;

	private void Awake()
	{
		AnimationComp = FlashlightGO.GetComponent<Animation>();
		scriptManager = base.transform.root.GetComponentInChildren<ScriptManager>();
		switcher = base.transform.root.GetComponentInChildren<ItemSwitcher>();
		FlashlightGO.SetActive(value: false);
	}

	private void Start()
	{
		inputManager = scriptManager.GetScript<InputController>();
		gameManager = scriptManager.GetScript<HFPS_GameManager>();
		inventory = scriptManager.GetScript<Inventory>();
		switcherID = switcher.GetIDByObject(base.gameObject);
		AnimationComp[DrawAnim].speed = DrawSpeed;
		AnimationComp[HideAnim].speed = HideSpeed;
		AnimationComp[ReloadAnim].speed = ReloadSpeed;
		AnimationComp[ScareAnim].speed = ScareAnimSpeed;
		AnimationComp[NoPowerAnim].speed = NoPowerAnimSpeed;
		defaultLightPercentagle = batteryPercentage;
	}

	public void Reload()
	{
		if (FlashlightGO.activeSelf && batteryPercentage < canReloadPercent)
		{
			StartCoroutine(ReloadCorountine());
			isReloading = true;
		}
	}

	private IEnumerator ReloadCorountine()
	{
		AnimationComp.Play(ReloadAnim);
		isOn = false;
		if ((bool)ClickSound)
		{
			audioSource.clip = ClickSound;
			audioSource.Play();
		}
		yield return new WaitUntil(() => !AnimationComp.isPlaying);
		batteryPercentage = defaultLightPercentagle;
		noPower = false;
		isReloading = false;
	}

	public void Select()
	{
		gameManager.ShowLightPercentagle(batteryPercentage);
		FlashlightGO.SetActive(value: true);
		AnimationComp.Play(DrawAnim);
		isSelected = true;
	}

	public void Deselect()
	{
		if (FlashlightGO.activeSelf && !isReloading)
		{
			gameManager.ShowLightPercentagle(batteryPercentage, fadeIn: false);
			StartCoroutine(DeselectCorountine());
		}
	}

	public void Disable()
	{
		isOn = false;
		isSelected = false;
		gameManager.ShowLightPercentagle(batteryPercentage, fadeIn: false);
		FlashlightGO.SetActive(value: false);
	}

	private IEnumerator DeselectCorountine()
	{
		AnimationComp.Play(HideAnim);
		isOn = false;
		if ((bool)ClickSound)
		{
			audioSource.clip = ClickSound;
			audioSource.Play();
		}
		yield return new WaitUntil(() => !AnimationComp.isPlaying);
		FlashlightGO.SetActive(value: false);
		isSelected = false;
	}

	public void Event_FlashlightOn()
	{
		isOn = !isOn;
		if ((bool)ClickSound)
		{
			audioSource.clip = ClickSound;
			audioSource.Play();
		}
	}

	public void Event_Scare()
	{
		AnimationComp.Play(ScareAnim);
		scare = true;
	}

	public void EnableItem()
	{
		FlashlightGO.SetActive(value: true);
		AnimationComp.Play(IdleAnim);
		isSelected = true;
		isOn = true;
	}

	private void Update()
	{
		if (inputManager.HasInputs())
		{
			UseItemKey = inputManager.GetInput("Flashlight");
		}
		CanReload = batteryPercentage < canReloadPercent;
		if (inventory.CheckItemInventory(FlashlightInventoryID) && !isReloading && switcher.currentLightObject == switcherID)
		{
			if (Input.GetKeyDown(UseItemKey) && !AnimationComp.isPlaying && !isPressed)
			{
				if (!isSelected && switcher.currentItem != switcherID)
				{
					switcher.SelectItem(switcherID);
				}
				else
				{
					Deselect();
				}
				isPressed = true;
			}
			else if (isPressed)
			{
				isPressed = false;
			}
		}
		if (scare && !AnimationComp.isPlaying)
		{
			scare = false;
		}
		if (isSelected && !noPower && !scare)
		{
			gameManager.UpdateLightPercent(batteryPercentage);
		}
		if (isOn)
		{
			LightObject.enabled = true;
			batteryPercentage -= Time.deltaTime * (100f / batteryLifeInSec);
		}
		else
		{
			LightObject.enabled = false;
		}
		batteryPercentage = Mathf.Clamp(batteryPercentage, 0f, 100f);
		if (batteryPercentage > 95f)
		{
			LightObject.intensity = Mathf.Lerp(LightObject.intensity, 1f, Time.deltaTime);
		}
		else if (batteryPercentage <= 95f && batteryPercentage > 90f)
		{
			LightObject.intensity = Mathf.Lerp(LightObject.intensity, 0.95f, Time.deltaTime);
		}
		else if (batteryPercentage <= 90f && batteryPercentage > 85f)
		{
			LightObject.intensity = Mathf.Lerp(LightObject.intensity, 0.9f, Time.deltaTime);
		}
		else if (batteryPercentage <= 85f && batteryPercentage > 80f)
		{
			LightObject.intensity = Mathf.Lerp(LightObject.intensity, 0.85f, Time.deltaTime);
		}
		else if (batteryPercentage <= 80f && batteryPercentage > 75f)
		{
			LightObject.intensity = Mathf.Lerp(LightObject.intensity, 0.8f, Time.deltaTime);
		}
		else if (batteryPercentage <= 75f && batteryPercentage > 70f)
		{
			LightObject.intensity = Mathf.Lerp(LightObject.intensity, 0.75f, Time.deltaTime);
		}
		else if (batteryPercentage <= 70f && batteryPercentage > 65f)
		{
			LightObject.intensity = Mathf.Lerp(LightObject.intensity, 0.7f, Time.deltaTime);
		}
		else if (batteryPercentage <= 65f && batteryPercentage > 60f)
		{
			LightObject.intensity = Mathf.Lerp(LightObject.intensity, 0.65f, Time.deltaTime);
		}
		else if (batteryPercentage <= 60f && batteryPercentage > 55f)
		{
			LightObject.intensity = Mathf.Lerp(LightObject.intensity, 0.6f, Time.deltaTime);
		}
		else if (batteryPercentage <= 55f && batteryPercentage > 50f)
		{
			LightObject.intensity = Mathf.Lerp(LightObject.intensity, 0.55f, Time.deltaTime);
		}
		else if (batteryPercentage <= 50f && batteryPercentage > 45f)
		{
			LightObject.intensity = Mathf.Lerp(LightObject.intensity, 0.5f, Time.deltaTime);
		}
		else if (batteryPercentage <= 45f && batteryPercentage > 40f)
		{
			LightObject.intensity = Mathf.Lerp(LightObject.intensity, 0.45f, Time.deltaTime);
		}
		else if (batteryPercentage <= 40f && batteryPercentage > 35f)
		{
			LightObject.intensity = Mathf.Lerp(LightObject.intensity, 0.4f, Time.deltaTime);
		}
		else if (batteryPercentage <= 35f && batteryPercentage > 30f)
		{
			LightObject.intensity = Mathf.Lerp(LightObject.intensity, 0.35f, Time.deltaTime);
		}
		else if (batteryPercentage <= 30f && batteryPercentage > 25f)
		{
			LightObject.intensity = Mathf.Lerp(LightObject.intensity, 0.3f, Time.deltaTime);
		}
		else if (batteryPercentage <= 25f && batteryPercentage > 20f)
		{
			LightObject.intensity = Mathf.Lerp(LightObject.intensity, 0.25f, Time.deltaTime);
		}
		else if (batteryPercentage <= 20f && batteryPercentage > 15f)
		{
			LightObject.intensity = Mathf.Lerp(LightObject.intensity, 0.2f, Time.deltaTime);
		}
		else if (batteryPercentage <= 15f && batteryPercentage > 10f)
		{
			LightObject.intensity = Mathf.Lerp(LightObject.intensity, 0.15f, Time.deltaTime);
		}
		else if (batteryPercentage <= 10f && batteryPercentage > 5f)
		{
			LightObject.intensity = Mathf.Lerp(LightObject.intensity, 0.1f, Time.deltaTime);
		}
		else if (batteryPercentage <= 5f && batteryPercentage > 1f)
		{
			LightObject.intensity = Mathf.Lerp(LightObject.intensity, 0.05f, Time.deltaTime);
		}
		else if (batteryPercentage <= 1f && !AnimationComp.isPlaying && !noPower)
		{
			LightObject.intensity = 0f;
			AnimationComp.Play(NoPowerAnim);
			noPower = true;
		}
	}

	public Dictionary<string, object> OnSave()
	{
		return new Dictionary<string, object> { { "batteryPercentage", batteryPercentage } };
	}

	public void OnLoad(JToken token)
	{
		batteryPercentage = (float)token["batteryPercentage"];
	}
}
