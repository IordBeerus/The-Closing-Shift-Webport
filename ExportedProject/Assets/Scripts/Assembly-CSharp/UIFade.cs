using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class UIFade : MonoBehaviour
{
	public class FadeValue
	{
		public GameObject Obj;

		public float Value;

		public FadeValue(GameObject obj, float value)
		{
			Obj = obj;
			Value = value;
		}
	}

	public enum FadeOutAfter
	{
		Bool = 0,
		Time = 1
	}

	public enum DisableTypeAfter
	{
		Disable = 0,
		Destroy = 1,
		BothDestroy = 2
	}

	public delegate void ActionDelegate(UIFade fade);

	public bool fadeOut;

	private GameObject FadeObj;

	private FadeValue[] fadeValues;

	private FadeOutAfter outAfter;

	private DisableTypeAfter disableType;

	private Color m_fadeColor = new Color(1f, 1f, 1f, 0f);

	private float m_Alpha;

	private float m_fadeTo;

	private float m_fadeInSpeed;

	private float m_fadeOutSpeed;

	private float m_fadeOutTime;

	private float m_imgAlpha = 1f;

	private float m_txtAlpha = 1f;

	private float time;

	private bool start;

	private bool single;

	private bool fadeCompleted;

	private bool startFadeIn;

	private bool startFadeOut;

	private bool fadedIn;

	private bool fadedOut;

	private bool colorFade;

	public event ActionDelegate onFadeInEvent;

	public event ActionDelegate onFadeOutEvent;

	public static UIFade CreateInstance(GameObject FadeObject, string name = "[UIFader]", bool hide = true)
	{
		if (Object.FindObjectsOfType<UIFade>().Count((UIFade x) => x.FadeObj == FadeObject) < 1)
		{
			GameObject gameObject = new GameObject(name);
			if (hide)
			{
				gameObject.hideFlags = HideFlags.HideInHierarchy;
			}
			UIFade uIFade = gameObject.AddComponent<UIFade>();
			uIFade.FadeObj = FadeObject;
			return uIFade;
		}
		return Object.FindObjectsOfType<UIFade>().SingleOrDefault((UIFade x) => x.FadeObj == FadeObject);
	}

	public static UIFade FindUIFader(GameObject FadeObject)
	{
		if (Object.FindObjectsOfType<UIFade>().Count((UIFade x) => x.FadeObj == FadeObject) > 0)
		{
			return Object.FindObjectsOfType<UIFade>().SingleOrDefault((UIFade x) => x.FadeObj == FadeObject);
		}
		return null;
	}

	public void ImageTextAlpha(float ImageAlpha = 1f, float TextAlpha = 1f)
	{
		m_imgAlpha = ImageAlpha;
		m_txtAlpha = TextAlpha;
	}

	public void SetFadeValues(FadeValue[] values)
	{
		fadeValues = values;
	}

	public void FadeInOut(Color startColor, float fadeTo = 1f, float fadeInSpeed = 1.2f, float fadeOutSpeed = 2.5f, float fadeOutTime = 3f, bool SingleFade = false, DisableTypeAfter disableTypeAfter = DisableTypeAfter.Disable, FadeOutAfter fadeOutAfter = FadeOutAfter.Bool)
	{
		FadeObj.SetActive(value: true);
		outAfter = fadeOutAfter;
		m_fadeColor = startColor;
		m_fadeColor.a = 0f;
		m_fadeTo = fadeTo;
		m_fadeInSpeed = fadeInSpeed;
		m_fadeOutSpeed = fadeOutSpeed;
		m_fadeOutTime = fadeOutTime;
		startFadeIn = true;
		startFadeOut = false;
		fadedIn = false;
		fadedOut = false;
		colorFade = true;
		disableType = disableTypeAfter;
		single = SingleFade;
		fadeCompleted = false;
		start = true;
		time = 0f;
	}

	public void FadeInOut(float fadeTo = 1f, float fadeInSpeed = 1.2f, float fadeOutSpeed = 2.5f, float fadeOutTime = 3f, bool SingleFade = false, DisableTypeAfter disableTypeAfter = DisableTypeAfter.Disable, FadeOutAfter fadeOutAfter = FadeOutAfter.Bool)
	{
		FadeObj.SetActive(value: true);
		outAfter = fadeOutAfter;
		m_Alpha = 0f;
		m_fadeTo = fadeTo;
		m_fadeInSpeed = fadeInSpeed;
		m_fadeOutSpeed = fadeOutSpeed;
		m_fadeOutTime = fadeOutTime;
		startFadeIn = true;
		startFadeOut = false;
		fadedIn = false;
		fadedOut = false;
		colorFade = false;
		disableType = disableTypeAfter;
		single = SingleFade;
		fadeCompleted = false;
		start = true;
		time = 0f;
	}

	private void Update()
	{
		if (colorFade)
		{
			m_fadeColor.a = m_Alpha;
		}
		if (startFadeIn)
		{
			if (!fadedIn)
			{
				if (m_Alpha <= m_fadeTo)
				{
					m_Alpha += Time.deltaTime * m_fadeInSpeed;
				}
				else
				{
					fadedIn = true;
					m_Alpha = m_fadeTo;
					onFadeInEvent?.Invoke(this);
				}
			}
			else if (outAfter == FadeOutAfter.Bool)
			{
				if (fadeOut)
				{
					startFadeOut = true;
					startFadeIn = false;
				}
			}
			else if (outAfter == FadeOutAfter.Time)
			{
				time += Time.deltaTime;
				if (time > m_fadeOutTime)
				{
					startFadeOut = true;
					startFadeIn = false;
				}
			}
		}
		else if (startFadeOut && !fadedOut)
		{
			if (m_Alpha > 0.01f)
			{
				m_Alpha -= Time.deltaTime * m_fadeOutSpeed;
			}
			else
			{
				fadeCompleted = true;
				fadedIn = false;
				fadedOut = true;
				m_fadeColor.a = 0f;
				m_Alpha = 0f;
				onFadeOutEvent?.Invoke(this);
			}
		}
		if ((bool)FadeObj)
		{
			if (!fadeCompleted && start)
			{
				if (!single)
				{
					if (fadeValues != null && fadeValues.Length != 0)
					{
						Graphic[] array = (from x in FadeObj.GetComponentsInChildren<Graphic>()
							where x.gameObject.activeSelf
							select x).ToArray();
						foreach (Graphic g in array)
						{
							float a = (g.transform.GetComponent<Image>() ? GetAlpha(m_imgAlpha) : GetAlpha(m_txtAlpha));
							if (fadeValues.Count((FadeValue x) => x.Obj == g.gameObject) > 0)
							{
								a = fadeValues.SingleOrDefault((FadeValue x) => x.Obj == g.gameObject).Value;
							}
							Color color = g.color;
							color.a = a;
							g.color = color;
						}
					}
					else
					{
						Graphic[] array = (from x in FadeObj.GetComponentsInChildren<Graphic>()
							where x.gameObject.activeSelf
							select x).ToArray();
						foreach (Graphic graphic in array)
						{
							Color color2 = graphic.color;
							color2.a = (graphic.transform.GetComponent<Image>() ? GetAlpha(m_imgAlpha) : GetAlpha(m_txtAlpha));
							graphic.color = color2;
						}
					}
				}
				else
				{
					Graphic component = FadeObj.GetComponent<Graphic>();
					Color color3 = component.color;
					color3.a = (component.transform.GetComponent<Image>() ? GetAlpha(m_imgAlpha) : GetAlpha(m_txtAlpha));
					component.color = color3;
				}
			}
			else if (disableType == DisableTypeAfter.Disable)
			{
				FadeObj.SetActive(value: false);
				FadeObj = null;
				start = false;
			}
			else if (disableType == DisableTypeAfter.Destroy)
			{
				Object.Destroy(FadeObj);
				FadeObj = null;
				start = false;
			}
			else if (disableType == DisableTypeAfter.BothDestroy)
			{
				Object.Destroy(FadeObj);
				FadeObj = null;
				start = false;
				Object.Destroy(base.gameObject);
			}
		}
		else
		{
			Object.Destroy(base.gameObject);
		}
	}

	public void ResetGraphicsColor(float alpha = 0f)
	{
		if ((bool)FadeObj)
		{
			Graphic[] componentsInChildren = FadeObj.GetComponentsInChildren<Graphic>();
			foreach (Graphic obj in componentsInChildren)
			{
				Color color = obj.color;
				color.a = alpha;
				obj.color = color;
			}
		}
	}

	public float GetAlpha()
	{
		return m_Alpha;
	}

	public float GetAlpha(float max)
	{
		if (m_Alpha <= max)
		{
			return m_Alpha;
		}
		return max;
	}
}
