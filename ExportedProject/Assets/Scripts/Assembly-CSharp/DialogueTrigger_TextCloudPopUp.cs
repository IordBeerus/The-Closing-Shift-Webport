using System.Collections;
using System.Collections.Generic;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class DialogueTrigger_TextCloudPopUp : MonoBehaviour
{
	public TextMeshPro text;

	public Localize localizeGO;

	[Space]
	public List<NamesFunction> names;

	[Space]
	public List<TextCloud> lineList;

	[Space]
	[HideInInspector]
	public string[] sentenceList;

	private bool localized;

	public UnityEvent OnComplete;

	[Header("Debug")]
	private int currentNum;

	private Coroutine co;

	private void Start()
	{
		if (localizeGO != null)
		{
			sentenceList = localizeGO.mTranslation.Split('\n');
			for (int i = 0; i < lineList.Count; i++)
			{
				lineList[i].text = sentenceList[i];
			}
		}
	}

	public void Activate()
	{
		text.gameObject.SetActive(value: true);
		co = StartCoroutine(CloudTextInterval());
	}

	public void StopText()
	{
		Debug.Log("text disable");
		text.gameObject.SetActive(value: false);
		if (co != null)
		{
			StopCoroutine(co);
		}
	}

	private IEnumerator CloudTextInterval()
	{
		text.text = lineList[currentNum].text;
		for (int i = 0; i < names.Count; i++)
		{
			if (names[i].name == lineList[currentNum].name)
			{
				text.transform.position = names[i].textPos.position;
			}
		}
		yield return new WaitForSeconds(5f);
		currentNum++;
		if (lineList.Count <= currentNum)
		{
			Debug.Log("text disable");
			text.gameObject.SetActive(value: false);
			OnComplete?.Invoke();
		}
		else
		{
			co = StartCoroutine(CloudTextInterval());
		}
	}
}
