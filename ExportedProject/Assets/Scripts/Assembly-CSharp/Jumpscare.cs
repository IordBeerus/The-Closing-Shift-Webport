using ThunderWire.Utility;
using UnityEngine;

public class Jumpscare : MonoBehaviour
{
	private JumpscareEffects effects;

	[Header("Jumpscare Setup")]
	public Animation AnimationObject;

	public AudioClip AnimationSound;

	public float SoundVolume = 0.5f;

	[Tooltip("Value sets how long will be player scared.")]
	public float ScareLevelSec = 33f;

	[SaveableField("")]
	[HideInInspector]
	public bool isPlayed;

	private void Start()
	{
		effects = Singleton<ScriptManager>.Instance.gameObject.GetComponent<JumpscareEffects>();
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.tag == "Player" && !isPlayed)
		{
			AnimationObject.Play();
			if ((bool)AnimationSound)
			{
				Tools.PlayOneShot2D(base.transform.position, AnimationSound, SoundVolume);
			}
			effects.Scare(ScareLevelSec);
			isPlayed = true;
		}
	}
}
