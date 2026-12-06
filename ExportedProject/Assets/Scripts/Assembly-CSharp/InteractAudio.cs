using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class InteractAudio : MonoBehaviour
{
	private AudioSource audioS;

	public AudioType audioType;

	public AudioClip switchSound;

	[Range(0f, 1f)]
	public float switchVolume;

	private bool isPlaying;

	private void Start()
	{
		audioS = GetComponent<AudioSource>();
	}

	public void UseObject()
	{
		switch (audioType)
		{
		case AudioType.Once:
			if (!audioS.isPlaying)
			{
				audioS.Play();
			}
			break;
		case AudioType.Switch:
			if (isPlaying)
			{
				if ((bool)switchSound)
				{
					AudioSource.PlayClipAtPoint(switchSound, base.transform.position, switchVolume);
				}
				audioS.Play();
				isPlaying = true;
			}
			else
			{
				if ((bool)switchSound)
				{
					AudioSource.PlayClipAtPoint(switchSound, base.transform.position, switchVolume);
				}
				audioS.Stop();
				isPlaying = false;
			}
			break;
		}
	}
}
