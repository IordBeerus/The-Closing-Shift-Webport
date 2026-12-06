using UnityEngine;

public class TriggerObjective : MonoBehaviour, IItemEvent
{
	public enum TriggerType
	{
		NewObjective = 0,
		Complete = 1,
		CompleteAndNew = 2
	}

	private ObjectiveManager objectiveManager;

	public TriggerType triggerType;

	public int objective;

	public int[] objectivesID;

	public float showTime;

	[Tooltip("Allow Objective Pre-Completion")]
	public bool preComplete;

	[Tooltip("Add new objective only when parent objective is active.")]
	public bool newWhenContains;

	[HideInInspector]
	[SaveableField("")]
	public bool isTriggered;

	private bool isInteractive;

	private void Awake()
	{
		objectiveManager = Singleton<ObjectiveManager>.Instance;
	}

	private void Start()
	{
		if ((bool)GetComponent<InteractiveItem>())
		{
			isInteractive = true;
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player") && !isTriggered && !isInteractive)
		{
			ObjectiveTrigger();
		}
	}

	public void UseObject()
	{
		if (!isTriggered && !isInteractive)
		{
			ObjectiveTrigger();
		}
	}

	public void DoEvent()
	{
		ObjectiveTrigger();
	}

	public void ObjectiveTrigger()
	{
		if (triggerType == TriggerType.NewObjective)
		{
			if (objectivesID.Length > 1)
			{
				int[] array = objectiveManager.ReturnNonExistObjectives(objectivesID);
				if (array.Length > 1)
				{
					objectiveManager.AddObjectives(array, showTime);
				}
				else if (array.Length == 1)
				{
					objectiveManager.AddObjective(array[0], showTime);
				}
			}
			else if (!objectiveManager.ContainsObjective(objectivesID[0]))
			{
				objectiveManager.AddObjective(objectivesID[0], showTime);
			}
			isTriggered = true;
		}
		else if (triggerType == TriggerType.Complete)
		{
			if (objectiveManager.ContainsObjective(objective))
			{
				objectiveManager.CompleteObjective(objective);
				isTriggered = true;
			}
			else if (preComplete)
			{
				objectiveManager.PreCompleteObjective(objective);
				isTriggered = true;
			}
		}
		else
		{
			if (triggerType != TriggerType.CompleteAndNew)
			{
				return;
			}
			bool flag = !newWhenContains;
			if (objectiveManager.ContainsObjective(objective))
			{
				objectiveManager.CompleteObjective(objective);
				flag = true;
				isTriggered = true;
			}
			else if (preComplete)
			{
				objectiveManager.PreCompleteObjective(objective);
				flag = true;
				isTriggered = true;
			}
			if (flag)
			{
				if (objectivesID.Length > 1)
				{
					objectiveManager.AddObjectives(objectivesID, showTime, sound: false);
				}
				else
				{
					objectiveManager.AddObjective(objectivesID[0], showTime, sound: false);
				}
			}
		}
	}
}
