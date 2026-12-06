using System.Collections.Generic;
using System.IO;
using ThunderWire.JsonManager;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LoadManager : MonoBehaviour
{
	public SaveLoadScriptable SaveLoadSettings;

	[Space(10f)]
	public GameObject SavedGamePrefab;

	public Transform SavedGameContent;

	public Text EmptyText;

	public Button loadButton;

	public Button deleteButton;

	private string filepath;

	private FileInfo[] fi;

	private DirectoryInfo di;

	private List<GameObject> saveCache = new List<GameObject>();

	private GameObject save;

	private void Start()
	{
		JsonManager.Settings(SaveLoadSettings);
		Time.timeScale = 1f;
		LoadSaves();
		loadButton.onClick.AddListener(Load);
		deleteButton.onClick.AddListener(Delete);
	}

	private void LoadSaves()
	{
		filepath = JsonManager.GetCurrentPath();
		if (!Directory.Exists(filepath))
		{
			return;
		}
		di = new DirectoryInfo(filepath);
		fi = di.GetFiles("Save?.sav");
		if (fi.Length != 0)
		{
			EmptyText.gameObject.SetActive(value: false);
			for (int i = 0; i < fi.Length; i++)
			{
				JsonManager.DeserializeData(fi[i].Name);
				GameObject gameObject = Object.Instantiate(SavedGamePrefab);
				gameObject.transform.SetParent(SavedGameContent);
				gameObject.transform.localScale = new Vector3(1f, 1f, 1f);
				gameObject.transform.SetSiblingIndex(0);
				string sceneName = (string)JsonManager.Json()["scene"];
				string dateTime = (string)JsonManager.Json()["dateTime"];
				gameObject.GetComponent<SavedGame>().SetSavedGame(fi[i].Name, sceneName, dateTime);
				saveCache.Add(gameObject);
			}
		}
		else
		{
			EmptyText.gameObject.SetActive(value: true);
		}
	}

	public void Delete()
	{
		File.Delete(filepath + save.GetComponent<SavedGame>().save);
		foreach (Transform item in SavedGameContent)
		{
			Object.Destroy(item.gameObject);
		}
		saveCache.Clear();
		LoadSaves();
	}

	public void Load()
	{
		PlayerPrefs.SetInt("LoadGame", 1);
		PlayerPrefs.SetString("LoadSaveName", save.GetComponent<SavedGame>().save);
		PlayerPrefs.SetString("LevelToLoad", save.GetComponent<SavedGame>().scene);
		SceneManager.LoadScene(1);
	}

	public void NewGame(string Scene)
	{
		PlayerPrefs.SetInt("LoadGame", 0);
		PlayerPrefs.SetString("LevelToLoad", Scene);
		SceneManager.LoadScene(1);
	}

	private void Update()
	{
		if (save != null)
		{
			loadButton.interactable = true;
			deleteButton.interactable = true;
		}
		else
		{
			loadButton.interactable = false;
			deleteButton.interactable = false;
		}
		if ((bool)EventSystem.current.currentSelectedGameObject)
		{
			GameObject currentSelectedGameObject = EventSystem.current.currentSelectedGameObject;
			if (saveCache.Contains(currentSelectedGameObject))
			{
				SelectSave(currentSelectedGameObject);
			}
		}
		else
		{
			Deselect();
		}
	}

	private void SelectSave(GameObject SaveObject)
	{
		save = saveCache[saveCache.IndexOf(SaveObject)];
	}

	public void Deselect()
	{
		save = null;
	}

	public void Quit()
	{
		Application.Quit();
	}
}
