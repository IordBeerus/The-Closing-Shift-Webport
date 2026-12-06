using UnityEngine;

public class AnimatorPlayer : MonoBehaviour
{
	private Animator anim;

	private void Start()
	{
		anim = GetComponent<Animator>();
	}

	public void SetBoolTrue(string name)
	{
		anim.SetBool(name, value: true);
	}

	public void SetBoolFalse(string name)
	{
		anim.SetBool(name, value: false);
	}
}
