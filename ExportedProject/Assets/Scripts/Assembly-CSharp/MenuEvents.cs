using UnityEngine;
using UnityEngine.UI;

public class MenuEvents : MonoBehaviour
{
	private Button btn;

	private Color TxtNormalColor;

	private Color BtnNormalColor;

	[Header("Text Colors")]
	public Color HoverColor = Color.white;

	public Color PressedColor = Color.white;

	public Color HoldColor = Color.white;

	public Color DisabledColor = Color.black;

	[Header("Button Colors")]
	public Color ButtonHover = Color.white;

	public Color ButtonPressed = Color.white;

	public Color ButtonHold = Color.white;

	[Header("Button Hold")]
	public bool isPressed;

	private bool hover;

	private bool pressed;

	private void Start()
	{
		if ((bool)base.transform.parent.GetComponent<Button>())
		{
			btn = base.transform.parent.GetComponent<Button>();
		}
		if (base.transform.childCount > 0 && (bool)base.transform.GetChild(0).GetComponent<Text>())
		{
			TxtNormalColor = base.transform.GetChild(0).GetComponent<Text>().color;
		}
		if ((bool)GetComponent<Image>())
		{
			BtnNormalColor = GetComponent<Image>().color;
		}
		if (isPressed)
		{
			ButtonHoldEvent(Hold: true);
		}
	}

	public void ButtonHoverEvent()
	{
		GetComponent<Image>().color = ButtonHover;
		base.transform.GetChild(0).GetComponent<Text>().color = HoverColor;
		hover = true;
	}

	public void ButtonPressedEvent()
	{
		GetComponent<Image>().color = ButtonPressed;
		base.transform.GetChild(0).GetComponent<Text>().color = PressedColor;
		pressed = true;
	}

	public void ButtonNormalEvent()
	{
		if (hover && !pressed)
		{
			GetComponent<Image>().color = BtnNormalColor;
			base.transform.GetChild(0).GetComponent<Text>().color = TxtNormalColor;
			hover = false;
		}
	}

	public void ButtonHoldEvent(bool Hold)
	{
		if (Hold)
		{
			pressed = true;
			hover = false;
			GetComponent<Image>().color = ButtonHold;
			base.transform.GetChild(0).GetComponent<Text>().color = HoldColor;
		}
		else
		{
			pressed = false;
			hover = false;
			GetComponent<Image>().color = BtnNormalColor;
			base.transform.GetChild(0).GetComponent<Text>().color = TxtNormalColor;
		}
	}

	public void ChangeTextColor(string color)
	{
		if ((bool)btn && !btn.interactable)
		{
			GetComponent<Text>().color = Color.black;
			return;
		}
		Color color2 = Color.clear;
		ColorUtility.TryParseHtmlString(color, out color2);
		GetComponent<Text>().color = color2;
	}

	public void ChangeImageColor(string color)
	{
		if ((bool)btn && !btn.interactable)
		{
			GetComponent<Text>().color = Color.black;
			return;
		}
		Color color2 = Color.clear;
		ColorUtility.TryParseHtmlString(color, out color2);
		GetComponent<Image>().color = color2;
	}
}
