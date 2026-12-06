using UnityEngine;

public class DeletePlayerPref : MonoBehaviour
{
	private void OnGUI()
	{
		if (GUI.Button(new Rect(100f, 200f, 200f, 60f), "Delete"))
		{
			PlayerPrefs.DeleteAll();
		}
	}
}
