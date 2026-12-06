using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
	private bool loading;

	public bool savePlayerPos;

	public bool deleteSaveFile;

	public bool deleteTempSaveFile;

	public float onDelay;

	private UIManager manager;

	private SaveSystemManager saveSystem;

	public UnityEvent OnLoad;

	private void Start()
	{
		manager = UIManager.Instance;
		saveSystem = SaveSystemManager.Instance;
	}

	public void LoadScene(string sceneName)
	{
		if (!loading)
		{
			StartCoroutine(InitiateSceneLoad(sceneName));
		}
	}

	public void LoadSavedScene(string defaultScene)
	{
		if (!loading)
		{
			if (ES3.KeyExists("SavedScene", saveSystem.CurrentFile))
			{
				StartCoroutine(InitiateSceneLoad(ES3.Load<string>("SavedScene", saveSystem.CurrentFile)));
			}
			else
			{
				StartCoroutine(InitiateSceneLoad(defaultScene));
			}
		}
	}

	private IEnumerator InitiateSceneLoad(string sceneName)
	{
		loading = true;
		if (manager != null)
		{
			manager.SceneLoading.gameObject.SetActive(value: true);
		}
		yield return 0;
		StartCoroutine(TempFileSaveDelay(sceneName));
	}

	private IEnumerator TempFileSaveDelay(string sceneName)
	{
		if (deleteSaveFile)
		{
			if (ES3.FileExists("TempSaveFile.es3"))
			{
				Debug.Log("temp file deleted");
				ES3.DeleteFile("TempSaveFile.es3");
			}
			if (ES3.FileExists("SaveFile.es3"))
			{
				Debug.Log("temp file deleted");
				ES3.DeleteFile("SaveFile.es3");
			}
		}
		if (deleteTempSaveFile && ES3.FileExists("TempSaveFile.es3"))
		{
			Debug.Log("temp file deleted");
			ES3.DeleteFile("TempSaveFile.es3");
		}
		OnLoad.Invoke();
		yield return 0;
		StartCoroutine(Delay(sceneName, onDelay));
	}

	private IEnumerator Delay(string sceneName, float delay)
	{
		if (savePlayerPos)
		{
			saveSystem.SavePlayer();
		}
		yield return new WaitForSeconds(delay);
		SceneManager.LoadScene(sceneName);
	}
}
