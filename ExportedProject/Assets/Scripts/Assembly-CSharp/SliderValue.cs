using System;
using UnityEngine;
using UnityEngine.UI;

public class SliderValue : MonoBehaviour
{
	public Text ValueText;

	[HideInInspector]
	public float value;

	private void Update()
	{
		value = GetComponent<Slider>().value;
		double num = Math.Round(value, 2);
		ValueText.text = num.ToString();
		GetComponent<Slider>().value = (float)num;
	}
}
