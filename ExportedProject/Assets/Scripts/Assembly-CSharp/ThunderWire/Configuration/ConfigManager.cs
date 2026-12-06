using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using ThunderWire.Helpers;
using UnityEngine;

namespace ThunderWire.Configuration
{
	public static class ConfigManager
	{
		private static string folderPath;

		private static string fullPath;

		private static bool enableDebug = false;

		private static bool pathSet = false;

		public static Dictionary<string, Dictionary<string, string>> ConfigDictionary = new Dictionary<string, Dictionary<string, string>>();

		public static List<string> ConfigKeysCache = new List<string>();

		public static void EnableDebugging(bool Enabled)
		{
			enableDebug = Enabled;
		}

		public static void SetFilename(string Filename)
		{
			if (!pathSet)
			{
				folderPath = GetFolderPath(FilePath.GameDataPath);
			}
			if (Filename.Contains('.'))
			{
				fullPath = folderPath + Filename;
			}
			else
			{
				fullPath = folderPath + Filename + ".cfg";
			}
			if (!Directory.Exists(folderPath))
			{
				Directory.CreateDirectory(folderPath);
			}
			ReadFromConfig();
		}

		public static void SetFilePath(FilePath Filepath)
		{
			folderPath = GetFolderPath(Filepath);
			pathSet = true;
		}

		public static async void Serialize(string Section, string Key, string Value)
		{
			UpdateDictionary(Section, Key, Value);
			await WriteConfig();
		}

		public static async void Serialize(string Section, Dictionary<string, string> keyValuePairs)
		{
			if (keyValuePairs.Count > 0)
			{
				foreach (KeyValuePair<string, string> keyValuePair in keyValuePairs)
				{
					UpdateDictionary(Section, keyValuePair.Key, keyValuePair.Value);
				}
				await WriteConfig();
			}
			else if (enableDebug)
			{
				Debug.Log("<color=yellow>Dictionary is Empty!</color>");
			}
		}

		public static void CreateSection(string Section)
		{
			ConfigDictionary.Add(Section, new Dictionary<string, string> { { " ", " " } });
		}

		public static string Deserialize(string Section, string Key)
		{
			if (ConfigDictionary.ContainsKey(Section))
			{
				if (ConfigDictionary[Section].ContainsKey(Key))
				{
					return ConfigDictionary[Section][Key];
				}
				if (enableDebug)
				{
					Debug.Log("<color=yellow>No key in this section found</color>");
				}
				return null;
			}
			if (enableDebug)
			{
				Debug.Log("<color=yellow>No section with this name found</color>");
			}
			return null;
		}

		public static T Deserialize<T>(string Section, string Key)
		{
			if (ConfigDictionary.ContainsKey(Section))
			{
				if (ConfigDictionary[Section].ContainsKey(Key))
				{
					return Parser.Convert<T>(ConfigDictionary[Section][Key]);
				}
				if (enableDebug)
				{
					Debug.Log("<color=yellow>No key in this section found</color>");
				}
				return default;
			}
			if (enableDebug)
			{
				Debug.Log("<color=yellow>No section with this name found</color>");
			}
			return default;
		}

		public static Dictionary<string, string> DeserializeSection(string Section)
		{
			if (ConfigDictionary.ContainsKey(Section))
			{
				return ConfigDictionary[Section];
			}
			if (enableDebug)
			{
				Debug.Log("<color=yellow>No section with this name found</color>");
			}
			return null;
		}

		public static bool ContainsSection(string Section)
		{
			return ConfigDictionary.ContainsKey(Section);
		}

		public static bool ContainsSectionKey(string Section, string Key)
		{
			if (ConfigDictionary.ContainsKey(Section))
			{
				return ConfigDictionary[Section].ContainsKey(Key);
			}
			return false;
		}

		public static void RemoveSectionKey(string Section, string Key)
		{
			if (ConfigDictionary[Section].ContainsKey(Key))
			{
				Debug.Log(ConfigDictionary[Section].Count);
				if (ConfigDictionary[Section].Count == 1)
				{
					ConfigDictionary.Remove(Section);
					ReplaceValues();
				}
				else
				{
					ConfigDictionary[Section].Remove(Key);
					ReplaceValues();
				}
			}
		}

		public static void RemoveSection(string Section)
		{
			if (ConfigDictionary.ContainsKey(Section))
			{
				ConfigDictionary.Remove(Section);
				ReplaceValues();
			}
		}

		public static int GetSectionKeys(string Section)
		{
			return ConfigDictionary[Section].Count;
		}

		public static bool ExistFile(string file)
		{
			if (enableDebug)
			{
				string text = "";
				text = ((!File.Exists(folderPath + CheckExtension(file))) ? "red" : "green");
				Debug.Log("<color=" + text + ">" + folderPath + CheckExtension(file) + "</color> ");
			}
			return File.Exists(folderPath + CheckExtension(file));
		}

		public static bool ExistFileWithPath(string path, string file)
		{
			return File.Exists(path + CheckExtension(file));
		}

		public static void RemoveFile(FilePath filePath, string file)
		{
			string text = GetFolderPath(filePath) + file + ".cfg";
			if (File.Exists(text))
			{
				File.Delete(text);
				if (enableDebug)
				{
					Debug.Log("<color=red>Config File Removed:</color> " + text);
				}
			}
			else if (enableDebug)
			{
				Debug.Log("<color=yellow>Config File Not Found:</color> " + text);
			}
		}

		public static void DuplicateFile(FilePath filePath, string file, string duplicate)
		{
			string text = GetFolderPath(filePath) + CheckExtension(file);
			if (File.Exists(text))
			{
				File.Copy(text, GetFolderPath(filePath) + duplicate + ".cfg");
			}
			else if (enableDebug)
			{
				Debug.Log("<color=yellow>Config File Not Found:</color> " + text);
			}
		}

		public static string GetFolderPath(FilePath Filepath)
		{
			if (Filepath == FilePath.GameDataPath)
			{
				return Application.dataPath + "/Data/";
			}
			return Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + Application.productName + "/";
		}

		public static string GetFilepathRoot(FilePath Filepath)
		{
			if (Filepath == FilePath.GameDataPath)
			{
				return Application.dataPath;
			}
			return Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
		}

		public static string GetFileAndPath(FilePath filePath, string file)
		{
			return GetFolderPath(filePath) + CheckExtension(file);
		}

		public static string GetFileAndPathFolder(FilePath filePath, string folder, string file)
		{
			return GetFilepathRoot(filePath) + "/" + folder + "/" + CheckExtension(file);
		}

		private static string CheckExtension(string file)
		{
			if (file.Contains('.'))
			{
				return file;
			}
			return file + ".cfg";
		}

		private static void ReplaceValues()
		{
			using StreamWriter streamWriter = new StreamWriter(fullPath);
			foreach (KeyValuePair<string, Dictionary<string, string>> item in ConfigDictionary)
			{
				streamWriter.WriteLine("[" + item.Key + "]");
				foreach (KeyValuePair<string, string> item2 in item.Value)
				{
					string text = item2.Key.ToString();
					string text2 = item2.Value.ToString();
					streamWriter.WriteLine(text + " \"" + text2 + "\"");
				}
			}
		}

		private static void ReadFromConfig()
		{
			if (!File.Exists(fullPath) || string.IsNullOrEmpty(fullPath))
			{
				return;
			}
			using StreamReader streamReader = new StreamReader(fullPath);
			string text = "";
			string text2 = "";
			string text3 = "";
			while (streamReader.Peek() != -1)
			{
				string text4 = streamReader.ReadLine();
				if (!string.IsNullOrEmpty(text4))
				{
					text4.Trim();
					if (text4.StartsWith("[") && text4.EndsWith("]"))
					{
						text = text4.Substring(1, text4.Length - 2);
						text2 = "";
						text3 = "";
					}
					else
					{
						string[] array = text4.Split('"');
						text2 = array[0].Trim();
						text3 = array[1].Trim();
					}
					if (!(text == "") && !(text2 == "") && !(text3 == ""))
					{
						UpdateDictionary(text, text2, text3);
						ConfigKeysCache.Add(text2);
					}
				}
			}
		}

		private static void UpdateDictionary(string Section, string Key, string Value)
		{
			if (ConfigDictionary.ContainsKey(Section))
			{
				if (ConfigDictionary[Section].Count > 0 && ConfigDictionary[Section].ContainsKey(Key))
				{
					ConfigDictionary[Section][Key] = Value;
				}
				else
				{
					ConfigDictionary[Section].Add(Key, Value);
				}
			}
			else
			{
				Dictionary<string, string> value = new Dictionary<string, string> { { Key, Value } };
				ConfigDictionary.Add(Section, value);
			}
		}

		private static async Task WriteConfig()
		{
			bool divideSections = false;
			if (File.Exists(fullPath))
			{
				using StreamReader streamReader = new StreamReader(fullPath);
				string text = streamReader.ReadLine();
				if (!string.IsNullOrEmpty(text) || text == " ")
				{
					divideSections = true;
				}
			}
			using StreamWriter sw = new StreamWriter(fullPath);
			foreach (KeyValuePair<string, Dictionary<string, string>> Section in ConfigDictionary)
			{
				string section = Section.Key.ToString();
				if (divideSections)
				{
					await sw.WriteLineAsync("");
				}
				else
				{
					divideSections = true;
				}
				await sw.WriteLineAsync("[" + section + "]");
				foreach (KeyValuePair<string, string> item in Section.Value)
				{
					string text2 = item.Key.ToString();
					string text3 = item.Value.ToString();
					text3 = text3.Replace(Environment.NewLine, " ");
					text3 = text3.Replace("\r\n", " ");
					await sw.WriteLineAsync(text2 + " \"" + text3 + "\"");
				}
			}
		}
	}
}
