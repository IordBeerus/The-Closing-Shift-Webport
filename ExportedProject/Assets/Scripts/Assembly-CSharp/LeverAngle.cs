using System.Collections.Generic;
using UnityEngine;

public class LeverAngle : MonoBehaviour
{
	public List<GameObject> IgnoreColliders = new List<GameObject>();

	public bool DebugEulerAngle;

	public float angleStop;

	public GameObject SwitcherInteract;

	[HideInInspector]
	public bool hold;

	private void Start()
	{
		for (int i = 0; i < IgnoreColliders.Count; i++)
		{
			Physics.IgnoreCollision(GetComponent<Collider>(), IgnoreColliders[i].GetComponent<Collider>());
		}
	}

	private void Update()
	{
		if (DebugEulerAngle)
		{
			Debug.Log(base.gameObject.transform.eulerAngles.x);
		}
		if (hold)
		{
			base.gameObject.GetComponent<Rigidbody>().isKinematic = true;
		}
		else
		{
			base.gameObject.GetComponent<Rigidbody>().isKinematic = false;
		}
	}
}
