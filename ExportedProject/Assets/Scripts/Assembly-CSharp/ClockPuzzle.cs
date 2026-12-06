using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class ClockPuzzle : MonoBehaviour
{
	public Grandma_AI grandma;

	public Transform playerCam;

	public Transform camPos;

	public float moveSpd = 2f;

	public AudioSource moveAS;

	public Transform minHand;

	public Transform hourHand;

	public ClockPuzzle_Hands minTrigger;

	public ClockPuzzle_Hands hrTrigger;

	public UnityEvent inEvent;

	public UnityEvent tryOutEvent;

	public UnityEvent outEvent;

	public UnityEvent completeEvent;

	[HideInInspector]
	public Quaternion minHandOriRot;

	[HideInInspector]
	public Quaternion hrHandOriRot;

	private bool controlling;

	private Coroutine CD;

	private bool complete;

	private bool getOutDelay;

	private void Start()
	{
		minHandOriRot = minHand.rotation;
		hrHandOriRot = hourHand.rotation;
		base.gameObject.layer = LayerMask.NameToLayer(InteractManager.Instance.InteractLayer);
	}

	public void ResetPuzzle()
	{
		if (!complete)
		{
			minHand.rotation = minHandOriRot;
			hourHand.rotation = hrHandOriRot;
		}
	}

	public void GoIn()
	{
		if (!complete)
		{
			Singleton<HFPS_GameManager>.Instance.LockPlayerControls(Controller: false, Interact: false, CursorVisible: false);
			inEvent.Invoke();
			controlling = true;
			playerCam.position = camPos.position;
			playerCam.rotation = camPos.rotation;
			StartCoroutine(GetOutDelay());
			grandma.ClockIsEdited(this);
		}
	}

	public void GoOut()
	{
		Singleton<HFPS_GameManager>.Instance.LockPlayerControls(Controller: true, Interact: true, CursorVisible: false);
		outEvent.Invoke();
		controlling = false;
		playerCam.localPosition = Vector3.zero;
		playerCam.localRotation = Quaternion.identity;
		grandma.clockBeingEditted = false;
	}

	private IEnumerator GetOutDelay()
	{
		getOutDelay = true;
		yield return new WaitForSeconds(0.5f);
		getOutDelay = false;
	}

	private void Update()
	{
		if (complete)
		{
			return;
		}
		if (controlling)
		{
			if (Input.GetKey(KeyCode.A) && !Input.GetKey(KeyCode.D))
			{
				if (!moveAS.isPlaying)
				{
					moveAS.Play();
				}
				minHand.Rotate(Vector3.forward * moveSpd, Space.Self);
			}
			if (Input.GetKey(KeyCode.D) && !Input.GetKey(KeyCode.A))
			{
				if (!moveAS.isPlaying)
				{
					moveAS.Play();
				}
				hourHand.Rotate(Vector3.forward * moveSpd, Space.Self);
			}
			if ((Input.GetKeyUp(KeyCode.D) || Input.GetKeyUp(KeyCode.A)) && !Input.GetKey(KeyCode.A) && !Input.GetKey(KeyCode.D))
			{
				if (moveAS.isPlaying)
				{
					moveAS.Stop();
				}
				Check();
			}
			if (!getOutDelay && Input.GetKeyDown(InteractManager.interactKey))
			{
				GoOut();
			}
		}
		else if (moveAS.isPlaying)
		{
			moveAS.Stop();
		}
	}

	private void Check()
	{
		if (minTrigger.isIn && hrTrigger.isIn)
		{
			complete = true;
			completeEvent.Invoke();
			GoOut();
		}
	}
}
