using System;
using System.Collections.Generic;
using UnityEngine;

public class ObjectivesScriptable : ScriptableObject
{
	[Serializable]
	public class Objective
	{
		public string shortName;

		[Multiline]
		public string objectiveText;

		public int completeCount;

		[ReadOnly]
		public int objectiveID;
	}

	public List<Objective> Objectives = new List<Objective>();

	public void Reseed()
	{
		foreach (Objective objective in Objectives)
		{
			objective.objectiveID = Objectives.IndexOf(objective);
		}
	}
}
