using System.Collections.Generic;
using I2.Loc;
using UnityEngine;

public class DialogueYesNo_AddNRemove : MonoBehaviour
{
	public Localize i2Localize;

	public DialogueYesNo target;

	public List<DialogueChoices> ToAdd;

	private void Start()
	{
		if (i2Localize != null)
		{
			LocalizeThis();
		}
	}

	private void LocalizeThis()
	{
		string[] array = i2Localize.mTranslation.Split('\n');
		for (int i = 0; i < ToAdd.Count; i++)
		{
			ToAdd[i].optionText = array[i];
		}
	}

	public void AddOption(int ToAddIndex)
	{
		if (target != null)
		{
			target.choiceTexts.Add(ToAdd[ToAddIndex]);
		}
	}
}
