using UnityEngine;

public class PatronCardPickUpLight : MonoBehaviour
{
	public Light lite;

	private void Update()
	{
		if (base.transform.childCount > 1)
		{
			lite.enabled = true;
		}
		else
		{
			lite.enabled = false;
		}
	}
}
