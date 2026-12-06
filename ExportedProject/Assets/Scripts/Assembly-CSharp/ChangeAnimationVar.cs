using UnityEngine;

public class ChangeAnimationVar : MonoBehaviour
{
	public Animator anim;

	public void SetBoolTrue(string name)
	{
		anim.SetBool(name, value: true);
	}

	public void SetBoolFalse(string name)
	{
		anim.SetBool(name, value: false);
	}
}
