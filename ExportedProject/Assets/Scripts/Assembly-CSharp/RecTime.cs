using UnityEngine;
using UnityEngine.UI;

public class RecTime : MonoBehaviour
{
	public float recTimeSpd = 5f;

	public Text UIhrs;

	public Text UIMins;

	public Text UISecs;

	public float hours;

	public float minutes;

	public float seconds;

	public float time;

	public string timeOnStop;

	public bool tracking = true;

	private void Awake()
	{
		Object.DontDestroyOnLoad(base.gameObject);
	}

	private void Update()
	{
		if (Time.timeScale != 0f)
		{
			time += Time.deltaTime * recTimeSpd;
			hours = time / 3600f;
			minutes = time % 3600f / 60f;
			seconds = time % 3600f % 60f;
		}
		if (Mathf.FloorToInt(hours) < 10)
		{
			UIhrs.text = "0" + Mathf.FloorToInt(hours);
		}
		else
		{
			UIhrs.text = Mathf.FloorToInt(hours).ToString();
		}
		if (Mathf.FloorToInt(minutes) < 10)
		{
			UIMins.text = "0" + Mathf.FloorToInt(minutes);
		}
		else
		{
			UIMins.text = Mathf.RoundToInt(minutes).ToString();
		}
		if (Mathf.RoundToInt(seconds) < 10)
		{
			UISecs.text = "0" + Mathf.FloorToInt(seconds);
		}
		else
		{
			UISecs.text = Mathf.RoundToInt(seconds).ToString();
		}
	}

	private void OnDisable()
	{
		time = 0f;
	}
}
