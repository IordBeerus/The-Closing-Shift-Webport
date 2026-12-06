using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEngine;

namespace ThunderWire.JsonManager
{
	public static class JsonManager
	{
		private static string folderPath;

		private static string fullPath;

		private static bool enableDebug = false;

		private static bool enableEncryption = false;

		private static bool pathSet = false;

		private static Dictionary<string, object> DimensionalArray = new Dictionary<string, object>();

		private static string jsonString = "";

		private static string cipherKey = "";

		public static void Settings(SaveLoadScriptable settings, bool debug = false)
		{
			cipherKey = settings.cipherKey;
			enableEncryption = settings.enableEncryption;
			folderPath = GetFilePath(settings.filePath);
			enableDebug = debug;
			pathSet = true;
		}

		private static string CheckFilename(string filename)
		{
			if (filename.Contains('.'))
			{
				return folderPath + filename;
			}
			return folderPath + filename + ".sav";
		}

		public static string GetFilePath(FilePath Filepath)
		{
			return Filepath switch
			{
				FilePath.GameSavesPath => Application.dataPath + "/Data/SavedGame/", 
				FilePath.GameDataPath => Application.dataPath + "/Data/", 
				FilePath.DocumentsPath => Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + Application.productName + "/SavedGame/", 
				_ => null, 
			};
		}

		public static string GetCurrentPath()
		{
			return folderPath;
		}

		public static void ClearArray()
		{
			DimensionalArray.Clear();
			jsonString = "";
		}

		public static void AddPair(string Key, object Value)
		{
			DimensionalArray.Add(Key, Value);
		}

		public static string JsonOut()
		{
			return jsonString;
		}

		public static JObject Json()
		{
			return JObject.Parse(jsonString);
		}

		public static JObject Json(string Json)
		{
			return JObject.Parse(Json);
		}

		public static T Json<T>()
		{
			return JsonConvert.DeserializeObject<T>(jsonString);
		}

		public static T Json<T>(string json)
		{
			return JsonConvert.DeserializeObject<T>(json);
		}

		public static bool HasKey(string key)
		{
			return JObject.Parse(jsonString)[key].HasValues;
		}

		public static async Task SerializeJsonDataAsync(Stream stream, bool isHidden = false)
		{
			string text = JsonConvert.SerializeObject(DimensionalArray, Formatting.Indented, new JsonSerializerSettings
			{
				ReferenceLoopHandling = ReferenceLoopHandling.Ignore
			});
			using (StreamWriter sw = new StreamWriter(stream))
			{
				if (!enableEncryption)
				{
					await sw.WriteAsync(text);
				}
				else
				{
					string value = EncryptData(text);
					await sw.WriteAsync(value);
				}
			}
			if (isHidden && File.Exists(fullPath))
			{
				new FileInfo(fullPath).Attributes = FileAttributes.Hidden;
			}
			if (enableDebug)
			{
				Debug.Log("<color=green>[JsonManager] Data Serialized: </color> " + ((FileStream)stream).Name);
			}
		}

		public static void SerializeJsonData(string filename, bool isHidden = false)
		{
			string text = JsonConvert.SerializeObject(DimensionalArray, Formatting.Indented, new JsonSerializerSettings
			{
				ReferenceLoopHandling = ReferenceLoopHandling.Ignore
			});
			if (!pathSet)
			{
				folderPath = GetFilePath(FilePath.GameSavesPath);
			}
			if (!Directory.Exists(folderPath))
			{
				Directory.CreateDirectory(folderPath);
			}
			if (filename.Contains('.'))
			{
				fullPath = folderPath + filename;
			}
			else
			{
				fullPath = folderPath + filename + ".sav";
			}
			using (StreamWriter streamWriter = new StreamWriter(fullPath))
			{
				if (!enableEncryption)
				{
					streamWriter.Write(text);
				}
				else
				{
					string value = EncryptData(text);
					streamWriter.Write(value);
				}
			}
			if (isHidden && File.Exists(fullPath))
			{
				new FileInfo(fullPath).Attributes = FileAttributes.Hidden;
			}
			if (enableDebug)
			{
				Debug.Log("<color=green>Game Saved: </color> " + fullPath);
			}
		}

		public static void SerializeJsonData(FilePath filePath, string filename, bool isHidden = false)
		{
			string text = JsonConvert.SerializeObject(DimensionalArray, Formatting.Indented, new JsonSerializerSettings
			{
				ReferenceLoopHandling = ReferenceLoopHandling.Ignore
			});
			folderPath = GetFilePath(filePath);
			if (!Directory.Exists(folderPath))
			{
				Directory.CreateDirectory(folderPath);
			}
			if (filename.Contains('.'))
			{
				fullPath = folderPath + filename;
			}
			else
			{
				fullPath = folderPath + filename + ".sav";
			}
			using (StreamWriter streamWriter = new StreamWriter(fullPath))
			{
				if (!enableEncryption)
				{
					streamWriter.Write(text);
				}
				else
				{
					string value = EncryptData(text);
					streamWriter.Write(value);
				}
			}
			if (isHidden && File.Exists(fullPath))
			{
				new FileInfo(fullPath).Attributes = FileAttributes.Hidden;
			}
			if (enableDebug)
			{
				Debug.Log("<color=green>Game Saved: </color> " + fullPath);
			}
		}

		public static void DeserializeData(string filename)
		{
			if (filename.Contains('.'))
			{
				fullPath = folderPath + filename;
			}
			else
			{
				fullPath = folderPath + filename + ".sav";
			}
			if (!File.Exists(fullPath))
			{
				Debug.LogError("File (" + fullPath + ") does not exist!");
			}
			else
			{
				jsonString = DeserializeJsonData();
			}
		}

		public static void DeserializeData(FilePath filePath, string filename)
		{
			if (filename.Contains('.'))
			{
				fullPath = GetFilePath(filePath) + filename;
			}
			else
			{
				fullPath = GetFilePath(filePath) + filename + ".sav";
			}
			if (!File.Exists(fullPath))
			{
				Debug.LogError("File (" + fullPath + ") does not exist!");
			}
			else
			{
				jsonString = DeserializeJsonData();
			}
		}

		public static void DeserializeData(Stream stream)
		{
			fullPath = ((FileStream)stream).Name;
			if (!File.Exists(fullPath))
			{
				Debug.LogError("File (" + fullPath + ") does not exist!");
			}
			else
			{
				jsonString = DeserializeJsonData();
			}
		}

		private static string DeserializeJsonData()
		{
			string text = "";
			if (File.Exists(fullPath))
			{
				string text2 = File.ReadAllText(fullPath);
				if (enableEncryption)
				{
					return DecryptString(text2);
				}
				return text2;
			}
			if (enableDebug)
			{
				Debug.Log("<color=red>File does not exist: </color> " + fullPath);
			}
			return null;
		}

		private static string EncryptData(string toEncrypt)
		{
			byte[] bytes = Encoding.UTF8.GetBytes(cipherKey);
			byte[] iV;
			byte[] array;
			using (Aes aes = Aes.Create())
			{
				aes.Key = bytes;
				aes.GenerateIV();
				aes.Mode = CipherMode.CBC;
				iV = aes.IV;
				byte[] bytes2 = Encoding.UTF8.GetBytes(toEncrypt);
				try
				{
					array = aes.CreateEncryptor().TransformFinalBlock(bytes2, 0, bytes2.Length);
				}
				finally
				{
					aes.Clear();
				}
			}
			byte[] array2 = new byte[iV.Length + array.Length];
			Array.Copy(iV, 0, array2, 0, iV.Length);
			Array.Copy(array, 0, array2, iV.Length, array.Length);
			return Convert.ToBase64String(array2);
		}

		private static string DecryptString(string toDecrypt)
		{
			byte[] array = Convert.FromBase64String(toDecrypt);
			byte[] bytes = Encoding.UTF8.GetBytes(cipherKey);
			byte[] bytes2;
			using (Aes aes = Aes.Create())
			{
				aes.Key = bytes;
				byte[] array2 = new byte[aes.BlockSize / 8];
				byte[] array3 = new byte[array.Length - array2.Length];
				Array.Copy(array, array2, array2.Length);
				Array.Copy(array, array2.Length, array3, 0, array3.Length);
				aes.IV = array2;
				aes.Mode = CipherMode.CBC;
				try
				{
					bytes2 = aes.CreateDecryptor().TransformFinalBlock(array3, 0, array3.Length);
				}
				finally
				{
					aes.Clear();
				}
			}
			return Encoding.UTF8.GetString(bytes2);
		}
	}
}
