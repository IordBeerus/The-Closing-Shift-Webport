using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BatteryBar : MonoBehaviour
{
	public static BatteryBar Instance;

	public Image bar;

	public bool activateOnLoad = true;

	public List<Image> batteryIcons;

	[Header("Debug")]
	public int batteryNum;

	public bool fullyCharged;

	private AM_Inventory inventory;

	private bool deplete;

	private float depleteSpd = 1f;

	private void Load()
	{
		if (ES3.KeyExists(base.transform.name + "BatteryAmount", SaveSystemManager.Instance.TempFile))
		{
			LoadData(SaveSystemManager.Instance.TempFile);
		}
	}

	private void LoadData(string filePath)
	{
		bar.fillAmount = ES3.Load(base.transform.name + "BatteryAmount", filePath, 1f);
		batteryNum = ES3.Load(base.transform.name + "BatteryNumber", filePath, 0);
		for (int i = 0; i < batteryNum; i++)
		{
			batteryIcons[i].gameObject.SetActive(value: true);
		}
	}

	private void Save()
	{
		ES3.Save(base.transform.name + "BatteryAmount", bar.fillAmount, SaveSystemManager.Instance.TempFile);
		ES3.Save(base.transform.name + "BatteryNumber", batteryNum, SaveSystemManager.Instance.TempFile);
	}

	private void Awake()
	{
		Instance = this;
	}

	private void Start()
	{
		inventory = AM_Inventory.Instance;
		Load();
	}

	private void Update()
	{
		if (deplete)
		{
			fullyCharged = false;
			bar.fillAmount -= Time.deltaTime * depleteSpd;
		}
		UseBattery();
	}

	public void SuckBattery(float amount)
	{
		bar.fillAmount -= amount;
	}

	public void Deplete(float spd)
	{
		deplete = true;
		depleteSpd = spd;
	}

	public void StopDeplete()
	{
		deplete = false;
		depleteSpd = 1f;
	}

	public void GetBattery()
	{
		if (batteryNum != batteryIcons.Count)
		{
			batteryIcons[batteryNum].gameObject.SetActive(value: true);
			batteryNum++;
			Save();
		}
	}

	private void UseBattery()
	{
		if (!(bar.fillAmount > 0f) && batteryNum != 0)
		{
			bar.fillAmount = 1f;
			batteryIcons[batteryNum - 1].gameObject.SetActive(value: false);
			batteryNum--;
		}
	}

	public void ChargeAll()
	{
		fullyCharged = true;
		bar.fillAmount = 1f;
	}
}
