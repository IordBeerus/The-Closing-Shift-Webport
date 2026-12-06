using System.Collections.Generic;
using I2.Loc;
using UnityEngine;
using UnityEngine.Events;

public class DialogueTrigger_ChoiceNode : MonoBehaviour
{
	[TextArea(10, 10)]
	public string lines;

	[HideInInspector]
	public string[] sentenceList;

	[Space]
	public bool unlockPlayerOnFinish = true;

	public bool unlockCamOnlyOnFinish;

	[Space]
	public bool activateOnLoad;

	public bool activated;

	public AudioClip onStart;

	public UnityEvent OnStart;

	public AudioClip onFinish;

	public UnityEvent OnFinish;

	[Space]
	public bool localizeFromThisGO = true;

	public Localize localizeGO;

	private bool isLocalized;

	private void Start()
	{
		SetupDialogue();
	}

	private void SetupDialogue()
	{
		if (localizeFromThisGO)
		{
			localizeGO = GetComponent<Localize>();
		}
		if (localizeGO != null)
		{
			LocalizeDialogue();
		}
		string[] array = lines.Split('\n');
		sentenceList = array;
	}

	private void LocalizeDialogue()
	{
		if (isLocalized)
		{
			return;
		}
		isLocalized = true;
		string[] array = localizeGO.mTranslation.Split('\n');
		List<string> list = new List<string>();
		for (int i = 0; i < array.Length; i++)
		{
			if (!string.IsNullOrWhiteSpace(array[i]))
			{
				list.Add(array[i]);
				if (array.Length - 1 == i)
				{
					string text = string.Join("\n", list);
					lines = text;
				}
			}
			else
			{
				string text2 = string.Join("\n", list);
				lines = text2;
				list.Clear();
			}
		}
	}
}
