using UnityEngine;

public class PatronCard : MonoBehaviour
{
	public bool picked;

	public Quaternion RotOffset;

	private PatronCardManager manager;

	private AudioSource AS;

	private void Start()
	{
		manager = PatronCardManager.Instance;
		AS = GetComponent<AudioSource>();
		Load();
	}

	private void Load()
	{
		if (ES3.KeyExists(base.gameObject.name + "Collected", SaveSystemManager.Instance.TempFile))
		{
			base.gameObject.SetActive(value: false);
		}
		else if (ES3.KeyExists(base.gameObject.name + "Collected", SaveSystemManager.Instance.CurrentFile))
		{
			base.gameObject.SetActive(value: false);
		}
	}

	private void Update()
	{
		if (InteractManager.InteractingObject == base.gameObject && Input.GetKeyDown(InteractManager.interactKey) && !picked)
		{
			PickUpCard();
		}
	}

	private void PickUpCard()
	{
		picked = true;
		base.gameObject.layer = LayerMask.NameToLayer("UI");
		manager.PickedCard(base.transform);
		if (AS != null)
		{
			AS.Stop();
		}
	}
}
