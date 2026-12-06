using UnityEngine;
using UnityEngine.UI;

public class UI_ButtonEffects : MonoBehaviour
{
	private Button button;

	public AudioClip enter;

	private AudioSource AS;

	private void Start()
	{
		button = GetComponent<Button>();
		AS = base.gameObject.AddComponent<AudioSource>();
	}
}
