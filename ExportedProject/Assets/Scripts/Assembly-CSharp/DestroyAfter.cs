using UnityEngine;

public class DestroyAfter : MonoBehaviour
{
	public float destroyAfter = 10f;

	private void Start()
	{
		Object.Destroy(base.gameObject, destroyAfter);
	}
}
