using System;
using ChillasArtGames.ScriptActivation;
using UnityEngine;
using UnityEngine.Events;

[Serializable]
public class DialogueSet
{
	[TextArea(10, 10)]
	public string lines;

	[HideInInspector]
	public string[] sentenceList;

	[Space]
	public bool unlockPlayerOnFinish = true;

	public bool unlockCamOnlyOnFinish;

	[Space]
	public bool activateOnLoad;

	public bool activated;

	public AudioClip onStart;

	public UnityEvent OnStart;

	public AudioClip onFinish;

	public UnityEvent OnFinish;

	[Header("On Finish Settings")]
	public bool goToNextDialogueSet;

	public bool changeDiaType;

	public ActivationType diaTypeChange;
}
