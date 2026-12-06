using System.IO;
using UnityEngine;

public class Screenshot : MonoBehaviour
{
	private const string path = "Assets/Screenshots/";

	public KeyCode screesnhotKey;

	private bool isTaken;

	private int count;

	private void Update()
	{
		if (Input.GetKeyDown(screesnhotKey) && !isTaken)
		{
			TakeScreenshot();
			isTaken = true;
		}
		else if (isTaken)
		{
			isTaken = false;
		}
	}

	private void TakeScreenshot()
	{
		if (!Directory.Exists("Assets/Screenshots/"))
		{
			Directory.CreateDirectory("Assets/Screenshots/");
		}
		string text = "Assets/Screenshots/Screenshot_" + count + ".png";
		ScreenCapture.CaptureScreenshot(text);
		Debug.Log("Captured: " + text);
		count++;
	}
}
