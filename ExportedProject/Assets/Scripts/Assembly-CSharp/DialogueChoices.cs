using System;
using UnityEngine;
using UnityEngine.Events;

[Serializable]
public class DialogueChoices
{
	public string optionText;

	public bool repeatable = true;

	public bool useItemOnChoose;

	public UnityEvent onChoose;

	public bool unlockPlayer = true;

	public bool unlockCamOnly;

	public float unlockOnTimer;

	[Header("Extras")]
	public AudioClip sfxOnChoose;

	public bool addAnotherEvent;

	public float addTimer;

	public UnityEvent additionalEvent;
}
