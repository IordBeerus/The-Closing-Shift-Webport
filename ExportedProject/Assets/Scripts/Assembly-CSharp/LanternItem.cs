using System;
using System.Collections;
using System.Collections.Generic;
using Newtonsoft.Json.Linq;
using UnityEngine;

public class LanternItem : MonoBehaviour, ISwitcher, ISaveableArmsItem
{
	private HFPS_GameManager gameManager;

	private ScriptManager scriptManager;

	private InputController inputControl;

	private ItemSwitcher switcher;

	private Inventory Inventory;

	private Animation anim;

	private AudioSource audioS;

	[Header("Main")]
	public Light LanternLight;

	[Space(7f)]
	public float oilLifeInSec = 300f;

	public float oilPercentage = 100f;

	public float lightReductionRate = 5f;

	public float canReloadPercent;

	public float hideIntensitySpeed;

	public float oilReloadSpeed;

	public float timeWaitToReload;

	[Header("Inventory")]
	public int lanternInventoryID;

	private int switcherID;

	[Header("Animation")]
	public GameObject LanternGO;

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

	[Header("Sounds")]
	public AudioClip ShowSound;

	[Range(0f, 1f)]
	public float ShowVolume;

	public AudioClip HideSound;

	[Range(0f, 1f)]
	public float HideVolume;

	public AudioClip ReloadOilSound;

	[Range(0f, 1f)]
	public float ReloadVolume;

	private KeyCode UseItemKey;

	private bool isSelected;

	private bool isSelecting;

	private bool isReloading;

	private bool isPressed;

	public float reductionFactor;

	public float reduceIntensity;

	public float oldIntensity;

	private float fullIntnesity;

	private float defaultOilPercentagle;

	private string currentSprite;

	private Color FlameTint;

	[HideInInspector]
	public bool CanReload;

	private void Awake()
	{
		anim = LanternGO.GetComponent<Animation>();
		scriptManager = base.transform.root.GetComponentInChildren<ScriptManager>();
		switcher = base.transform.root.GetComponentInChildren<ItemSwitcher>();
		gameManager = Singleton<HFPS_GameManager>.Instance;
		if ((bool)LanternGO.GetComponent<AudioSource>())
		{
			audioS = LanternGO.GetComponent<AudioSource>();
		}
		defaultOilPercentagle = oilPercentage;
		fullIntnesity = LanternLight.intensity;
		oldIntensity = LanternLight.intensity;
		reduceIntensity = LanternLight.intensity;
		FlameTint = LanternLight.transform.GetChild(0).GetComponent<MeshRenderer>().material.GetColor("_TintColor");
		FlameTint.a = 0f;
		LanternLight.intensity = 0f;
		reductionFactor = oilPercentage - lightReductionRate;
	}

	private void Start()
	{
		inputControl = scriptManager.GetScript<InputController>();
		Inventory = scriptManager.GetScript<Inventory>();
		switcherID = switcher.GetIDByObject(base.gameObject);
		anim[DrawAnim].speed = DrawSpeed;
		anim[HideAnim].speed = HideSpeed;
		anim[ReloadAnim].speed = ReloadSpeed;
	}

	public void Reload()
	{
		if (LanternGO.activeSelf && oilPercentage < canReloadPercent && !isReloading)
		{
			StartCoroutine(ReloadCorountine());
			isReloading = true;
		}
	}

	private IEnumerator ReloadCorountine()
	{
		anim.Play(ReloadAnim);
		yield return new WaitForSeconds(timeWaitToReload);
		if ((bool)audioS && (bool)ReloadOilSound)
		{
			audioS.clip = ReloadOilSound;
			audioS.volume = ReloadVolume;
			audioS.Play();
		}
		while (LanternLight.intensity <= fullIntnesity)
		{
			LanternLight.intensity += Time.deltaTime * oilReloadSpeed;
			yield return null;
		}
		oilPercentage = defaultOilPercentagle;
		reductionFactor = oilPercentage - lightReductionRate;
		LanternLight.intensity = fullIntnesity;
		reduceIntensity = fullIntnesity;
		FlameTint.a = fullIntnesity;
		isReloading = false;
	}

	public void Select()
	{
		isSelecting = true;
		LanternGO.SetActive(value: true);
		LanternLight.gameObject.SetActive(value: true);
		anim.Play(DrawAnim);
		if ((bool)audioS && (bool)ShowSound)
		{
			audioS.clip = ShowSound;
			audioS.volume = ShowVolume;
			audioS.Play();
		}
		gameManager.ShowLightPercentagle(oilPercentage);
		StartCoroutine(SelectCoroutine());
	}

	private IEnumerator SelectCoroutine()
	{
		while (LanternLight.intensity <= oldIntensity)
		{
			LanternLight.intensity += Time.deltaTime * hideIntensitySpeed;
			FlameTint.a += Time.deltaTime * hideIntensitySpeed;
			yield return null;
		}
		FlameTint.a = oldIntensity;
		LanternLight.intensity = oldIntensity;
		isSelected = true;
	}

	public void Deselect()
	{
		isSelecting = false;
		oldIntensity = LanternLight.intensity;
		if ((bool)audioS && (bool)HideSound)
		{
			audioS.clip = HideSound;
			audioS.volume = HideVolume;
			audioS.Play();
		}
		if (LanternGO.activeSelf)
		{
			gameManager.ShowLightPercentagle(oilPercentage, fadeIn: false);
			StartCoroutine(DeselectCoroutine());
		}
	}

	private IEnumerator DeselectCoroutine()
	{
		anim.Play(HideAnim);
		while (LanternLight.intensity >= 0.01f)
		{
			LanternLight.intensity -= Time.deltaTime * hideIntensitySpeed;
			FlameTint.a -= Time.deltaTime * hideIntensitySpeed;
			yield return null;
		}
		LanternLight.intensity = 0f;
		yield return new WaitUntil(() => !anim.isPlaying);
		isSelected = false;
	}

	public void Disable()
	{
		LanternLight.intensity = 0f;
		gameManager.ShowLightPercentagle(oilPercentage, fadeIn: false);
		isSelecting = false;
		isSelected = false;
	}

	public void EnableItem()
	{
		Debug.Log("Emable");
		isSelected = true;
		LanternGO.SetActive(value: true);
		gameManager.ShowLightPercentagle(oilPercentage);
		anim.Play(IdleAnim);
	}

	private void Update()
	{
		if (inputControl.HasInputs())
		{
			UseItemKey = inputControl.GetInput("Flashlight");
		}
		CanReload = oilPercentage < canReloadPercent;
		if (Inventory.CheckItemInventory(lanternInventoryID) && switcher.currentLightObject == switcherID)
		{
			if (Input.GetKeyDown(UseItemKey) && !anim.isPlaying && !isPressed)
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
		if (isSelected)
		{
			if (oilPercentage > 0f)
			{
				oilPercentage -= Time.deltaTime * (100f / oilLifeInSec);
				if (oilPercentage <= reductionFactor)
				{
					reduceIntensity -= lightReductionRate / 100f;
					reductionFactor -= lightReductionRate;
					StartCoroutine(Reduce());
				}
			}
			gameManager.UpdateLightPercent(oilPercentage);
		}
		else if (!isSelecting)
		{
			LanternLight.gameObject.SetActive(value: false);
			LanternGO.SetActive(value: false);
		}
		oilPercentage = Mathf.Clamp(oilPercentage, 0f, 100f);
		reductionFactor = Mathf.Clamp(reductionFactor, 0f, 100f);
		LanternLight.transform.GetChild(0).GetComponent<MeshRenderer>().material.SetColor("_TintColor", FlameTint);
	}

	private IEnumerator Reduce()
	{
		while (LanternLight.intensity >= reduceIntensity)
		{
			LanternLight.intensity -= Time.deltaTime * 0.15f;
			FlameTint.a -= Time.deltaTime * 0.15f;
			yield return null;
		}
		LanternLight.intensity = (float)Math.Round(reduceIntensity, 2);
	}

	public Dictionary<string, object> OnSave()
	{
		return new Dictionary<string, object>
		{
			{ "lightPercentage", oilPercentage },
			{ "lightIntensity", LanternLight.intensity },
			{ "flameAlpha", FlameTint.a }
		};
	}

	public void OnLoad(JToken token)
	{
		float num = (float)token["lightPercentage"];
		float num2 = (float)token["lightIntensity"];
		float a = (float)token["flameAlpha"];
		oilPercentage = num;
		oldIntensity = num2;
		FlameTint.a = a;
		LanternLight.intensity = oldIntensity;
		reduceIntensity = oldIntensity;
		reductionFactor = oilPercentage - lightReductionRate;
	}
}
