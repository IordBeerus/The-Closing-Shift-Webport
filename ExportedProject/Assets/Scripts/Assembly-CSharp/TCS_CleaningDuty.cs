using System.Collections.Generic;
using I2.Loc;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class TCS_CleaningDuty : MonoBehaviour
{
	public bool onStart = true;

	public string cleaningText;

	public Text cleanUIText;

	public List<GameObject> toCleanList;

	public UnityEvent OnComplete;

	private int cleanNum;

	private int currentNum;

	private bool completed;

	private bool activated;

	private Localize localize;

	private void Start()
	{
		localize = GetComponent<Localize>();
		cleaningText = localize.mTranslation;
		for (int i = 0; i < toCleanList.Count; i++)
		{
			cleanNum++;
		}
		if (onStart)
		{
			Activate();
		}
	}

	public void Activate()
	{
		cleanUIText.text = cleaningText + " ";
		Text text = cleanUIText;
		text.text = text.text + currentNum + "/" + cleanNum;
	}

	public void Add()
	{
		if (!completed)
		{
			currentNum++;
			cleanUIText.text = cleaningText + " " + currentNum + "/" + cleanNum;
			if (currentNum == cleanNum)
			{
				Complete();
			}
		}
	}

	private void Complete()
	{
		cleanUIText.text = "";
		completed = true;
		OnComplete.Invoke();
	}
}
