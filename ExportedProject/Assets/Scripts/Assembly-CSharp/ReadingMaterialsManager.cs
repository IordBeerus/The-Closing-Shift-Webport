using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class ReadingMaterialsManager : MonoBehaviour
{
	public static ReadingMaterialsManager Instance;

	public CanvasGroup canvasGroup;

	public CanvasGroup multiplePagesControls;

	public Text PrevPageUI;

	public Text NextPageUI;

	public Text contentText;

	public AudioClip read;

	public UnityEvent OnReadAll;

	[Header("Debug")]
	public bool reading;

	public List<ReadingMaterials> readNum;

	public int curPageNum;

	public int maxPageNum;

	private Animator canvasAnim;

	private AudioSource readAS;

	private Coroutine readCo;

	private bool readOnce;

	private void Awake()
	{
		if (Instance == null)
		{
			Instance = this;
		}
		else
		{
			Object.Destroy(base.gameObject);
		}
	}

	private void Start()
	{
		canvasAnim = canvasGroup.GetComponent<Animator>();
		readAS = base.gameObject.AddComponent<AudioSource>();
		readAS.clip = read;
	}

	private void Update()
	{
		if (reading)
		{
			canvasAnim.Play("FadeIn");
			readOnce = true;
		}
		else if (readOnce)
		{
			canvasAnim.Play("FadeOut");
			if (readCo != null)
			{
				StopCoroutine(readCo);
				readCo = null;
			}
		}
		if (curPageNum == 0 && maxPageNum > 1)
		{
			PrevPageUI.gameObject.SetActive(value: false);
			NextPageUI.gameObject.SetActive(value: true);
		}
		else if (curPageNum > 0 && curPageNum != maxPageNum)
		{
			PrevPageUI.gameObject.SetActive(value: true);
			NextPageUI.gameObject.SetActive(value: true);
		}
		else if (curPageNum > 0 && curPageNum == maxPageNum)
		{
			PrevPageUI.gameObject.SetActive(value: true);
			NextPageUI.gameObject.SetActive(value: false);
		}
		else if (curPageNum == 0 && maxPageNum == 0)
		{
			PrevPageUI.gameObject.SetActive(value: false);
			NextPageUI.gameObject.SetActive(value: false);
		}
	}

	private IEnumerator FreezeTime()
	{
		yield return new WaitForSeconds(1f);
		Time.timeScale = 0f;
		readCo = null;
	}

	public void Read(ReadingMaterials mat)
	{
		if (readCo == null)
		{
			readCo = StartCoroutine(FreezeTime());
		}
		else
		{
			StopCoroutine(readCo);
			readCo = StartCoroutine(FreezeTime());
		}
		readAS.Play();
		if (!readNum.Contains(mat))
		{
			readNum.Add(mat);
			if (readNum.Count >= 10)
			{
				OnReadAll.Invoke();
			}
		}
	}
}
