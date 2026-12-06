using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class Puzzle_SlotPlacement : MonoBehaviour
{
	public int reqItemCount;

	public UnityEvent OnAllPlaced;

	public UnityEvent OnMissing;

	[Header("Items to go in slot")]
	public AM_Item item1;

	public AM_Item item2;

	public AM_Item item3;

	[Header("Debug")]
	public List<string> placedItemsList;

	public bool OnMissingActivated;

	public bool Completed;

	private void Start()
	{
		SaveSystemManager instance = SaveSystemManager.Instance;
		instance.save = (SaveSystemManager.Save)Delegate.Combine(instance.save, new SaveSystemManager.Save(Save));
		Load();
	}

	private void Load()
	{
		if (ES3.KeyExists("Puzzle_SlotPlacement", SaveSystemManager.Instance.CurrentFile) && ES3.Load<bool>("Puzzle_SlotPlacement", SaveSystemManager.Instance.CurrentFile))
		{
			OnComplete();
		}
	}

	private void Save()
	{
		ES3.Save("Puzzle_SlotPlacement", Completed, SaveSystemManager.Instance.TempFile);
	}

	private void Update()
	{
		if (Completed && (!item3.isDropped || !item2.isDropped || !item1.isDropped))
		{
			OnMissing.Invoke();
			OnMissingActivated = true;
			Completed = false;
		}
	}

	public void PlaceSlot(AM_Item item)
	{
		if (!placedItemsList.Contains(item.name))
		{
			placedItemsList.Add(item.name);
		}
		if (placedItemsList.Count >= reqItemCount)
		{
			OnComplete();
		}
	}

	private void OnComplete()
	{
		OnAllPlaced.Invoke();
		OnMissingActivated = false;
		Completed = true;
	}
}
