using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class SaveNotification : MonoBehaviour
{
	public GameObject saveNotification;

	private bool isFaded;

	private Image s_image;

	private Text s_text;

	private void Start()
	{
		saveNotification.SetActive(value: false);
		isFaded = false;
	}

	public void ShowSaveNotification(float time)
	{
		if (!isFaded)
		{
			saveNotification.SetActive(value: true);
		}
		FadeIn(time);
	}

	private IEnumerator FadeIn(float t)
	{
		s_image.CrossFadeAlpha(1f, 0.5f, ignoreTimeScale: false);
		s_text.CrossFadeAlpha(1f, 0.5f, ignoreTimeScale: false);
		yield return new WaitForSeconds(t);
		StartCoroutine(FadeOut());
	}

	private IEnumerator FadeOut()
	{
		s_image.CrossFadeAlpha(0.1f, 0.5f, ignoreTimeScale: false);
		s_text.CrossFadeAlpha(0.1f, 0.5f, ignoreTimeScale: false);
		saveNotification.SetActive(value: false);
		isFaded = true;
		yield return null;
	}
}
