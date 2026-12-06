using UnityEngine;

public class FadePanel : MonoBehaviour
{
	public static FadePanel Instance;

	public Animator panelAnim;

	private void Awake()
	{
		Instance = this;
		panelAnim.GetComponent<Animator>();
	}
}
