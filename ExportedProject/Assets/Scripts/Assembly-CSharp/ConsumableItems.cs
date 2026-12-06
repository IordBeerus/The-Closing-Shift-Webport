using UnityEngine;
using UnityEngine.Events;

public class ConsumableItems : MonoBehaviour
{
	public bool spawnable = true;

	public UnityEvent OnPickup;

	public AudioClip sfx;

	private BatteryBar batteryBar;

	private InteractManager intManager;

	private bool addedToList;

	private void Load()
	{
		base.gameObject.SetActive(ES3.Load(base.transform.name + "Consumable", defaultValue: true));
	}

	private void Save()
	{
		ES3.Save(base.transform.name + "Consumable", base.gameObject.activeSelf, SaveSystemManager.Instance.TempFile);
	}

	private void Start()
	{
		intManager = InteractManager.Instance;
		batteryBar = BatteryBar.Instance;
		if (!addedToList)
		{
			SetLayerRecursively(base.gameObject, LayerMask.NameToLayer("Item"));
			if (base.gameObject.layer == -1)
			{
				Debug.LogError("item layer doesn't exist!");
			}
		}
		Load();
	}

	public void SetLayerRecursively(GameObject go, int layerNumber)
	{
		go.layer = layerNumber;
		Transform[] componentsInChildren = go.GetComponentsInChildren<Transform>(includeInactive: true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].gameObject.layer = layerNumber;
		}
	}

	private void Update()
	{
		if (InteractManager.InteractingObject == base.gameObject && Input.GetKeyDown(InteractManager.interactKey))
		{
			if (batteryBar.batteryNum < 5)
			{
				OnPickup.Invoke();
				base.gameObject.SetActive(value: false);
				Save();
				AudioSource.PlayClipAtPoint(sfx, base.transform.position);
			}
			else
			{
				Debug.Log("Can't carry anymore batteries!");
			}
		}
	}
}
