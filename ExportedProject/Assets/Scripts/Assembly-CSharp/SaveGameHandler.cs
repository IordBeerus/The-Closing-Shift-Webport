using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;
using ThunderWire.Helpers;
using ThunderWire.JsonManager;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SaveGameHandler : Singleton<SaveGameHandler>
{
	public SaveLoadScriptable SaveLoadSettings;

	[Tooltip("Serialize player data between scenes.")]
	public bool dataBetweenScenes;

	[Tooltip("Not necessary, if you does not want Fade when scene starts or switch, leave this blank.")]
	public UIFadePanel fadeControl;

	public SaveableDataPair[] saveableDataPairs;

	private ItemSwitcher switcher;

	private Inventory inventory;

	private ObjectiveManager objectives;

	private GameObject player;

	private bool loadGame;

	[HideInInspector]
	public string lastSave;

	private void Start()
	{
		inventory = GetComponent<Inventory>();
		objectives = GetComponent<ObjectiveManager>();
		player = GetComponent<HFPS_GameManager>().Player;
		switcher = player.GetComponentInChildren<ScriptManager>().GetScript<ItemSwitcher>();
		if (SaveLoadSettings != null)
		{
			JsonManager.Settings(SaveLoadSettings, debug: true);
		}
		if (saveableDataPairs.Any((SaveableDataPair pair) => pair.Instance == null) || !PlayerPrefs.HasKey("LoadGame"))
		{
			return;
		}
		loadGame = Convert.ToBoolean(PlayerPrefs.GetInt("LoadGame"));
		if (loadGame && PlayerPrefs.HasKey("LoadSaveName"))
		{
			string text = PlayerPrefs.GetString("LoadSaveName");
			if (File.Exists(JsonManager.GetFilePath(FilePath.GameSavesPath) + text))
			{
				JsonManager.DeserializeData(text);
				string text2 = (string)JsonManager.Json()["scene"];
				lastSave = text;
				if (SceneManager.GetActiveScene().name == text2)
				{
					LoadSavedSceneData(allData: true);
				}
			}
			else
			{
				Debug.Log("<color=yellow>[SaveGameHandler]</color> Could not find load file: " + text);
				PlayerPrefs.SetInt("LoadGame", 0);
				loadGame = false;
			}
		}
		if (!loadGame && dataBetweenScenes)
		{
			JsonManager.ClearArray();
			if (File.Exists(JsonManager.GetFilePath(FilePath.GameDataPath) + "_nextSceneData.dat"))
			{
				JsonManager.DeserializeData(FilePath.GameDataPath, "_nextSceneData.dat");
				LoadSavedSceneData(allData: false);
			}
		}
	}

	public void SaveGame(bool allData)
	{
		JsonManager.ClearArray();
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		Dictionary<string, object> dictionary2 = new Dictionary<string, object>();
		new Dictionary<string, object>();
		Dictionary<string, object> dictionary3 = new Dictionary<string, object>();
		if (allData)
		{
			JsonManager.AddPair("scene", SceneManager.GetActiveScene().name);
			JsonManager.AddPair("dateTime", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
			dictionary.Add("playerPosition", player.transform.position);
			dictionary.Add("cameraRotation", player.GetComponentInChildren<MouseLook>().GetRotation());
		}
		dictionary.Add("playerHealth", player.GetComponent<HealthManager>().Health);
		Dictionary<string, object> dictionary4 = new Dictionary<string, object>
		{
			{ "switcherActiveItem", switcher.currentItem },
			{ "switcherLightObject", switcher.currentLightObject },
			{ "switcherWeaponItem", switcher.weaponItem }
		};
		foreach (GameObject item in switcher.ItemList)
		{
			Dictionary<string, object> dictionary5 = new Dictionary<string, object>();
			MonoBehaviour[] array = (from x in item.GetComponents<MonoBehaviour>()
				where typeof(ISaveableArmsItem).IsAssignableFrom(x.GetType())
				select x).ToArray();
			foreach (MonoBehaviour monoBehaviour in array)
			{
				dictionary5.Add(monoBehaviour.GetType().Name.Replace(" ", "_"), (monoBehaviour as ISaveableArmsItem).OnSave());
				dictionary4.Add("switcher_item_" + item.name.ToLower().Replace(" ", "_"), dictionary5);
			}
		}
		foreach (GameObject slot in inventory.Slots)
		{
			if (slot.GetComponent<InventorySlot>().itemData != null)
			{
				InventoryItemData itemData = slot.GetComponent<InventorySlot>().itemData;
				Dictionary<string, object> value = new Dictionary<string, object>
				{
					{ "slotID", itemData.slotID },
					{
						"itemID",
						itemData.item.ID
					},
					{ "itemAmount", itemData.m_amount }
				};
				dictionary2.Add("inv_slot_" + inventory.Slots.IndexOf(slot), value);
			}
			else
			{
				dictionary2.Add("inv_slot_" + inventory.Slots.IndexOf(slot), "null");
			}
		}
		Dictionary<string, object> dictionary6 = new Dictionary<string, object>
		{
			{
				"inv_slots_count",
				inventory.Slots.Count
			},
			{ "slotsData", dictionary2 }
		};
		if (inventory.Shortcuts.Count > 0)
		{
			dictionary6.Add("shortcutsData", inventory.Shortcuts.ToDictionary((Inventory.ShortcutModel x) => x.item.ID, (Inventory.ShortcutModel x) => x.shortcutKey.ToString()));
		}
		if (inventory.FixedContainerData.Count > 0)
		{
			dictionary6.Add("fixedContainerData", inventory.GetFixedContainerData());
		}
		if (objectives.objectiveCache.Count > 0)
		{
			foreach (ObjectiveModel item2 in objectives.objectiveCache)
			{
				Dictionary<string, object> value2 = new Dictionary<string, object>
				{
					{ "toComplete", item2.toComplete },
					{ "isCompleted", item2.isCompleted }
				};
				dictionary3.Add(item2.identifier.ToString(), value2);
			}
		}
		JsonManager.AddPair("playerData", dictionary);
		JsonManager.AddPair("itemSwitcherData", dictionary4);
		JsonManager.AddPair("inventoryData", dictionary6);
		JsonManager.AddPair("objectivesData", dictionary3);
		if (allData && saveableDataPairs.Length != 0)
		{
			SaveableDataPair[] array2 = saveableDataPairs;
			foreach (SaveableDataPair saveableDataPair in array2)
			{
				if (saveableDataPair.BlockType == SaveableDataPair.DataBlockType.ISaveable)
				{
					Dictionary<string, object> dictionary7 = (saveableDataPair.Instance as ISaveable).OnSave();
					if (dictionary7 != null)
					{
						JsonManager.AddPair(saveableDataPair.BlockKey, dictionary7);
					}
				}
				else
				{
					if (saveableDataPair.BlockType != SaveableDataPair.DataBlockType.Attribute)
					{
						continue;
					}
					Dictionary<string, object> dictionary8 = new Dictionary<string, object>();
					if (saveableDataPair.FieldData.Length != 0)
					{
						string[] fieldData = saveableDataPair.FieldData;
						foreach (string text in fieldData)
						{
							FieldInfo field = saveableDataPair.Instance.GetType().GetField(text);
							if (field.FieldType == typeof(Color) || field.FieldType == typeof(KeyCode))
							{
								if (field.FieldType == typeof(Color))
								{
									dictionary8.Add(GetAttributeKey(field), $"#{ColorUtility.ToHtmlStringRGBA((Color)saveableDataPair.Instance.GetType().InvokeMember(text, BindingFlags.GetField, null, saveableDataPair.Instance, null))}");
								}
								else
								{
									dictionary8.Add(GetAttributeKey(field), saveableDataPair.Instance.GetType().InvokeMember(text, BindingFlags.GetField, null, saveableDataPair.Instance, null).ToString());
								}
							}
							else
							{
								dictionary8.Add(GetAttributeKey(field), saveableDataPair.Instance.GetType().InvokeMember(text, BindingFlags.GetField, null, saveableDataPair.Instance, null));
							}
						}
					}
					else
					{
						Debug.LogError("Empty Fields Data: " + saveableDataPair.BlockKey);
					}
					JsonManager.AddPair(saveableDataPair.BlockKey, dictionary8);
				}
			}
		}
		SerializeSaveData(!allData);
	}

	private void LoadSavedSceneData(bool allData)
	{
		if (allData)
		{
			JToken jToken = JsonManager.Json()["playerData"]["playerPosition"];
			player.transform.position = jToken.ToObject<Vector3>();
			JToken jToken2 = JsonManager.Json()["playerData"]["cameraRotation"];
			player.GetComponentInChildren<MouseLook>().SetRotation(jToken2.ToObject<Vector2>());
		}
		JToken jToken3 = JsonManager.Json()["playerData"]["playerHealth"];
		player.GetComponent<HealthManager>().Health = (float)jToken3;
		switcher.currentLightObject = (int)JsonManager.Json()["itemSwitcherData"]["switcherLightObject"];
		switcher.weaponItem = (int)JsonManager.Json()["itemSwitcherData"]["switcherWeaponItem"];
		foreach (GameObject item in switcher.ItemList)
		{
			JToken jToken4 = JsonManager.Json()["itemSwitcherData"]["switcher_item_" + item.name.ToLower().Replace(" ", "_")];
			MonoBehaviour[] array = (from x in item.GetComponents<MonoBehaviour>()
				where typeof(ISaveableArmsItem).IsAssignableFrom(x.GetType())
				select x).ToArray();
			foreach (MonoBehaviour monoBehaviour in array)
			{
				(monoBehaviour as ISaveableArmsItem).OnLoad(jToken4[monoBehaviour.GetType().Name.Replace(" ", "_")]);
			}
		}
		int num2 = (int)JsonManager.Json()["itemSwitcherData"]["switcherActiveItem"];
		if (num2 != -1)
		{
			switcher.ActivateItem(num2);
		}
		StartCoroutine(DeserializeInventory(JsonManager.Json()["inventoryData"]));
		if (JsonManager.HasKey("objectivesData"))
		{
			foreach (KeyValuePair<int, Dictionary<string, string>> item2 in JsonManager.Json<Dictionary<int, Dictionary<string, string>>>(JsonManager.Json()["objectivesData"].ToString()))
			{
				objectives.AddObjectiveModel(new ObjectiveModel(item2.Key, int.Parse(item2.Value["toComplete"]), bool.Parse(item2.Value["isCompleted"])));
			}
		}
		if (allData)
		{
			SaveableDataPair[] array2 = saveableDataPairs;
			foreach (SaveableDataPair saveableDataPair in array2)
			{
				JToken jToken5 = JsonManager.Json()[saveableDataPair.BlockKey];
				if (jToken5 == null)
				{
					continue;
				}
				if (saveableDataPair.BlockType == SaveableDataPair.DataBlockType.ISaveable)
				{
					if (saveableDataPair.Instance.GetType() == typeof(SaveObject) && (saveableDataPair.Instance as SaveObject).saveType == SaveObject.SaveType.ObjectActive)
					{
						bool active = jToken5["obj_enabled"].ToObject<bool>();
						saveableDataPair.Instance.gameObject.SetActive(active);
					}
					else
					{
						(saveableDataPair.Instance as ISaveable).OnLoad(jToken5);
					}
				}
				else if (saveableDataPair.BlockType == SaveableDataPair.DataBlockType.Attribute)
				{
					string[] fieldData = saveableDataPair.FieldData;
					foreach (string text in fieldData)
					{
						SetValue(saveableDataPair.Instance, saveableDataPair.Instance.GetType().GetField(text), JsonManager.Json()[saveableDataPair.BlockKey][GetAttributeKey(saveableDataPair.Instance.GetType().GetField(text))]);
					}
				}
			}
		}
		else
		{
			File.Delete(JsonManager.GetFilePath(FilePath.GameDataPath) + "_nextSceneData.dat");
		}
	}

	private IEnumerator DeserializeInventory(JToken token)
	{
		yield return new WaitUntil(() => inventory.Slots.Count > 0);
		int num = (int)token["inv_slots_count"] - inventory.Slots.Count;
		if (num != 0)
		{
			inventory.ExpandSlots(num);
		}
		for (int num2 = 0; num2 < inventory.Slots.Count; num2++)
		{
			JToken jToken = token["slotsData"]["inv_slot_" + num2];
			if (jToken.ToString() != "null")
			{
				inventory.AddItemSlot((int)jToken["slotID"], (int)jToken["itemID"], (int)jToken["itemAmount"]);
			}
		}
		if (token["shortcutsData"] != null && token["shortcutsData"].HasValues)
		{
			foreach (KeyValuePair<int, KeyCode> item in token["shortcutsData"].ToObject<Dictionary<int, KeyCode>>())
			{
				inventory.ShortcutBind(inventory.GetItem(item.Key), item.Value);
			}
		}
		if (token["fixedContainerData"] == null || !token["fixedContainerData"].HasValues)
		{
			yield break;
		}
		foreach (KeyValuePair<int, int> item2 in token["fixedContainerData"].ToObject<Dictionary<int, int>>())
		{
			inventory.FixedContainerData.Add(new ContainerItemData(inventory.GetItem(item2.Key), item2.Value));
		}
	}

	private string GetAttributeKey(FieldInfo Field)
	{
		SaveableField saveableField = Field.GetCustomAttributes(typeof(SaveableField), inherit: false).Cast<SaveableField>().SingleOrDefault();
		if (string.IsNullOrEmpty(saveableField.CustomKey))
		{
			return Field.Name.Replace(" ", string.Empty);
		}
		return saveableField.CustomKey;
	}

	private void SetValue(object instance, FieldInfo fInfo, JToken token)
	{
		Type fieldType = fInfo.FieldType;
		string text = token.ToString();
		if (fieldType == typeof(string))
		{
			fInfo.SetValue(instance, text);
		}
		if (fieldType == typeof(int))
		{
			fInfo.SetValue(instance, int.Parse(text));
		}
		if (fieldType == typeof(uint))
		{
			fInfo.SetValue(instance, uint.Parse(text));
		}
		if (fieldType == typeof(long))
		{
			fInfo.SetValue(instance, long.Parse(text));
		}
		if (fieldType == typeof(ulong))
		{
			fInfo.SetValue(instance, ulong.Parse(text));
		}
		if (fieldType == typeof(float))
		{
			fInfo.SetValue(instance, float.Parse(text));
		}
		if (fieldType == typeof(double))
		{
			fInfo.SetValue(instance, double.Parse(text));
		}
		if (fieldType == typeof(bool))
		{
			fInfo.SetValue(instance, bool.Parse(text));
		}
		if (fieldType == typeof(char))
		{
			fInfo.SetValue(instance, char.Parse(text));
		}
		if (fieldType == typeof(short))
		{
			fInfo.SetValue(instance, short.Parse(text));
		}
		if (fieldType == typeof(byte))
		{
			fInfo.SetValue(instance, byte.Parse(text));
		}
		if (fieldType == typeof(Vector2))
		{
			fInfo.SetValue(instance, token.ToObject(fieldType));
		}
		if (fieldType == typeof(Vector3))
		{
			fInfo.SetValue(instance, token.ToObject(fieldType));
		}
		if (fieldType == typeof(Vector4))
		{
			fInfo.SetValue(instance, token.ToObject(fieldType));
		}
		if (fieldType == typeof(Quaternion))
		{
			fInfo.SetValue(instance, token.ToObject(fieldType));
		}
		if (fieldType == typeof(KeyCode))
		{
			fInfo.SetValue(instance, Parser.Convert<KeyCode>(text));
		}
		if (fieldType == typeof(Color))
		{
			fInfo.SetValue(instance, Parser.Convert<Color>(text));
		}
	}

	public void SaveNextSceneData()
	{
		JsonManager.ClearArray();
		SaveGame(allData: false);
	}

	private async void SerializeSaveData(bool betweenScenes)
	{
		string filePath = JsonManager.GetFilePath(FilePath.GameSavesPath);
		GetComponent<HFPS_GameManager>().ShowSaveNotification(1f);
		if (!betweenScenes)
		{
			if (Directory.Exists(filePath))
			{
				FileInfo[] files = new DirectoryInfo(filePath).GetFiles("Save?.sav");
				if (files.Length != 0)
				{
					string text = "Save" + files.Length;
					lastSave = text + ".sav";
					FileStream file = new FileStream(JsonManager.GetCurrentPath() + text + ".sav", FileMode.OpenOrCreate);
					await Task.Run(() => JsonManager.SerializeJsonDataAsync(file));
				}
				else
				{
					lastSave = "Save0.sav";
					FileStream file2 = new FileStream(JsonManager.GetCurrentPath() + "Save0.sav", FileMode.OpenOrCreate);
					await Task.Run(() => JsonManager.SerializeJsonDataAsync(file2));
				}
			}
			else
			{
				Directory.CreateDirectory(JsonManager.GetCurrentPath());
				lastSave = "Save0.sav";
				FileStream file3 = new FileStream(JsonManager.GetCurrentPath() + "Save0.sav", FileMode.OpenOrCreate);
				await Task.Run(() => JsonManager.SerializeJsonDataAsync(file3));
			}
		}
		else
		{
			FileStream file4 = new FileStream(JsonManager.GetFilePath(FilePath.GameDataPath) + "_nextSceneData.dat", FileMode.OpenOrCreate);
			await Task.Run(() => JsonManager.SerializeJsonDataAsync(file4, isHidden: true));
		}
	}
}
