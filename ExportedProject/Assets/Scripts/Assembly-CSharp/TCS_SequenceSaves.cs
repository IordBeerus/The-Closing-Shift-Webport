using System.Collections.Generic;
using UnityEngine;

public class TCS_SequenceSaves : MonoBehaviour
{
	private string currentSequence;

	public List<Sequence> sequences = new List<Sequence>();

	public static TCS_SequenceSaves Instance;

	private void Awake()
	{
		Instance = this;
		if (!ES3.KeyExists("SequenceNum"))
		{
			return;
		}
		currentSequence = ES3.Load<string>("SequenceNum");
		for (int i = 0; i < sequences.Count; i++)
		{
			if (sequences[i].sequence.name == currentSequence)
			{
				sequences[i].sequence.SetActive(value: true);
				sequences[i].sequenceEvent?.Invoke();
			}
			else
			{
				sequences[i].sequence.SetActive(value: false);
			}
		}
	}

	public void SaveSequence(string sequenceName)
	{
		currentSequence = sequenceName;
		ES3.Save("SequenceNum", currentSequence);
		for (int i = 0; i < sequences.Count; i++)
		{
			if (sequences[i].sequence.name == sequenceName)
			{
				sequences[i].sequence.SetActive(value: true);
				sequences[i].sequenceEvent?.Invoke();
			}
			else
			{
				sequences[i].sequence.SetActive(value: false);
			}
		}
	}
}
