using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class UIFadePanel : MonoBehaviour
{
	private UIFader fader = new UIFader();

	public Image FadeImage;

	public float FadeSpeed;

	public bool startFadeOut;

	[HideInInspector]
	public bool isFading;

	private void Awake()
	{
		if ((bool)FadeImage)
		{
			FadeImage.gameObject.SetActive(value: true);
		}
	}

	private void Start()
	{
		if (startFadeOut)
		{
			FadeImage.gameObject.SetActive(value: true);
			StartCoroutine(fader.StartFadeOut(FadeImage.color, FadeSpeed));
		}
	}

	public void FadeOut()
	{
		isFading = true;
		FadeImage.gameObject.SetActive(value: true);
		StartCoroutine(fader.StartFadeOut(FadeImage.color, FadeSpeed));
	}

	public void FadeOutAndDestroy(GameObject DestroyOBJ)
	{
		StartCoroutine(fader.StartFadeOut(FadeImage.color, FadeSpeed));
		StartCoroutine(WaitDestroy(DestroyOBJ));
	}

	private IEnumerator WaitDestroy(GameObject @object)
	{
		yield return new WaitUntil(() => fader.fadeCompleted);
		Object.Destroy(@object);
	}

	public void FadeIn()
	{
		isFading = true;
		FadeImage.gameObject.SetActive(value: true);
		StartCoroutine(fader.StartFadeIO(FadeImage.color, FadeSpeed));
	}

	public void FadeBlink(float time)
	{
		FadeImage.gameObject.SetActive(value: true);
		StartCoroutine(fader.StartFadeIO(FadeImage.color, FadeSpeed, 1f, 2.5f, time, UIFader.FadeOutAfter.Time));
	}

	private void Update()
	{
		if (fader.fadeCompleted)
		{
			FadeImage.raycastTarget = false;
			FadeImage.gameObject.SetActive(value: false);
		}
		FadeImage.color = fader.GetFadeColor();
	}

	private void FixedUpdate()
	{
		isFading = fader.fadeCompleted;
	}
}
