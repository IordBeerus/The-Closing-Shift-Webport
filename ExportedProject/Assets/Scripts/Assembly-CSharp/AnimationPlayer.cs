using UnityEngine;

public class AnimationPlayer : MonoBehaviour
{
	public Animation anim;

	public void PlayAnimation(string animName)
	{
		anim.Play(animName);
	}
}
