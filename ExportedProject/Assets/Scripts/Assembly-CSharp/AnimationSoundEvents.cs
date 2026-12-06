using System.Collections.Generic;
using UnityEngine;

public class AnimationSoundEvents : MonoBehaviour
{
	public float soundVolume = 0.75f;

	public List<events> SoundEvents = new List<events>();

	private AudioSource Audio;

	private void Awake()
	{
		if ((bool)GetComponent<AudioSource>())
		{
			Audio = GetComponent<AudioSource>();
		}
	}

	public void EventPlaySound(string SoundEvent)
	{
		for (int i = 0; i < SoundEvents.Count; i++)
		{
			if (!(SoundEvents[i].eventName == SoundEvent) || !SoundEvents[i].eventSound)
			{
				continue;
			}
			if (SoundEvents[i].playMode == SoundMode.Once && !SoundEvents[i].isPlayed)
			{
				if (!Audio)
				{
					AudioSource.PlayClipAtPoint(SoundEvents[i].eventSound, base.transform.position, soundVolume);
				}
				else
				{
					Audio.clip = SoundEvents[i].eventSound;
					Audio.volume = soundVolume;
					Audio.Play();
				}
				SoundEvents[i].isPlayed = true;
			}
			if (SoundEvents[i].playMode == SoundMode.Default)
			{
				if (!Audio)
				{
					AudioSource.PlayClipAtPoint(SoundEvents[i].eventSound, base.transform.position, soundVolume);
					continue;
				}
				Audio.clip = SoundEvents[i].eventSound;
				Audio.volume = soundVolume;
				Audio.Play();
			}
		}
	}
}
