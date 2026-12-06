using System;
using System.Collections;
using UnityEngine;

public class AnimationPlayEvent : MonoBehaviour
{
	public Animation m_animation;

	public string animationName;

	public wrapModes wrapMode;

	[Header("Destroy")]
	public bool destroyAfterPlay;

	public bool sendMessageDestroy;

	public GameObject sendMessageObject;

	[HideInInspector]
	[SaveableField("")]
	public bool isPlayed;

	public void PlayAnimation()
	{
		if (!isPlayed)
		{
			m_animation[animationName].wrapMode = (WrapMode)Enum.Parse(typeof(WrapMode), wrapMode.ToString());
			m_animation.Play(animationName);
			if (destroyAfterPlay)
			{
				StartCoroutine(DestroyAfter());
			}
			isPlayed = true;
		}
	}

	private IEnumerator DestroyAfter()
	{
		yield return new WaitUntil(() => !m_animation.isPlaying);
		if (!sendMessageDestroy)
		{
			UnityEngine.Object.Destroy(base.gameObject);
		}
		else
		{
			sendMessageObject.SendMessage("DestroyEvent", SendMessageOptions.DontRequireReceiver);
		}
	}
}
