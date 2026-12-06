using System;
using System.Collections.Generic;
using UnityEngine;

public class InventoryScriptable : ScriptableObject
{
	[Serializable]
	public class ItemMapper
	{
		[Serializable]
		public class Booleans
		{
			public bool isStackable;

			public bool isUsable;

			public bool isCombinable;

			public bool isDroppable;

			public bool canInspect;

			public bool canBindShortcut;

			public bool CombineGetItem;

			public bool CombineNoRemove;

			public bool CombineGetSwItem;

			public bool UseItemSwitcher;
		}

		[Serializable]
		public class Sounds
		{
			public AudioClip useSound;

			public AudioClip combineSound;

			[Range(0f, 1f)]
			public float soundVolume = 1f;
		}

		[Serializable]
		public class Settings
		{
			public int maxItemCount;

			public int useSwitcherID = -1;

			public int healAmount;
		}

		[Serializable]
		public class CombineSettings
		{
			public int combineWithID;

			public int resultCombineID;

			public int combineSwitcherID;
		}

		public string Title;

		[ReadOnly]
		public int ID;

		[Multiline]
		public string Description;

		public ItemType itemType;

		public Sprite itemSprite;

		public GameObject dropObject;

		public GameObject packDropObject;

		public Booleans itemToggles = new Booleans();

		public Sounds itemSounds = new Sounds();

		public Settings itemSettings = new Settings();

		public CombineSettings[] combineSettings;
	}

	private class ItemCombine
	{
		public class CombinePair
		{
			private int with;

			private int result;

			public CombinePair(int one, int two)
			{
				with = one;
				result = two;
			}
		}

		public int item;

		public CombinePair[] combinePairs;

		public ItemCombine(int id, CombinePair[] combines)
		{
			item = id;
			combinePairs = combines;
		}
	}

	public List<ItemMapper> ItemDatabase = new List<ItemMapper>();

	private List<ItemCombine> Combines = new List<ItemCombine>();

	public void Reseed()
	{
		foreach (ItemMapper item in ItemDatabase)
		{
			item.ID = ItemDatabase.IndexOf(item);
		}
	}
}
