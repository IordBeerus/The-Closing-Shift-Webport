using System.Collections;
using System.Collections.Generic;
using Newtonsoft.Json.Linq;
using UnityEngine;

public class CandleItem : MonoBehaviour, ISwitcher, ISaveableArmsItem
{
	[Header("Setup")]
	public ScriptManager scriptManager;

	private InputController inputManager;

	private Inventory inventory;

	private ItemSwitcher switcher;

	[Header("Candle Others")]
	public int InventoyID;

	public AudioClip BlowOut;

	public GameObject Candle;

	public GameObject CandleFlame;

	public GameObject CandleLight;

	public Transform FlamePosition;

	[Header("Candle Inventory")]
	public int InventoryID;

	public bool blowOutKeepCandle;

	public float scaleKeepCandle;

	[Header("Candle Animations")]
	public GameObject CandleGO;

	public string DrawAnimation;

	public string HideAnimation;

	public string BlowOutAnimation;

	public string IdleAnimation;

	public float DrawSpeed = 1f;

	public float HideSpeed = 1f;

	[Header("Candle Settings")]
	public bool candleReduction;

	public float reductionRate;

	public float minScale;

	private KeyCode BlowOutKey;

	private bool isSelected;

	private bool IsPressed;

	private void Start()
	{
		inputManager = scriptManager.GetScript<InputController>();
		inventory = scriptManager.GetScript<Inventory>();
		switcher = base.transform.parent.parent.GetComponent<ItemSwitcher>();
		if (isSelected)
		{
			Select();
		}
	}

	public void Select()
	{
		isSelected = true;
		CandleGO.SetActive(value: true);
		CandleGO.GetComponent<Animation>().Play(DrawAnimation);
		CandleFlame.SetActive(value: true);
		CandleLight.SetActive(value: true);
		if ((bool)switcher)
		{
			switcher.currentLightObject = switcher.ItemList.IndexOf(base.gameObject);
		}
		if (candleReduction)
		{
			StartCoroutine(Scale());
		}
	}

	public void Deselect()
	{
		if (CandleGO.activeSelf)
		{
			if ((bool)switcher)
			{
				switcher.currentLightObject = -1;
			}
			StopAllCoroutines();
			StartCoroutine(BlowOutHide());
			IsPressed = true;
		}
	}

	public void DeselectHide()
	{
		if (CandleGO.activeSelf)
		{
			if ((bool)switcher)
			{
				switcher.currentLightObject = -1;
			}
			StopAllCoroutines();
			CandleGO.GetComponent<Animation>().Play(HideAnimation);
			IsPressed = true;
		}
	}

	private IEnumerator BlowOutHide()
	{
		CandleGO.GetComponent<Animation>().Play(BlowOutAnimation);
		yield return new WaitUntil(() => !CandleGO.GetComponent<Animation>().isPlaying);
		IsPressed = true;
	}

	public void Disable()
	{
		StopAllCoroutines();
		isSelected = false;
		CandleFlame.SetActive(value: false);
		CandleLight.SetActive(value: false);
		CandleGO.SetActive(value: false);
	}

	public void EnableItem()
	{
		isSelected = true;
		CandleGO.SetActive(value: true);
		CandleGO.GetComponent<Animation>().Play(IdleAnimation);
		CandleFlame.SetActive(value: true);
		CandleLight.SetActive(value: true);
		if (candleReduction)
		{
			StartCoroutine(Scale());
		}
	}

	public void BlowOut_Event()
	{
		AudioSource.PlayClipAtPoint(BlowOut, Camera.main.transform.position, 0.35f);
		CandleFlame.SetActive(value: false);
		CandleLight.SetActive(value: false);
		if (blowOutKeepCandle && Candle.transform.localScale.y > scaleKeepCandle && inventory.CheckInventorySpace())
		{
			inventory.AddItem(InventoryID, 1);
		}
	}

	private void Update()
	{
		if (inputManager.HasInputs())
		{
			BlowOutKey = inputManager.GetInput("Flashlight");
		}
		CandleFlame.transform.position = FlamePosition.position;
		if (Input.GetKeyDown(BlowOutKey) && !IsPressed && isSelected && !CandleGO.GetComponent<Animation>().isPlaying)
		{
			CandleGO.GetComponent<Animation>().Play(BlowOutAnimation);
			StopAllCoroutines();
			IsPressed = true;
		}
		if (IsPressed && !CandleGO.GetComponent<Animation>().isPlaying)
		{
			CandleGO.SetActive(value: false);
			IsPressed = false;
		}
	}

	private IEnumerator Scale()
	{
		while (minScale <= Candle.transform.localScale.y)
		{
			Vector3 localScale = Candle.transform.localScale;
			localScale.y -= localScale.y * Time.deltaTime * reductionRate;
			Candle.transform.localScale = localScale;
			yield return null;
		}
		FlameBurnOut();
		yield return new WaitForSeconds(1f);
		CandleGO.GetComponent<Animation>().Play(HideAnimation);
		yield return new WaitUntil(() => !CandleGO.GetComponent<Animation>().isPlaying);
		IsPressed = true;
	}

	private void FlameBurnOut()
	{
		CandleFlame.SetActive(value: false);
		CandleLight.SetActive(value: false);
	}

	public Dictionary<string, object> OnSave()
	{
		return new Dictionary<string, object> { 
		{
			"candleScale",
			Candle.transform.localScale.y
		} };
	}

	public void OnLoad(JToken token)
	{
		Vector3 localScale = Candle.transform.localScale;
		localScale.y = (float)token["candleScale"];
		Candle.transform.localScale = localScale;
	}
}
