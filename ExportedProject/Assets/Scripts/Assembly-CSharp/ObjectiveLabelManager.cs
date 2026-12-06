using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ObjectiveLabelManager : MonoBehaviour
{
	public GameObject backgrounds;

	public GameObject label;

	public Text objective;

	public List<string> objectiveText;

	public void SetObjectiveText(int textIndex)
	{
		objective.text = objectiveText[textIndex];
	}

	private void Update()
	{
		if (objective.text != "")
		{
			backgrounds.SetActive(value: true);
			label.SetActive(value: true);
			objective.gameObject.SetActive(value: true);
		}
		else
		{
			backgrounds.SetActive(value: false);
			label.SetActive(value: false);
			objective.gameObject.SetActive(value: false);
		}
	}
}
