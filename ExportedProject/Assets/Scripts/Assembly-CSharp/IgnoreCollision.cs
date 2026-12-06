using UnityEngine;

public class IgnoreCollision : MonoBehaviour
{
	public Collider targetCol;

	private void Start()
	{
		Debug.Log("ignore collision");
		Physics.IgnoreCollision(GetComponent<Collider>(), targetCol);
	}
}
