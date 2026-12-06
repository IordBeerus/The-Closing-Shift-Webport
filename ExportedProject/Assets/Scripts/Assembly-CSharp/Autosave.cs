using System.Collections;
using UnityEngine;

public class Autosave : MonoBehaviour
{
	[SaveableField("")]
	[HideInInspector]
	public bool isSaved;

	private SaveGameHandler saveGame;

	private void Awake()
	{
		saveGame = Singleton<SaveGameHandler>.Instance;
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.tag == "Player" && !isSaved)
		{
			isSaved = true;
			StartCoroutine(Save());
		}
	}

	private IEnumerator Save()
	{
		yield return new WaitUntil(() => isSaved);
		saveGame.SaveGame(allData: true);
	}
}
