using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class Keypad : MonoBehaviour
{
	[Header("Materials")]
	public MeshRenderer LedRed;

	public Material LedRedOn;

	public MeshRenderer LedGreen;

	public Material LedGreenOn;

	public Material LedOff;

	[Header("Setup")]
	public int AccessCode;

	public TextMesh AccessCodeText;

	private MeshRenderer textRenderer;

	[Header("Sounds")]
	public AudioClip enterCode;

	public AudioClip accessGranted;

	public AudioClip accessDenied;

	[Space(15f)]
	public UnityEvent OnAccessGranted;

	[Space(7f)]
	public UnityEvent OnAccessDenied;

	private string numberInsert = "";

	private bool confirmCode;

	private bool enableInsert = true;

	[HideInInspector]
	public bool m_accessGranted;

	private void Start()
	{
		textRenderer = AccessCodeText.gameObject.GetComponent<MeshRenderer>();
	}

	public void InsertCode(int number)
	{
		if (numberInsert.Length < AccessCode.ToString().Length && enableInsert && number != 10 && number != 11)
		{
			numberInsert += number;
			if ((bool)enterCode)
			{
				AudioSource.PlayClipAtPoint(enterCode, Camera.main.transform.position);
			}
		}
		if (string.IsNullOrEmpty(numberInsert))
		{
			return;
		}
		switch (number)
		{
		case 10:
			if (numberInsert.Length > 0)
			{
				numberInsert = numberInsert.Remove(numberInsert.Length - 1);
				if ((bool)enterCode)
				{
					AudioSource.PlayClipAtPoint(enterCode, Camera.main.transform.position);
				}
			}
			break;
		case 11:
			confirmCode = true;
			break;
		}
	}

	private void Update()
	{
		if (enableInsert)
		{
			textRenderer.material.SetColor("_Color", Color.white);
			AccessCodeText.text = numberInsert;
		}
		if (numberInsert == AccessCode.ToString() && confirmCode)
		{
			OnAccessGranted.Invoke();
			LedRed.material = LedOff;
			LedGreen.material = LedGreenOn;
			confirmCode = false;
			enableInsert = false;
			numberInsert = "";
			m_accessGranted = true;
			StartCoroutine(WaitGranted());
		}
		else if (confirmCode)
		{
			OnAccessDenied.Invoke();
			confirmCode = false;
			enableInsert = false;
			m_accessGranted = false;
			numberInsert = "";
			StartCoroutine(WaitDenied());
		}
	}

	public void SetAccessGranted()
	{
		LedRed.material = LedOff;
		LedGreen.material = LedGreenOn;
		confirmCode = false;
		enableInsert = false;
		numberInsert = "";
		m_accessGranted = true;
	}

	private IEnumerator WaitGranted()
	{
		if ((bool)accessGranted)
		{
			AudioSource.PlayClipAtPoint(accessGranted, Camera.main.transform.position);
		}
		textRenderer.material.SetColor("_Color", Color.green);
		AccessCodeText.text = "OOOO";
		yield return new WaitForSeconds(1f);
		enableInsert = true;
	}

	private IEnumerator WaitDenied()
	{
		if ((bool)accessDenied)
		{
			AudioSource.PlayClipAtPoint(accessDenied, Camera.main.transform.position);
		}
		textRenderer.material.SetColor("_Color", Color.red);
		AccessCodeText.text = "XXXX";
		yield return new WaitForSeconds(1f);
		enableInsert = true;
	}
}
