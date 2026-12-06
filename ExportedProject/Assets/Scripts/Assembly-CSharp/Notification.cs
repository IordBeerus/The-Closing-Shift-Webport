using UnityEngine;
using UnityEngine.UI;

public class Notification : MonoBehaviour
{
	[HideInInspector]
	public string id = "";

	public GameObject Graphic;

	public Image IconSprite;

	public Vector3 FadeTo;

	public float FadeSmooth = 10f;

	public float FadeInSpeed = 2f;

	public float FadeOutSpeed = 5f;

	private Vector3 currPos;

	private bool start;

	private Vector3 velocity;

	private void Update()
	{
		if (start && base.gameObject.transform.parent != null)
		{
			currPos = Vector3.SmoothDamp(currPos, FadeTo, ref velocity, Time.deltaTime * FadeSmooth);
			Graphic.transform.localPosition = currPos;
		}
	}

	public void SetMessage(string message, float time = 3f, Sprite icon = null, bool upper = true)
	{
		ResetGraphicColor();
		Graphic.GetComponentInChildren<Text>().text = (upper ? message.ToUpper() : message);
		if ((bool)IconSprite && icon != null)
		{
			IconSprite.sprite = icon;
		}
		UIFade uIFade = UIFade.CreateInstance(base.gameObject, "[UIFader]" + base.gameObject.name);
		uIFade.ImageTextAlpha(0.75f);
		uIFade.SetFadeValues(new UIFade.FadeValue[1]
		{
			new UIFade.FadeValue(IconSprite.gameObject, 1f)
		});
		uIFade.FadeInOut(1f, FadeInSpeed, FadeOutSpeed, time, SingleFade: false, UIFade.DisableTypeAfter.BothDestroy, UIFade.FadeOutAfter.Time);
		currPos = Graphic.transform.localPosition;
		start = true;
	}

	private void ResetGraphicColor()
	{
		Graphic[] componentsInChildren = GetComponentsInChildren<Graphic>();
		foreach (Graphic obj in componentsInChildren)
		{
			Color color = obj.color;
			color.a = 0f;
			obj.color = color;
		}
	}
}
