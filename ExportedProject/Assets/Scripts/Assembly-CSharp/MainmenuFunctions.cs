using UnityEngine;
using UnityEngine.Events;

public class MainmenuFunctions : MonoBehaviour
{
	public GameObject areYouSure;

	public GameObject continueButton;

	public UnityEvent FirstNewGame;

	private void Start()
	{
		if (ES3.FileExists("SaveFile.es3"))
		{
			continueButton.gameObject.SetActive(value: true);
		}
		else
		{
			continueButton.gameObject.SetActive(value: false);
		}
	}

	public void NewGame()
	{
		if (ES3.FileExists("SaveFile.es3"))
		{
			areYouSure.SetActive(value: true);
		}
		else
		{
			FirstNewGame.Invoke();
		}
	}

	public void AreYouSureYes()
	{
		ES3.DeleteFile("SaveFile.es3");
		ES3.DeleteFile("TempSaveFile.es3");
	}

	public void ContinueGame()
	{
		ES3.CopyFile("SaveFile.es3", "TempSaveFile.es3");
	}
}
