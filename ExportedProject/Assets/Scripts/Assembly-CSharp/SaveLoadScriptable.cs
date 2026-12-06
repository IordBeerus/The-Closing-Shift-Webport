using System;
using ThunderWire.JsonManager;
using UnityEngine;

[Serializable]
public class SaveLoadScriptable : ScriptableObject
{
	public bool enableEncryption;

	public FilePath filePath;

	public string cipherKey;
}
