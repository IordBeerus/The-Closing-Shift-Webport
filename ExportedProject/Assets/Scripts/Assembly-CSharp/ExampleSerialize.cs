using ThunderWire.Configuration;
using UnityEngine;
using UnityEngine.UI;

public class ExampleSerialize : MonoBehaviour
{
	[Tooltip("Name of the config file")]
	public string ConfigName = "GameConfig";

	public bool showDebug;

	[Tooltip("Set this to true if you want use PlayerPrefs to save and load config path.")]
	public bool usePlayerPrefs;

	public InputField Section;

	public InputField Key;

	public InputField Value;

	private void Start()
	{
		string filename = PlayerPrefs.GetString("GameConfig");
		if (usePlayerPrefs)
		{
			ConfigManager.SetFilename(filename);
		}
		else
		{
			ConfigManager.SetFilename("Config");
		}
	}

	public void SerializeValue()
	{
		string text = Section.text;
		string text2 = Key.text;
		string text3 = Value.text;
		ConfigManager.Serialize(text, text2, text3);
	}

	public void DeserializeValue()
	{
		string text = Section.text;
		string text2 = Key.text;
		Value.text = ConfigManager.Deserialize(text, text2);
	}

	public void RemoveKey()
	{
		string text = Section.text;
		string text2 = Key.text;
		ConfigManager.RemoveSectionKey(text, text2);
	}

	public void RemoveSection()
	{
		ConfigManager.RemoveSection(Section.text);
	}

	public void RemoveFile()
	{
		ConfigManager.RemoveFile(FilePath.GameDataPath, ConfigName);
	}
}
