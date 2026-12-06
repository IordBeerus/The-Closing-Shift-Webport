using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class Unlock_Delay : MonoBehaviour
{
	public string itemName;

	public bool removeAfterUnlock;

	public float waitTime = 10f;

	public GameObject fillBarCanvas;

	public Image fillBar;

	public Type_UnlockDelay unlockType;

	[Header("Audio")]
	public AudioClip tick;

	private AudioSource AS;

	[Header("Events")]
	public bool enableTickEvents;

	public List<TickEvents> tickEvents = new List<TickEvents>();

	public UnityEvent tryEvent;

	public UnityEvent untryEvent;

	public bool disableOnUnlock = true;

	public UnityEvent unlockEvent;

	public UnityEvent delayedUnlockEvent;

	private KeyCode FireKey;

	private AM_Inventory inventory;

	private InputController input;

	private Coroutine waitCo;

	private HFPS_GameManager gameManager;

	public int time;

	private bool complete;

	private Vector3 originalScale;

	private void Start()
	{
		fillBarCanvas.gameObject.SetActive(value: false);
		inventory = AM_Inventory.Instance;
		input = Singleton<InputController>.Instance;
		gameManager = Singleton<HFPS_GameManager>.Instance;
		AS = GetComponent<AudioSource>();
		base.gameObject.layer = LayerMask.NameToLayer(InteractManager.Instance.InteractLayer);
		originalScale = fillBar.gameObject.transform.localScale;
		if (AS == null)
		{
			AS = base.gameObject.AddComponent<AudioSource>();
			AS.clip = tick;
			AS.loop = true;
		}
		fillBar.fillAmount = 1f;
	}

	private void Update()
	{
		if (input.HasInputs())
		{
			FireKey = input.GetInput("Interact");
		}
		if ((bool)inventory.itemInHand && !complete)
		{
			Interact();
		}
		if ((float)time >= waitTime && !complete)
		{
			gameManager.UIPreventOverlap(State: false);
			if (removeAfterUnlock)
			{
				inventory.RemoveItemFromInventory(inventory.itemInHand.inInventoryIndex, unequipItem: true);
			}
			unlockEvent?.Invoke();
			complete = true;
			AS.Stop();
			fillBarCanvas.gameObject.SetActive(value: false);
			StartCoroutine(DelayedUnlock());
		}
	}

	private IEnumerator DelayedUnlock()
	{
		yield return new WaitForSeconds(0.01f);
		delayedUnlockEvent?.Invoke();
		if (disableOnUnlock)
		{
			base.gameObject.SetActive(value: false);
		}
	}

	private void Interact()
	{
		if (inventory.itemInHand.name == itemName && InteractManager.InteractingObject == base.gameObject)
		{
			if (unlockType == Type_UnlockDelay.Delay)
			{
				if (Input.GetKeyUp(FireKey))
				{
					untryEvent?.Invoke();
					if (AS.isPlaying)
					{
						AS.Stop();
					}
				}
				if (Input.GetKey(FireKey))
				{
					if (!AS.isPlaying)
					{
						AS.Play();
					}
					fillBarCanvas.gameObject.SetActive(value: true);
					tryEvent?.Invoke();
					gameManager.UIPreventOverlap(State: true);
					if (waitCo == null)
					{
						waitCo = StartCoroutine(Tick());
					}
				}
				else
				{
					fillBarCanvas.gameObject.SetActive(value: false);
					gameManager.UIPreventOverlap(State: false);
					if (waitCo != null)
					{
						StopCoroutine(waitCo);
						waitCo = null;
					}
					fillBar.fillAmount = 1f;
					time = 0;
				}
			}
			if (unlockType != Type_UnlockDelay.SavedDelay)
			{
				return;
			}
			if (Input.GetKeyUp(FireKey))
			{
				if (AS.isPlaying)
				{
					AS.Stop();
				}
				untryEvent?.Invoke();
			}
			if (Input.GetKey(FireKey))
			{
				if (!AS.isPlaying)
				{
					AS.Play();
				}
				fillBarCanvas.gameObject.SetActive(value: true);
				tryEvent?.Invoke();
				gameManager.UIPreventOverlap(State: true);
				if (waitCo == null)
				{
					waitCo = StartCoroutine(Tick());
				}
			}
			else
			{
				fillBarCanvas.gameObject.SetActive(value: false);
				gameManager.UIPreventOverlap(State: false);
				if (waitCo != null)
				{
					StopCoroutine(waitCo);
					waitCo = null;
				}
			}
		}
		else
		{
			if (AS.isPlaying)
			{
				AS.Stop();
			}
			fillBarCanvas.gameObject.SetActive(value: false);
			gameManager.UIPreventOverlap(State: false);
			if (waitCo != null)
			{
				StopCoroutine(waitCo);
				waitCo = null;
			}
			if (unlockType == Type_UnlockDelay.Delay)
			{
				fillBar.fillAmount = 1f;
				time = 0;
			}
		}
	}

	private IEnumerator Tick()
	{
		yield return new WaitForSeconds(1f);
		if (tickEvents.Count > 0)
		{
			for (int i = 0; i < tickEvents.Count; i++)
			{
				if (tickEvents[i].time == time)
				{
					tickEvents[i].OnTick?.Invoke();
				}
			}
		}
		fillBar.fillAmount -= 1f / waitTime;
		time++;
		waitCo = null;
	}
}
