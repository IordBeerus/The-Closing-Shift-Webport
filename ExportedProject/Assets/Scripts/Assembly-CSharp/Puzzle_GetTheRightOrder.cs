using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class Puzzle_GetTheRightOrder : MonoBehaviour
{
	public List<int> correctOrder;

	[Header("Events")]
	public UnityEvent OnWrong;

	public UnityEvent OnCorrect;

	[Header("Debug")]
	private int correctCounter;

	private int currentNum;

	private bool completed;

	private void Load()
	{
		SaveSystemManager instance = SaveSystemManager.Instance;
		instance.save = (SaveSystemManager.Save)Delegate.Combine(instance.save, new SaveSystemManager.Save(Save));
		completed = ES3.Load(base.transform.name + "puzzleorder", SaveSystemManager.Instance.CurrentFile, defaultValue: false);
		if (completed)
		{
			OnCorrect.Invoke();
		}
	}

	private void Save()
	{
		ES3.Save(base.transform.name + "puzzleorder", completed, SaveSystemManager.Instance.TempFile);
	}

	private void Start()
	{
		Load();
	}

	public void Enter(int num)
	{
		if (completed)
		{
			return;
		}
		if (correctOrder[currentNum] == num)
		{
			correctCounter++;
		}
		currentNum++;
		if (currentNum >= correctOrder.Count)
		{
			if (correctCounter >= correctOrder.Count)
			{
				OnCorrect.Invoke();
				completed = true;
			}
			else
			{
				OnWrong.Invoke();
				currentNum = 0;
				correctCounter = 0;
			}
		}
	}
}
