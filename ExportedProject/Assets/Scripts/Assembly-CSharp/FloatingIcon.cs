using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class FloatingIcon : MonoBehaviour
{
	private UIFader fader = new UIFader();

	private Image icon;

	private Rect rect;

	public GameObject FollowObject;

	private float smooth;

	private bool outOfDistance;

	private bool isVisible = true;

	private bool fadeOut = true;

	private void OnEnable()
	{
		icon = GetComponent<Image>();
		rect = new Rect(0f, 0f, Screen.width, Screen.height);
		smooth = Singleton<FloatingIconManager>.Instance.followSmooth;
	}

	private void Update()
	{
		if (isVisible)
		{
			if (!outOfDistance)
			{
				if (rect.Contains(icon.transform.position))
				{
					if (!fadeOut)
					{
						icon.enabled = true;
					}
					else
					{
						StartCoroutine(fader.StartFadeIO(icon.color.a, 2.5f, 1f, 4f));
						fadeOut = false;
					}
				}
				else
				{
					fader.fadeOut = true;
					StartCoroutine(FadeOut());
				}
			}
			if (!fader.fadeCompleted)
			{
				Color color = icon.color;
				color.a = fader.GetFadeAlpha();
				icon.color = color;
			}
		}
		else
		{
			icon.enabled = false;
		}
		Vector3 b = Camera.main.WorldToScreenPoint(FollowObject.transform.position);
		icon.transform.position = Vector3.Lerp(icon.transform.position, b, Time.deltaTime * (smooth * 10f));
	}

	public void SetIconVisible(bool state)
	{
		isVisible = state;
	}

	public void OutOfDIstance(bool isOut)
	{
		outOfDistance = isOut;
		if (isOut)
		{
			fader.fadeOut = true;
			if (base.transform.parent.parent.gameObject.activeSelf)
			{
				StartCoroutine(FadeOut());
			}
		}
	}

	private IEnumerator FadeOut()
	{
		yield return new WaitUntil(() => fader.fadeCompleted);
		icon.enabled = false;
		fadeOut = true;
	}
}
