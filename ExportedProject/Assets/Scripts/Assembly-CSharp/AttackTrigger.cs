using UnityEngine;

public class AttackTrigger : MonoBehaviour
{
	[HideInInspector]
	public bool PlayerInTrigger;

	[HideInInspector]
	public bool Enabled = true;

	private void Update()
	{
		if (!Enabled)
		{
			PlayerInTrigger = false;
		}
	}

	private void OnTriggerStay(Collider col)
	{
		if (col.tag == "Player" && Enabled)
		{
			PlayerInTrigger = true;
		}
	}

	private void OnTriggerExit(Collider col)
	{
		if (col.tag == "Player" && Enabled)
		{
			PlayerInTrigger = false;
		}
	}
}
