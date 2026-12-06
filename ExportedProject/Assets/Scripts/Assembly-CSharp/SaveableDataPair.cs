using System;
using UnityEngine;

[Serializable]
public class SaveableDataPair
{
	public enum DataBlockType
	{
		ISaveable = 0,
		Attribute = 1
	}

	public DataBlockType BlockType;

	public string BlockKey;

	public MonoBehaviour Instance;

	public string[] FieldData;

	public SaveableDataPair(DataBlockType type, string key, MonoBehaviour instance, string[] fileds)
	{
		BlockType = type;
		BlockKey = key;
		Instance = instance;
		FieldData = fileds;
	}
}
