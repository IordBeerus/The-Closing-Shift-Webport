using System;
using UnityEngine;
using UnityEngine.Events;

[Serializable]
public class TCS_ItemReq_Set
{
	public string itemName;

	public string requiredInInventory;

	public bool useUpItem = true;

	public bool repeatable;

	public bool repickable;

	public AM_Item repickItem;

	public Transform placeableItemPos;

	public UnityEvent OnRepick;

	[Header("Fail Events")]
	public UnityEvent FailedEvent;

	[Header("Success Events")]
	public AudioClip sfx;

	public bool ActivationOnLoad;

	public UnityEvent OnSuccess;

	public bool additionalEvent;

	public float onDelay = 0.1f;

	public UnityEvent OnSuccessDelayed;

	public bool completed;

	public bool activated;

	public bool itemUsed;

	[Header("debug")]
	public GameObject StoredItem;

	public Transform activatePos;

	[HideInInspector]
	public bool initialStoredItem;
}
