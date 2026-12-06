using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class TCS_Timer : MonoBehaviour
{
	public TextMeshPro uiTextMin;

	public TextMeshPro uiTextSec;

	public float timerLength = 120f;

	public UnityEvent OnFinish;

	[Header("Timer")]
	public float timeRemaining;

	public float minutes;

	public float seconds;

	private bool finished;

	private void Start()
	{
		timeRemaining = timerLength;
	}

	private void Update()
	{
		if (timeRemaining > 0f)
		{
			timeRemaining -= Time.deltaTime;
		}
		else if (!finished)
		{
			finished = true;
			OnFinish?.Invoke();
		}
		DisplayTime(timeRemaining);
	}

	private void DisplayTime(float timeToDisplay)
	{
		minutes = Mathf.FloorToInt(timeToDisplay / 60f);
		seconds = Mathf.FloorToInt(timeToDisplay % 60f);
		uiTextMin.text = minutes.ToString();
		uiTextSec.text = seconds.ToString();
	}
}
