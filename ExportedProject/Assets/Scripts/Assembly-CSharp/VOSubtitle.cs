using System.Collections;
using System.Collections.Generic;
using I2.Loc;
using UnityEngine;
using UnityEngine.Events;

public class VOSubtitle : MonoBehaviour
{
	public AudioSource playerAS;

	public bool skippable;

	public bool repeatable;

	public bool locFromThisGO = true;

	public UnityEvent OnStart;

	public UnityEvent OnFinish;

	public List<Line> Lines;

	public List<AudioClip> LineClips;

	[Header("Debug")]
	public bool activated;

	public bool showing;

	public bool localized;

	public int currentLine;

	private UIManager manager;

	private InputController input;

	private Coroutine lineCo;

	private bool shownOnce;

	public Localize localizeGO;

	private void Start()
	{
		manager = UIManager.Instance;
		input = Singleton<InputController>.Instance;
		SetUpLines();
	}

	private void SetUpLines()
	{
		if (locFromThisGO)
		{
			localizeGO = GetComponent<Localize>();
		}
		if (!(localizeGO == null) && !localized)
		{
			localized = true;
			string[] array = localizeGO.mTranslation.Split('\n');
			for (int i = 0; i < array.Length; i++)
			{
				Lines[i].line = array[i];
			}
		}
	}

	private void Update()
	{
		if (showing)
		{
			if (skippable)
			{
				shownOnce = true;
				manager.VOSubtitle.transform.GetChild(0).gameObject.SetActive(value: true);
				if (Input.GetKeyDown(input.GetInput("Right click")))
				{
					SkipALine();
				}
			}
			else
			{
				manager.VOSubtitle.transform.GetChild(0).gameObject.SetActive(value: false);
			}
		}
		else if (shownOnce)
		{
			shownOnce = false;
			manager.VOSubtitle.transform.GetChild(0).gameObject.SetActive(value: false);
		}
	}

	public void SkipALine()
	{
		Debug.Log("skip a line");
		if (lineCo != null)
		{
			StopCoroutine(lineCo);
			lineCo = null;
		}
		currentLine++;
		if (currentLine != Lines.Count)
		{
			lineCo = StartCoroutine(LineTimer());
		}
		else
		{
			StartCoroutine(FinalLine());
		}
	}

	public void Activate()
	{
		if (!activated)
		{
			if (!repeatable)
			{
				activated = true;
			}
			showing = true;
			OnStart.Invoke();
			lineCo = StartCoroutine(LineTimer());
		}
	}

	private IEnumerator LineTimer()
	{
		yield return new WaitForSeconds(Lines[currentLine].breakDur);
		playerAS.clip = LineClips[currentLine];
		playerAS.Play();
		manager.VOSubtitle.text = Lines[currentLine].line;
		yield return new WaitForSeconds(LineClips[currentLine].length);
		currentLine++;
		if (currentLine != Lines.Count)
		{
			lineCo = StartCoroutine(LineTimer());
		}
		else
		{
			StartCoroutine(FinalLine());
		}
	}

	private IEnumerator FinalLine()
	{
		OnFinish.Invoke();
		showing = false;
		yield return new WaitForSeconds(3f);
		manager.VOSubtitle.text = "";
	}
}
