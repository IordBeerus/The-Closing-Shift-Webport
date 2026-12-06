using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class PatronCardManager : MonoBehaviour
{
	public static PatronCardManager Instance;

	public UnityEvent OnCollectAll;

	public int TotalCardNum = 43;

	public Transform RotPos;

	[Header("Debug")]
	public int pickedNum;

	private bool cardPicked;

	private void Awake()
	{
		Instance = this;
	}

	private void Update()
	{
		if (cardPicked)
		{
			RotPos.localEulerAngles = Vector3.up * 180f;
		}
	}

	private IEnumerator Duration(GameObject card)
	{
		cardPicked = true;
		GetComponent<AudioSource>().Play();
		yield return new WaitForSeconds(1f);
		cardPicked = false;
		RotPos.localRotation = Quaternion.identity;
		card.transform.localRotation = card.GetComponent<PatronCard>().RotOffset;
		yield return new WaitForSeconds(3f);
		card.gameObject.GetComponent<PatronCard>().picked = true;
		card.SetActive(value: false);
	}

	public void PickedCard(Transform card)
	{
		card.SetParent(RotPos);
		card.localPosition = Vector3.zero;
		card.localRotation = card.GetComponent<PatronCard>().RotOffset;
		StartCoroutine(Duration(card.gameObject));
		DisableCardInList(card.GetComponent<PatronCard>());
	}

	private void DisableCardInList(PatronCard card)
	{
		if (ES3.KeyExists("PatronCollectedNum", SaveSystemManager.Instance.TempFile))
		{
			pickedNum = ES3.Load<int>("PatronCollectedNum", SaveSystemManager.Instance.TempFile);
		}
		else if (ES3.KeyExists("PatronCollectedNum", SaveSystemManager.Instance.CurrentFile))
		{
			pickedNum = ES3.Load<int>("PatronCollectedNum", SaveSystemManager.Instance.CurrentFile);
		}
		pickedNum++;
		if (pickedNum == TotalCardNum)
		{
			OnCollectAll.Invoke();
		}
		ES3.Save("PatronCollectedNum", pickedNum, SaveSystemManager.Instance.TempFile);
		ES3.Save(card.name + "Collected", value: true, SaveSystemManager.Instance.TempFile);
	}
}
