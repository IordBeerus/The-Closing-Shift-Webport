using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DialogueManager : MonoBehaviour
{
	[Header("UI Text Slots")]
	public Text dialogueText;

	public Image dialogueContinue;

	public float delay;

	[Header("Choices")]
	[HideInInspector]
	public GameObject YesNoPar;

	public List<Text> choiceTexts;

	public GameObject YesNoPointer;

	private string currentText;

	[HideInInspector]
	public Coroutine typeCo;

	[HideInInspector]
	public bool typing;

	public static DialogueManager Instance;

	[HideInInspector]
	public PlayerController fpController;

	[HideInInspector]
	public bool dialogueShown;

	public EnemyLookAtPlayer playerLookScript;

	private int skipLetter1;

	private int skipLetter2;

	private void Awake()
	{
		Instance = this;
		YesNoPar = YesNoPointer.transform.parent.gameObject;
	}

	private void Start()
	{
		fpController = Singleton<PlayerController>.Instance;
	}

	public void StartDialogue(string sentence, bool lockPlayer)
	{
		if (lockPlayer)
		{
			Singleton<HFPS_GameManager>.Instance.LockPlayerControls(Controller: false, Interact: false, CursorVisible: false);
		}
		dialogueShown = true;
		DisplayNextSentence(sentence, endDialogue: false);
	}

	public void DisplayNextSentence(string sentence, bool endDialogue)
	{
		if (endDialogue)
		{
			EndDialogue(unlockPlayer: true, 0f);
		}
		else
		{
			typeCo = StartCoroutine(TypeSentence(sentence));
		}
	}

	public void StartTypeSentence(string sentence, bool lockPlayer)
	{
		if (lockPlayer)
		{
			Singleton<HFPS_GameManager>.Instance.LockPlayerControls(Controller: false, Interact: false, CursorVisible: false);
		}
		typeCo = StartCoroutine(TypeSentence(sentence));
	}

	public IEnumerator TypeSentence(string sentence)
	{
		for (int i = 0; i < sentence.Length + 1; i++)
		{
			typing = true;
			if (i < sentence.Length)
			{
				if ((sentence[i].ToString() ?? "") == "<")
				{
					skipLetter1++;
				}
				else if ((sentence[i].ToString() ?? "") == ">")
				{
					skipLetter2++;
					yield return new WaitForSeconds(0f);
				}
			}
			if (skipLetter2 == 0 && skipLetter1 == 0)
			{
				yield return new WaitForSeconds(delay);
				currentText = sentence.Substring(0, i);
				dialogueText.text = currentText;
			}
			if (skipLetter2 == 2 && skipLetter1 == 2)
			{
				skipLetter1 = 0;
				skipLetter2 = 0;
			}
			if (currentText == sentence)
			{
				typing = false;
			}
		}
	}

	public void EndDialogue(bool unlockPlayer, float timer)
	{
		if (typeCo != null)
		{
			StopCoroutine(typeCo);
		}
		dialogueText.text = "";
		dialogueContinue.gameObject.SetActive(value: false);
		StartCoroutine(PlayerUnlockTimer(unlockPlayer, timer));
		dialogueShown = false;
	}

	public void EndDialogue(bool unlockPlayer, bool unlockCamOnly, float timer)
	{
		if (typeCo != null)
		{
			StopCoroutine(typeCo);
		}
		dialogueText.text = "";
		dialogueContinue.gameObject.SetActive(value: false);
		StartCoroutine(PlayerUnlockCamTimer(unlockCamOnly, timer));
		dialogueShown = false;
	}

	private IEnumerator PlayerUnlockTimer(bool unlockPlayer, float timer)
	{
		yield return new WaitForSeconds(timer);
		if (unlockPlayer && (bool)Singleton<HFPS_GameManager>.Instance)
		{
			Singleton<HFPS_GameManager>.Instance.LockPlayerControls(Controller: true, Interact: true, CursorVisible: false);
		}
	}

	private IEnumerator PlayerUnlockCamTimer(bool unlockCamOnly, float timer)
	{
		yield return new WaitForSeconds(timer);
		if (unlockCamOnly && (bool)Singleton<HFPS_GameManager>.Instance)
		{
			Singleton<HFPS_GameManager>.Instance.LockPlayerMovementOnly();
		}
	}

	public void SkipToDisplayAll(string completeText)
	{
		typing = false;
		StopAllCoroutines();
		dialogueText.text = completeText;
	}
}
