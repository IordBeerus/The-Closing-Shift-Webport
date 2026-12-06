using System;
using UnityEngine;

[Serializable]
public class events
{
	public string eventName;

	public AudioClip eventSound;

	public SoundMode playMode;

	[HideInInspector]
	public bool isPlayed;
}
