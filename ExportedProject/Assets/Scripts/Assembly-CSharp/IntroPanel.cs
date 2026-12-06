using UnityEngine;

public class IntroPanel : MonoBehaviour
{
	private void Start()
	{
		if (Application.isEditor)
		{
			base.gameObject.SetActive(value: false);
			Debug.Log("intro panel disabled");
		}
	}
}
