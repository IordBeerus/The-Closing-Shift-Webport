using UnityEngine;

public class ObjectiveModel
{
	public string objectiveText;

	public int identifier;

	public int toComplete;

	public int completion;

	public GameObject objective;

	public bool isCompleted;

	public ObjectiveModel(int id, int count, string text)
	{
		identifier = id;
		toComplete = count;
		objectiveText = text;
	}

	public ObjectiveModel(int id, int count, bool completed)
	{
		identifier = id;
		toComplete = count;
		isCompleted = completed;
		objectiveText = "";
	}

	public ObjectiveModel()
	{
	}
}
