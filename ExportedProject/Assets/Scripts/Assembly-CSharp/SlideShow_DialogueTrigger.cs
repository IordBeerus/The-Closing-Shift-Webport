using System.Collections;
using System.Collections.Generic;
using ChillasArtGames.ScriptActivation;
using I2.Loc;
using UnityEngine;
using UnityEngine.UI;

public class SlideShow_DialogueTrigger : MonoBehaviour
{
	public bool showOnSubtitle = true;

	public Text customSubtitle;

	public AudioSource AS;

	[Header("Debug")]
	public int dialogueNum;

	public int lineNum;

	public bool isTalking;

	private bool startedConvo;

	public bool show;

	private bool completed;

	[Header("Properties")]
	public Transform HeadPos;

	public ActivationType activationType;

	public bool facePlayer;

	public bool returnRotation;

	public bool repeatable;

	[Space]
	public bool localizeFromThisGO = true;

	public Localize localizeGO;

	[Header("Events")]
	public bool fireEvents;

	public List<DialogueEvent> dialogueEvent = new List<DialogueEvent>();

	[Space]
	public List<AudioClip> DialoguesSFX;

	public List<DialogueSet> Dialogues;

	private Localize localize;

	private DialogueManager manager;

	private Coroutine convoCD;

	private Coroutine numChangeCo;

	private PlayerController player;

	private Coroutine startConvoCo;

	private Quaternion savedRot;

	private int dialogueIndex;

	private bool localized;

	private bool started;

	private Text prevSubText;

	private void Save()
	{
		List<bool> list = new List<bool>();
		for (int i = 0; i < Dialogues.Count; i++)
		{
			if (Dialogues[i].activated)
			{
				list.Add(item: true);
			}
			else
			{
				list.Add(item: false);
			}
		}
		if ((bool)SaveSystemManager.Instance)
		{
			ES3.Save(base.transform.name + "FinishEventActivation", list, SaveSystemManager.Instance.TempFile);
			ES3.Save(base.transform.name + "DialogueCompletion", completed, SaveSystemManager.Instance.TempFile);
		}
	}

	private void Load()
	{
		if (ES3.KeyExists(base.transform.name + "FinishEventActivation", SaveSystemManager.Instance.TempFile))
		{
			LoadVariables(SaveSystemManager.Instance.TempFile);
		}
	}

	private void LoadVariables(string fileName)
	{
		if (ES3.Load(base.transform.name + "DialogueCompletion", fileName, defaultValue: false))
		{
			completed = true;
		}
		List<bool> list = ES3.Load<List<bool>>(base.transform.name + "FinishEventActivation", fileName);
		for (int i = 0; i < Dialogues.Count; i++)
		{
			if (list[i] && Dialogues[i].activateOnLoad)
			{
				Dialogues[i].OnFinish.Invoke();
				Dialogues[i].OnStart.Invoke();
				Dialogues[i].activated = true;
			}
		}
	}

	public void FacePlayer(bool face)
	{
		facePlayer = face;
	}

	public void ChanageActivationType(string typeName)
	{
		if (typeName == "Interact")
		{
			activationType = ActivationType.Interact;
		}
		if (typeName == "Trigger")
		{
			activationType = ActivationType.Trigger;
		}
		if (typeName == "Script")
		{
			activationType = ActivationType.Script;
		}
		if (typeName == "Start")
		{
			activationType = ActivationType.Start;
		}
	}

	private void Awake()
	{
		savedRot = base.transform.rotation;
	}

	private void Start()
	{
		manager = DialogueManager.Instance;
		prevSubText = manager.dialogueText;
		player = Singleton<PlayerController>.Instance;
		if ((bool)InteractManager.Instance)
		{
			base.gameObject.layer = LayerMask.NameToLayer(InteractManager.Instance.InteractLayer);
		}
		if (localizeFromThisGO)
		{
			localizeGO = GetComponent<Localize>();
		}
		if (localizeGO != null)
		{
			LocalizeDialogue();
		}
		SetupDialogue();
	}

	private void OnTriggerEnter(Collider other)
	{
		if (activationType == ActivationType.Trigger && other.CompareTag("Player"))
		{
			TriggerDialogue();
		}
	}

	private void SetupDialogue()
	{
		for (int i = 0; i < Dialogues.Count; i++)
		{
			string[] sentenceList = Dialogues[i].lines.Split('\n');
			Dialogues[i].sentenceList = sentenceList;
		}
	}

	private void LocalizeDialogue()
	{
		if (localized)
		{
			return;
		}
		localized = true;
		string[] array = localizeGO.mTranslation.Split('\n');
		dialogueIndex = 0;
		List<string> list = new List<string>();
		for (int i = 0; i < array.Length; i++)
		{
			if (dialogueIndex >= Dialogues.Count)
			{
				continue;
			}
			if (!string.IsNullOrWhiteSpace(array[i]))
			{
				list.Add(array[i]);
				if (array.Length - 1 == i)
				{
					string lines = string.Join("\n", list);
					Dialogues[dialogueIndex].lines = lines;
				}
			}
			else
			{
				string lines2 = string.Join("\n", list);
				Dialogues[dialogueIndex].lines = lines2;
				list.Clear();
				dialogueIndex++;
			}
		}
	}

	private void FireDialogueEvent()
	{
		if (dialogueEvent.Count <= 0)
		{
			return;
		}
		for (int i = 0; i < dialogueEvent.Count; i++)
		{
			if (dialogueEvent[i].lineNum == lineNum)
			{
				dialogueEvent[i].triggerEvent.Invoke();
			}
		}
	}

	private void PlaySfxPerLine()
	{
		if (DialoguesSFX.Count > 0)
		{
			AS.clip = DialoguesSFX[lineNum];
			AS.Play();
		}
	}

	public void TriggerDialogue()
	{
		if (completed || (!startedConvo && manager.dialogueText.text != ""))
		{
			return;
		}
		if (localizeGO != null)
		{
			LocalizeDialogue();
			SetupDialogue();
		}
		if (manager == null)
		{
			manager = DialogueManager.Instance;
		}
		if (convoCD != null)
		{
			return;
		}
		if (lineNum != Dialogues[dialogueNum].sentenceList.Length)
		{
			if (!startedConvo)
			{
				FireDialogueEvent();
				if (HeadPos != null)
				{
					manager.playerLookScript.target = HeadPos;
				}
				manager.StartDialogue(Dialogues[dialogueNum].sentenceList[lineNum - 1], lockPlayer: true);
				PlaySfxPerLine();
				if (!showOnSubtitle && customSubtitle != null)
				{
					manager.dialogueText = customSubtitle;
				}
				startedConvo = true;
				lineNum++;
			}
			else if (manager.typing)
			{
				manager.SkipToDisplayAll(Dialogues[dialogueNum].sentenceList[lineNum - 1]);
			}
			else
			{
				FireDialogueEvent();
				PlaySfxPerLine();
				manager.DisplayNextSentence(Dialogues[dialogueNum].sentenceList[lineNum - 1], endDialogue: false);
				lineNum++;
			}
		}
		else
		{
			EndConvo();
		}
	}

	public void EndConvo()
	{
		if (!startedConvo)
		{
			return;
		}
		if (manager.typing)
		{
			manager.SkipToDisplayAll(Dialogues[dialogueNum].sentenceList[lineNum - 1]);
			return;
		}
		startedConvo = false;
		lineNum = 0;
		manager.dialogueText.text = "";
		if (!Dialogues[dialogueNum].unlockCamOnlyOnFinish)
		{
			manager.EndDialogue(Dialogues[dialogueNum].unlockPlayerOnFinish, 0f);
		}
		else if (Dialogues[dialogueNum].unlockCamOnlyOnFinish)
		{
			manager.EndDialogue(Dialogues[dialogueNum].unlockPlayerOnFinish, Dialogues[dialogueNum].unlockCamOnlyOnFinish, 0f);
		}
		Dialogues[dialogueNum].activated = true;
		Dialogues[dialogueNum].OnFinish.Invoke();
		if (Dialogues[dialogueNum].goToNextDialogueSet && Dialogues.Count > dialogueNum)
		{
			SetDialogue(dialogueNum + 1);
		}
		if (Dialogues[dialogueNum].onFinish != null)
		{
			AudioSource.PlayClipAtPoint(Dialogues[dialogueNum].onFinish, base.transform.position);
		}
		if (base.gameObject.activeSelf)
		{
			convoCD = StartCoroutine(DelayOnEnd());
		}
		manager.dialogueContinue.gameObject.SetActive(value: false);
		if (!repeatable)
		{
			completed = true;
		}
		Save();
		AS.Stop();
		manager.dialogueText = prevSubText;
	}

	private IEnumerator DelayOnEnd()
	{
		yield return new WaitForSeconds(1.5f);
		convoCD = null;
	}

	private void Update()
	{
		if (activationType == ActivationType.Start && !started)
		{
			started = true;
			TriggerDialogue();
		}
		if (startedConvo)
		{
			if (facePlayer)
			{
				Vector3 forward = player.transform.position - base.transform.position;
				forward.y = 0f;
				base.transform.rotation = Quaternion.LookRotation(forward);
			}
			if (!isTalking)
			{
				isTalking = true;
				if ((bool)Singleton<HFPS_GameManager>.Instance)
				{
					Singleton<HFPS_GameManager>.Instance.isPlayerTalking = true;
				}
				Dialogues[dialogueNum].OnStart.Invoke();
				if (Dialogues[dialogueNum].onStart != null)
				{
					AudioSource.PlayClipAtPoint(Dialogues[dialogueNum].onStart, base.transform.position);
				}
			}
		}
		else if (isTalking)
		{
			if (facePlayer && returnRotation)
			{
				base.transform.rotation = savedRot;
			}
			isTalking = false;
			if ((bool)Singleton<HFPS_GameManager>.Instance)
			{
				Singleton<HFPS_GameManager>.Instance.isPlayerTalking = false;
			}
		}
		if (activationType == ActivationType.Interact)
		{
			if (InteractManager.InteractingObject == base.gameObject)
			{
				show = true;
				if (Input.GetKeyDown(KeyCode.Mouse0))
				{
					TriggerDialogue();
				}
			}
			else if (startedConvo && Input.GetKeyDown(KeyCode.Mouse0))
			{
				TriggerDialogue();
			}
		}
		else if (activationType != ActivationType.Interact)
		{
			if (startedConvo && Input.GetKeyDown(KeyCode.Mouse0))
			{
				TriggerDialogue();
			}
		}
		else if (Input.GetKeyDown(KeyCode.Mouse0))
		{
			TriggerDialogue();
		}
		if (manager.dialogueText.text != "" && startedConvo)
		{
			if (manager.typing)
			{
				manager.dialogueContinue.gameObject.SetActive(value: false);
			}
			else if (lineNum < Dialogues[dialogueNum].sentenceList.Length)
			{
				manager.dialogueContinue.gameObject.SetActive(value: true);
			}
			else
			{
				manager.dialogueContinue.gameObject.SetActive(value: false);
			}
		}
	}

	public void StartConvo()
	{
		if (!completed)
		{
			if (convoCD != null)
			{
				StopCoroutine(convoCD);
				convoCD = null;
			}
			if (startConvoCo != null)
			{
				StopCoroutine(startConvoCo);
				startConvoCo = StartCoroutine(StartConvoDelay());
			}
			else
			{
				startConvoCo = StartCoroutine(StartConvoDelay());
			}
		}
	}

	private IEnumerator StartConvoDelay()
	{
		yield return new WaitForSeconds(0.01f);
		manager.dialogueText.text = "";
		startedConvo = false;
		lineNum = 0;
		completed = false;
		show = true;
		TriggerDialogue();
		startConvoCo = null;
	}

	public void SetDialogue(int num)
	{
		ClearDialogue();
		dialogueNum = num;
	}

	public void ClearDialogue()
	{
		if (manager == null)
		{
			Start();
		}
		if (manager.typeCo != null)
		{
			manager.typeCo = null;
		}
		manager.dialogueText.text = "";
	}
}
