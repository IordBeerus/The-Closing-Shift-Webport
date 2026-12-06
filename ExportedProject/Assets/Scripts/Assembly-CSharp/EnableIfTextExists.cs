using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class EnableIfTextExists : MonoBehaviour
{
	public Text text;

	public UnityEvent OnEnable;

	public UnityEvent OnDisable;

	private void Update()
	{
		if (text.text != "")
		{
			OnEnable.Invoke();
		}
		else
		{
			OnDisable.Invoke();
		}
	}
}
