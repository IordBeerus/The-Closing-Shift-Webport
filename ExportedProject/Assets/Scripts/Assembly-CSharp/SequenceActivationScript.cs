using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SequenceActivationScript : MonoBehaviour
{
	public enum ActivationType
	{
		Interact = 0,
		Trigger = 1,
		Start = 2,
		Script = 3
	}

	[TextArea]
	public string Description;

	public bool activated;

	public int currentEventNum;

	public bool completed;

	public bool repeatable;

	public ActivationType activationType;

	public List<ActivationEvent> eventList;

	public bool inputActivation;

	public KeyCode extraInput;

	[Space]
	public bool conditional;

	public int numToActivate = 1;

	public int currentNum;

	private HFPS_GameManager gameManager;

	private FadePanel fadePanel;

	private bool isPlayed;

	private bool onceUnlock;

	private bool loadSound;

	private void Start()
	{
		if ((bool)InteractManager.Instance && base.gameObject.layer != LayerMask.NameToLayer("Ignore Raycast"))
		{
			base.gameObject.layer = LayerMask.NameToLayer(InteractManager.Instance.InteractLayer);
		}
		fadePanel = FadePanel.Instance;
		gameManager = Singleton<HFPS_GameManager>.Instance;
	}

	private void OnTriggerEnter(Collider other)
	{
		if (!activated && activationType == ActivationType.Trigger && other.tag == "Player")
		{
			PreActivation();
		}
	}

	private void Update()
	{
		if (!activated)
		{
			if (activationType == ActivationType.Interact && InteractManager.InteractingObject == base.gameObject && Input.GetKeyDown(InteractManager.interactKey))
			{
				PreActivation();
			}
			if (activationType == ActivationType.Start)
			{
				PreActivation();
			}
			if (inputActivation && Input.GetKeyDown(extraInput))
			{
				PreActivation();
			}
		}
	}

	public void PreActivation()
	{
		if (!activated)
		{
			if (!repeatable)
			{
				activated = true;
			}
			StartCoroutine(IntervalTimer());
		}
	}

	private IEnumerator IntervalTimer()
	{
		yield return new WaitForSeconds(eventList[currentEventNum].timer);
		Activation();
	}

	private void Activation()
	{
		if (numToActivate > 1 && currentNum + 1 != numToActivate)
		{
			currentNum++;
			return;
		}
		ActivationEvent activationEvent = eventList[currentEventNum];
		if (activationEvent.oneShotSound != null)
		{
			AudioSource.PlayClipAtPoint(activationEvent.oneShotSound, base.transform.position);
		}
		Extra(activationEvent);
		activationEvent.activationEvent.Invoke();
		if (eventList.Count - 1 == currentEventNum)
		{
			completed = true;
			currentEventNum = 0;
		}
		else
		{
			currentEventNum++;
			StartCoroutine(IntervalTimer());
		}
	}

	private void Extra(ActivationEvent E)
	{
		if (E.moveObjTo != null)
		{
			if (E.movePlayer)
			{
				gameManager.Player.transform.position = E.moveObjTo.position;
				gameManager.Player.transform.rotation = E.moveObjTo.rotation;
				if (E.parentObj)
				{
					gameManager.Player.transform.SetParent(E.moveObjTo);
				}
			}
			else
			{
				E.obj.position = E.moveObjTo.position;
				E.obj.rotation = E.moveObjTo.rotation;
				if (E.parentObj)
				{
					E.obj.SetParent(E.moveObjTo);
				}
			}
		}
		if (E.lockPlayer)
		{
			gameManager.LockPlayerControls(Controller: false);
		}
		if (E.unlockPlayer)
		{
			gameManager.LockPlayerControls(Controller: true);
		}
		if (E.fadeOut)
		{
			fadePanel.panelAnim.Play("FadeOut");
		}
		if (E.fadeIn)
		{
			fadePanel.panelAnim.Play("FadeIn");
		}
		if (E.blackOut)
		{
			fadePanel.panelAnim.Play("BlackOut");
		}
		if (E.blackIn)
		{
			fadePanel.panelAnim.Play("New State");
		}
	}
}
