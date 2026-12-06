using UnityEngine;

public class Pause : MonoBehaviour
{
	public bool paused;

	private void Update()
	{
		if (Input.GetKeyDown(KeyCode.Escape))
		{
			if (!paused)
			{
				Time.timeScale = 0f;
				paused = true;
				return;
			}
			Cursor.lockState = CursorLockMode.Locked;
			Cursor.visible = false;
			Time.timeScale = 1f;
			paused = false;
		}
	}
}
