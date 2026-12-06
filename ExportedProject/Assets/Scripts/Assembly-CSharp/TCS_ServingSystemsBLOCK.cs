using System;
using UnityEngine;

public class TCS_ServingSystemsBLOCK : MonoBehaviour
{
	private TCS_ServingSystemsManager manager;

	private Collider col;

	private ItemRequired itemReq;

	private void Start()
	{
		itemReq = GetComponent<ItemRequired>();
		manager = TCS_ServingSystemsManager.Instance;
		col = base.gameObject.GetComponent<Collider>();
		TCS_ServingSystemsManager tCS_ServingSystemsManager = manager;
		tCS_ServingSystemsManager.startServe = (TCS_ServingSystemsManager.StartServe)Delegate.Combine(tCS_ServingSystemsManager.startServe, new TCS_ServingSystemsManager.StartServe(StartedServing));
		TCS_ServingSystemsManager tCS_ServingSystemsManager2 = manager;
		tCS_ServingSystemsManager2.endServe = (TCS_ServingSystemsManager.StartServe)Delegate.Combine(tCS_ServingSystemsManager2.endServe, new TCS_ServingSystemsManager.StartServe(EndedServing));
		col.enabled = false;
	}

	private void StartedServing()
	{
		col.enabled = true;
	}

	private void EndedServing()
	{
		col.enabled = false;
		if (!(itemReq != null))
		{
			return;
		}
		for (int i = 0; i < itemReq.itemRequired.Count; i++)
		{
			if (itemReq.itemRequired[i].repickItem != null)
			{
				UnityEngine.Object.Destroy(itemReq.itemRequired[i].repickItem.gameObject);
			}
		}
	}
}
