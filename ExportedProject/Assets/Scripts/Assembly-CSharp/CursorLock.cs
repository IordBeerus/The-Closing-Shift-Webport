using UnityEngine;

public class CursorLock : MonoBehaviour
{
	private bool locked;

	private void Update()
	{
		if (!locked)
		{
			Cursor.lockState = CursorLockMode.Locked;
			Cursor.visible = false;
			Time.timeScale = 1f;
			locked = true;
		}
	}
}
