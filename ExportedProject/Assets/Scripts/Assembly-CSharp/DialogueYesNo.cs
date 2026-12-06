using System;
using System.Collections;
using System.Collections.Generic;
using I2.Loc;
using UnityEngine;

public class DialogueYesNo : MonoBehaviour
{
	[Header("activation conditions")]
	public bool onInteract = true;

	public bool useItem;

	public AudioClip sfxOnAsk;

	public string ItemName;

	public bool removeFromInventory = true;

	[Header("Face Target")]
	public bool ignoreY = true;

	public Transform target;

	[Space]
	public Localize i2Localize;

	[Header("UI")]
	public bool disableSentence;

	[TextArea]
	public string sentence;

	[Header("Must be under 4")]
	public List<DialogueChoices> choiceTexts = new List<DialogueChoices>(2);

	[Header("Debug")]
	private bool activated;

	private bool show;

	private int currentChoice;

	private string currentText;

	private InteractManager intManager;

	private DialogueManager manager;

	private DialogueTrigger diaTrigger;

	private AM_Inventory inventory;

	private Icons icon;

	private Coroutine choiceDelay;

	private void Save()
	{
		ES3.Save(base.transform.name + "dialogueYesNo", activated, SaveSystemManager.Instance.TempFile);
	}

	private void Load()
	{
		SaveSystemManager instance = SaveSystemManager.Instance;
		instance.save = (SaveSystemManager.Save)Delegate.Combine(instance.save, new SaveSystemManager.Save(Save));
		if (ES3.KeyExists(base.transform.name + "dialogueYesNo", SaveSystemManager.Instance.TempFile))
		{
			activated = ES3.Load<bool>(base.transform.name + "dialogueYesNo", SaveSystemManager.Instance.TempFile);
		}
	}

	private void Start()
	{
		intManager = InteractManager.Instance;
		base.gameObject.layer = LayerMask.NameToLayer(intManager.InteractLayer);
		manager = DialogueManager.Instance;
		inventory = AM_Inventory.Instance;
		icon = GetComponent<Icons>();
		diaTrigger = GetComponent<DialogueTrigger>();
		LocalizeThis();
	}

	private void LocalizeThis()
	{
		if (!(i2Localize == null))
		{
			string[] array = i2Localize.mTranslation.Split('\n');
			if (array.Length != 0 && !disableSentence)
			{
				sentence = array[0];
			}
			for (int i = 0; i < array.Length - 1; i++)
			{
				choiceTexts[i].optionText = array[i + 1];
			}
		}
	}

	public void Ask()
	{
		if (manager == null)
		{
			Start();
		}
		LocalizeThis();
		StartCoroutine(WaitForAFrame());
		if (sfxOnAsk != null)
		{
			AudioSource.PlayClipAtPoint(sfxOnAsk, base.transform.position);
		}
	}

	private IEnumerator WaitForAFrame()
	{
		for (int i = 0; i < manager.choiceTexts.Count; i++)
		{
			if (choiceTexts.Count > i)
			{
				manager.choiceTexts[i].text = choiceTexts[i].optionText;
			}
			else
			{
				manager.choiceTexts[i].text = "";
			}
		}
		yield return 0;
		show = true;
		Singleton<HFPS_GameManager>.Instance.isPlayerTalking = true;
		manager.YesNoPar.SetActive(value: true);
		if (!disableSentence)
		{
			manager.StartTypeSentence(sentence, lockPlayer: true);
		}
		choiceDelay = StartCoroutine(DelayBeforeChoice());
		FaceTarget();
	}

	public void FaceTarget()
	{
		if (!(target == null))
		{
			Vector3 forward = target.position - base.transform.position;
			if (ignoreY)
			{
				forward.y = 0f;
			}
			base.transform.rotation = Quaternion.LookRotation(forward);
		}
	}

	private IEnumerator DelayBeforeChoice()
	{
		yield return new WaitForSeconds(0.5f);
		choiceDelay = null;
	}

	private void Update()
	{
		if (!activated)
		{
			if (InteractManager.InteractingObject == base.gameObject && !show)
			{
				TryAsk();
			}
			else if (show)
			{
				ChoiceSelection();
			}
			ScrollThroughChoices();
		}
	}

	private void TryAsk()
	{
		if (onInteract && Input.GetKeyDown(InteractManager.interactKey) && (!useItem || (inventory.playerHand.childCount >= 1 && !(inventory.itemInHand.name != ItemName))))
		{
			Ask();
		}
	}

	private void ChoiceSelection()
	{
		if (choiceDelay == null && Input.GetKeyDown(InteractManager.interactKey))
		{
			OnChoiceSelect(currentChoice);
		}
	}

	private void OnChoiceSelect(int choiceNum)
	{
		if (choiceTexts[choiceNum].useItemOnChoose)
		{
			UseItem();
		}
		if (!choiceTexts[choiceNum].repeatable)
		{
			activated = true;
		}
		manager.YesNoPar.SetActive(value: false);
		if (!choiceTexts[choiceNum].unlockCamOnly)
		{
			manager.EndDialogue(choiceTexts[choiceNum].unlockPlayer, choiceTexts[choiceNum].unlockOnTimer);
		}
		else if (choiceTexts[choiceNum].unlockCamOnly)
		{
			manager.EndDialogue(choiceTexts[choiceNum].unlockPlayer, choiceTexts[choiceNum].unlockCamOnly, choiceTexts[choiceNum].unlockOnTimer);
		}
		manager.YesNoPointer.transform.position = manager.choiceTexts[choiceNum].transform.position;
		manager.dialogueText.text = "";
		show = false;
		Singleton<HFPS_GameManager>.Instance.isPlayerTalking = false;
		choiceTexts[choiceNum].onChoose.Invoke();
		if (choiceTexts[choiceNum].sfxOnChoose != null)
		{
			AudioSource.PlayClipAtPoint(choiceTexts[choiceNum].sfxOnChoose, base.transform.position);
		}
		if (choiceTexts[choiceNum].addAnotherEvent)
		{
			StartCoroutine(AdditionalEventTimer(choiceNum, choiceTexts[choiceNum].addTimer));
		}
		currentChoice = 0;
	}

	private IEnumerator AdditionalEventTimer(int choiceNum, float timer)
	{
		yield return new WaitForSeconds(timer);
		choiceTexts[choiceNum].additionalEvent.Invoke();
	}

	private void ScrollThroughChoices()
	{
		if (show)
		{
			if (Input.GetKeyDown(KeyCode.W))
			{
				if (currentChoice < choiceTexts.Count - 1)
				{
					currentChoice++;
				}
				else
				{
					currentChoice = 0;
				}
			}
			else if (Input.GetKeyDown(KeyCode.S))
			{
				if (currentChoice > 0)
				{
					currentChoice--;
				}
				else
				{
					currentChoice = choiceTexts.Count - 1;
				}
			}
			manager.YesNoPointer.transform.position = manager.choiceTexts[currentChoice].transform.position;
			manager.dialogueContinue.enabled = false;
		}
		else
		{
			manager.dialogueContinue.enabled = true;
		}
	}

	public void UseItem()
	{
		if (removeFromInventory)
		{
			inventory.GetItemWithIndex(inventory.itemInHand.inInventoryIndex).UseItem(itemPlaced: false);
		}
	}

	public void RemoveAt(int index)
	{
		choiceTexts.RemoveAt(index);
	}
}
