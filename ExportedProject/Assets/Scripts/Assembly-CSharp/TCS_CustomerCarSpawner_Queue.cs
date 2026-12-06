using System.Collections.Generic;
using UnityEngine;

public class TCS_CustomerCarSpawner_Queue : MonoBehaviour
{
	public bool onStart = true;

	public List<TCS_Customer_Queue> customerQueue;

	private TCS_CustomerCarSpawner master;

	private void Start()
	{
		master = TCS_CustomerCarSpawner.Instance;
		if (onStart)
		{
			QueueUp();
		}
	}

	public void QueueUp()
	{
		master.NewQueue(customerQueue);
	}
}
