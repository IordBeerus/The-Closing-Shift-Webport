using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class ObjectiveManager : Singleton<ObjectiveManager>
{
	private HFPS_GameManager gameManager;

	[Header("Main")]
	public ObjectivesScriptable SceneObjectives;

	public List<ObjectiveModel> objectiveCache = new List<ObjectiveModel>();

	private List<ObjectiveModel> objectives = new List<ObjectiveModel>();

	[Header("UI")]
	public GameObject ObjectivesUI;

	public GameObject PushObjectivesUI;

	public GameObject ObjectivePrefab;

	public GameObject PushObjectivePrefab;

	[Header("Timing")]
	public float CompleteTime = 3f;

	[Header("Other")]
	public bool isUppercased;

	public string multipleObjectivesText;

	public AudioClip newObjective;

	public AudioClip completeObjective;

	[Range(0f, 1f)]
	public float volume;

	private AudioSource soundEffects;

	private bool objShown;

	private void Start()
	{
		foreach (ObjectivesScriptable.Objective objective in SceneObjectives.Objectives)
		{
			objectives.Add(new ObjectiveModel(objective.objectiveID, objective.completeCount, objective.objectiveText));
		}
		gameManager = GetComponent<HFPS_GameManager>();
		soundEffects = Singleton<ScriptManager>.Instance.SoundEffects;
		objShown = true;
	}

	private void Update()
	{
		if (objShown)
		{
			if (objectiveCache.Count > 0 && objectiveCache.Any((ObjectiveModel obj) => !obj.isCompleted))
			{
				ObjectivesUI.SetActive(value: true);
				{
					foreach (ObjectiveModel item in objectiveCache)
					{
						if (item.objective != null && item.objectiveText.Count((char ch) => ch == '{') > 1 && item.objectiveText.Count((char ch) => ch == '}') > 1)
						{
							item.objective.transform.GetChild(0).GetComponent<Text>().text = string.Format(item.objectiveText, item.completion, item.toComplete);
						}
					}
					return;
				}
			}
			ObjectivesUI.SetActive(value: false);
		}
		else
		{
			ObjectivesUI.SetActive(value: false);
		}
	}

	private void PlaySound(AudioClip audio)
	{
		if (audio != null)
		{
			soundEffects.clip = audio;
			soundEffects.volume = volume;
			soundEffects.Play();
		}
	}

	public void ShowObjectives(bool show)
	{
		objShown = show;
		ObjectivesUI.SetActive(show);
	}

	public void AddObjective(int objectiveID, float time, bool sound = true)
	{
		if (CheckObjective(objectiveID))
		{
			return;
		}
		ObjectiveModel objectiveModel = objectives.SingleOrDefault((ObjectiveModel o) => o.identifier == objectiveID);
		if (!objectiveModel.isCompleted)
		{
			GameObject gameObject = Object.Instantiate(ObjectivePrefab, ObjectivesUI.transform);
			gameObject.transform.GetChild(0).GetComponent<Text>().text = objectiveModel.objectiveText;
			objectiveModel.objective = gameObject;
			objectiveCache.Add(objectiveModel);
			string text = objectiveModel.objectiveText;
			if (text.Count((char ch) => ch == '{') > 1 && text.Count((char ch) => ch == '}') > 1)
			{
				text = string.Format(text, objectiveModel.completion, objectiveModel.toComplete);
			}
			PushObjectiveText(text, time, isUppercased);
			if (sound)
			{
				PlaySound(newObjective);
			}
		}
	}

	public void AddObjectives(int[] objectivesID, float time, bool sound = true)
	{
		int num = 0;
		ObjectiveModel objectiveModel = new ObjectiveModel();
		foreach (int obj in objectivesID)
		{
			if (!CheckObjective(obj))
			{
				objectiveModel = objectives.SingleOrDefault((ObjectiveModel o) => o.identifier == obj);
				if (!objectiveModel.isCompleted)
				{
					GameObject gameObject = Object.Instantiate(ObjectivePrefab, ObjectivesUI.transform);
					gameObject.transform.GetChild(0).GetComponent<Text>().text = objectiveModel.objectiveText;
					objectiveModel.objective = gameObject;
					objectiveCache.Add(objectiveModel);
					num++;
				}
			}
		}
		if (num != 0)
		{
			if (num > 1)
			{
				PushObjectiveText(multipleObjectivesText, time, isUppercased);
			}
			else
			{
				PushObjectiveText(objectiveModel.objectiveText, time, isUppercased);
			}
			if (sound)
			{
				PlaySound(newObjective);
			}
		}
	}

	public void AddObjectiveModel(ObjectiveModel model)
	{
		ObjectiveModel objModel = new ObjectiveModel(model.identifier, model.toComplete, model.isCompleted);
		ObjectiveModel objectiveModel = objectives.SingleOrDefault((ObjectiveModel o) => o.identifier == objModel.identifier);
		objModel.objectiveText = objectiveModel.objectiveText;
		objModel.toComplete = objectiveModel.toComplete;
		objModel.completion = objectiveModel.completion;
		if (!objModel.isCompleted)
		{
			GameObject gameObject = Object.Instantiate(ObjectivePrefab, ObjectivesUI.transform);
			gameObject.transform.GetChild(0).GetComponent<Text>().text = objModel.objectiveText;
			objModel.objective = gameObject;
			objectiveCache.Add(objModel);
		}
	}

	private void PushObjectiveText(string text, float time, bool upper = false)
	{
		Object.Instantiate(PushObjectivePrefab, PushObjectivesUI.transform).GetComponent<Notification>().SetMessage(text, time, null, upper);
	}

	public void CompleteObjective(int ID, bool sound = true)
	{
		foreach (ObjectiveModel item in objectiveCache)
		{
			if (item.identifier != ID)
			{
				continue;
			}
			item.completion++;
			if (item.completion >= item.toComplete)
			{
				item.isCompleted = true;
				Object.Destroy(item.objective);
				PushObjectiveText("Objective Updated", CompleteTime);
				if (sound)
				{
					PlaySound(completeObjective);
				}
			}
		}
	}

	public void PreCompleteObjective(int ID)
	{
		foreach (ObjectiveModel objective in objectives)
		{
			if (objective.identifier == ID)
			{
				objective.completion++;
				if (objective.completion >= objective.toComplete)
				{
					objective.isCompleted = true;
					PushObjectiveText("Objective Pre-Completed", CompleteTime);
					PlaySound(completeObjective);
				}
			}
		}
	}

	public bool CheckObjective(int ID)
	{
		foreach (ObjectiveModel item in objectiveCache)
		{
			if (item.identifier == ID && item.isCompleted)
			{
				return true;
			}
		}
		return false;
	}

	public bool ContainsObjective(int ID)
	{
		foreach (ObjectiveModel item in objectiveCache)
		{
			if (item.identifier == ID)
			{
				return true;
			}
		}
		return false;
	}

	public int[] ReturnNonExistObjectives(int[] Objectives)
	{
		return Objectives.Except(objectiveCache.Select((ObjectiveModel x) => x.identifier).ToArray()).ToArray();
	}
}
