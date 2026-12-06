using System;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
public class InputMap
{
	public string Input;

	public KeyCode Key;

	public Button InputButton;

	public InputMap(string input, KeyCode key, Button btn)
	{
		Input = input;
		Key = key;
		InputButton = btn;
	}
}
