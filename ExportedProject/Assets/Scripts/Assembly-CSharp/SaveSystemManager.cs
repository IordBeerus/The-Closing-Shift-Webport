using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SaveSystemManager : MonoBehaviour
{
	public delegate void Save();

	public static SaveSystemManager Instance;

	public Save save;

	public string TempFile = "TempSaveFile.es3";

	public string CurrentFile = "SaveFile.es3";

	[Space]
	public CanvasGroup savingUI;

	private PlayerController player;

	private HealthManager playerHealth;

	private Coroutine co;

	private void Awake()
	{
		Instance = this;
	}

	private void Start()
	{
		LoadPlayer();
		save = (Save)Delegate.Combine(save, new Save(SavePlayer));
		save = (Save)Delegate.Combine(save, new Save(SaveSceneName));
	}

	private void LoadPlayer()
	{
		player = Singleton<PlayerController>.Instance;
		playerHealth = HealthManager.Instance;
		if (!(player == null))
		{
			if (ES3.KeyExists(SceneManager.GetActiveScene().name + "PlayerPosition", TempFile))
			{
				player.transform.position = ES3.Load<Vector3>(SceneManager.GetActiveScene().name + "PlayerPosition", TempFile);
			}
			else if (ES3.KeyExists(SceneManager.GetActiveScene().name + "PlayerPosition", CurrentFile))
			{
				player.transform.position = ES3.Load<Vector3>(SceneManager.GetActiveScene().name + "PlayerPosition", CurrentFile);
			}
			if (ES3.KeyExists("PlayerHealth", TempFile))
			{
				playerHealth.Health = ES3.Load<float>("PlayerHealth", TempFile);
			}
			else if (ES3.KeyExists("PlayerHealth", CurrentFile))
			{
				playerHealth.Health = ES3.Load<float>("PlayerHealth", CurrentFile);
			}
		}
	}

	public void SavePlayer()
	{
		if (player == null)
		{
			player = Singleton<PlayerController>.Instance;
		}
		ES3.Save(SceneManager.GetActiveScene().name + "PlayerPosition", player.transform.position, TempFile);
		ES3.Save(SceneManager.GetActiveScene().name + "PlayerRotation", player.transform.rotation, TempFile);
		ES3.Save("PlayerHealth", playerHealth.Health, TempFile);
	}

	public void SaveSceneName()
	{
		ES3.Save("SavedScene", SceneManager.GetActiveScene().name, TempFile);
	}

	public void SaveAll()
	{
		if (co == null)
		{
			co = StartCoroutine(SaveGame());
		}
		StartCoroutine(ShowText());
	}

	public void SaveTemp()
	{
		if (save != null)
		{
			save();
		}
	}

	private IEnumerator SaveGame()
	{
		yield return new WaitForSeconds(0.1f);
		if (save != null)
		{
			save();
		}
		if (ES3.FileExists(CurrentFile))
		{
			ES3.DeleteFile(CurrentFile);
		}
		ES3.CopyFile(TempFile, CurrentFile);
		co = null;
	}

	private IEnumerator ShowText()
	{
		savingUI.gameObject.SetActive(value: true);
		yield return new WaitForSeconds(3f);
		savingUI.gameObject.SetActive(value: false);
	}
}
