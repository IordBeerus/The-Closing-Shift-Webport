using UnityEngine;
using UnityEngine.UI;

public class SupporterContents : MonoBehaviour
{
	public Toggle toggle;

	public GameObject supporterContents;

	private bool switched;

	public static SupporterContents Instance;

	private void Awake()
	{
		Instance = this;
	}

	private void Start()
	{
		if (toggle != null)
		{
			toggle.isOn = ES3.Load("SupporterContents", "Patreon.es3", defaultValue: true);
		}
		if (supporterContents != null)
		{
			Debug.Log("Patron is:" + ES3.Load("SupporterContents", "Patreon.es3", defaultValue: true));
			supporterContents.SetActive(ES3.Load("SupporterContents", "Patreon.es3", defaultValue: true));
		}
	}

	private void Update()
	{
		if (toggle == null)
		{
			return;
		}
		if (toggle.isOn)
		{
			if (switched)
			{
				Debug.Log("switched patreon on");
				ES3.Save("SupporterContents", toggle.isOn, "Patreon.es3");
				supporterContents.SetActive(value: true);
				switched = false;
			}
		}
		else if (!switched)
		{
			Debug.Log("switched patreon off");
			ES3.Save("SupporterContents", toggle.isOn, "Patreon.es3");
			supporterContents.SetActive(value: false);
			switched = true;
		}
	}
}
