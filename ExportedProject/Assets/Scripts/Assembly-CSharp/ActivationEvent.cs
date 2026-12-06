using System;
using UnityEngine;
using UnityEngine.Events;

[Serializable]
public class ActivationEvent
{
	[Header("--------------------------------------------------")]
	public float timer;

	public UnityEvent activationEvent;

	public AudioClip oneShotSound;

	[Space]
	public bool extra;

	public bool lockPlayer;

	public bool unlockPlayer;

	[Space]
	public bool fadeOut;

	public bool fadeIn;

	public bool blackOut;

	public bool blackIn;

	[Space]
	public bool movePlayer;

	public bool parentObj;

	public Transform obj;

	public Transform moveObjTo;
}
