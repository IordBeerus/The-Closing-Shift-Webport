using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PatronCardLoaderMainMenu : MonoBehaviour
{
	public List<PatronCardMainMenu> PatronCards;

	public List<Button> PatronNameButtons;

	private string[] PatronNames;

	[TextArea(40, 50)]
	public string patronNames;

	public GameObject UICollectedCardsPar;

	public static PatronCardLoaderMainMenu Instance;

	private GameObject CurActiveCard;

	private void Awake()
	{
		Instance = this;
	}

	private void Start()
	{
		PatronNames = patronNames.Split('\n');
		for (int i = 0; i < PatronNameButtons.Count; i++)
		{
			PatronNameButtons[i].GetComponentInChildren<Text>().text = "?";
		}
		UICollectedCardsPar.SetActive(value: false);
		for (int j = 0; j < PatronCards.Count; j++)
		{
			if (PatronCards[j] == null || j >= PatronNameButtons.Count || PatronNameButtons[j] == null)
			{
				continue;
			}
			if (ES3.KeyExists(PatronCards[j].name + "Collected", SaveSystemManager.Instance.TempFile))
			{
				PatronNameButtons[j].GetComponentInChildren<Text>().text = PatronNames[j];
				PatronCards[j].cardCollected = true;
			}
			else if (ES3.KeyExists(PatronCards[j].name + "Collected", SaveSystemManager.Instance.CurrentFile))
			{
				PatronNameButtons[j].GetComponentInChildren<Text>().text = PatronNames[j];
				PatronCards[j].cardCollected = true;
			}
		}
	}

	public void PatronNameButtonPressed(Button button)
	{
		for (int i = 0; i < PatronNameButtons.Count; i++)
		{
			if (PatronNameButtons[i] == button)
			{
				if (i >= PatronCards.Count || PatronCards[i] == null)
				{
					continue;
				}
				if (CurActiveCard != null)
				{
					CurActiveCard.gameObject.SetActive(value: false);
				}
				if (PatronNameButtons[i].GetComponentInChildren<Text>().text != "?")
				{
					PatronCards[i].gameObject.SetActive(value: true);
				}
				if (PatronCards[i].cardCollected)
				{
					PatronCards[i].transform.localEulerAngles = Vector3.up * 180f;
				}
				CurActiveCard = PatronCards[i].gameObject;
			}
		}
	}
}
