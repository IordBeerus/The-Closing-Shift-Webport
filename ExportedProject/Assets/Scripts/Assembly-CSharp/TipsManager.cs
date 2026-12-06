using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TipsManager : MonoBehaviour
{
	public string[] Tips;

	[Space(5f)]
	public Text TipsText;

	[Header("Settings")]
	public string TipPrefix;

	public float TipTime;

	private List<int> tipsCache = new List<int>();

	private void OnEnable()
	{
		InvokeRepeating("ChangeTip", 0f, TipTime);
	}

	public void ResetInvoke()
	{
		InvokeRepeating("ChangeTip", 0f, TipTime);
	}

	private void Update()
	{
		if (!TipsText.gameObject.activeSelf)
		{
			CancelInvoke();
		}
	}

	private void ChangeTip()
	{
		if (string.IsNullOrEmpty(TipPrefix))
		{
			TipsText.text = Tips[GetTipNumber()];
		}
		else
		{
			TipsText.text = TipPrefix + ": " + Tips[GetTipNumber()];
		}
	}

	private int GetTipNumber()
	{
		if (tipsCache.Count != Tips.Length)
		{
			int num;
			if (!tipsCache.Contains(num = Random.Range(0, Tips.Length)))
			{
				tipsCache.Add(num);
				return num;
			}
		}
		else
		{
			tipsCache.Clear();
		}
		return 0;
	}
}
