using System;
using System.Collections.Generic;
using I2.Loc;
using UnityEngine;
using UnityEngine.Events;

public class ReadingMaterials : MonoBehaviour
{
	public string info = "separate sections with '>>'";

	[Space]
	public Localize localizeGO;

	public string hoverText;

	public List<ReadingMatContent> contents;

	public UnityEvent OnReadFirstTime;

	public UnityEvent OnRead;

	public UnityEvent OnClose;

	private InputController input;

	private ReadingMaterialsManager manager;

	private PlayerController player;

	private InteractManager intManager;

	private AM_Inventory inventory;

	private HFPS_GameManager gameManager;

	private bool reading;

	private bool hoverTextOn;

	private bool read;

	private int localizeIndex;

	private int pageNum;

	private bool localized;

	private bool isRead;

	[Header("Inputs")]
	public KeyCode LeftKey;

	public KeyCode RightKey;

	public KeyCode InteractKey;

	public KeyCode DropKey;

	public KeyCode InventoryKey;

	public KeyCode LightKey;

	private void Load()
	{
		SaveSystemManager instance = SaveSystemManager.Instance;
		instance.save = (SaveSystemManager.Save)Delegate.Combine(instance.save, new SaveSystemManager.Save(Save));
		if (ES3.KeyExists(base.transform.name + "ReadingMaterial", SaveSystemManager.Instance.TempFile))
		{
			read = ES3.Load(base.transform.name + "ReadingMaterial", SaveSystemManager.Instance.TempFile, defaultValue: false);
		}
	}

	private void Save()
	{
		ES3.Save(base.transform.name + "ReadingMaterial", read, SaveSystemManager.Instance.TempFile);
	}

	private void Start()
	{
		intManager = InteractManager.Instance;
		base.gameObject.layer = LayerMask.NameToLayer(intManager.InteractLayer);
		player = Singleton<PlayerController>.Instance;
		inventory = AM_Inventory.Instance;
		gameManager = Singleton<HFPS_GameManager>.Instance;
		manager = ReadingMaterialsManager.Instance;
		input = Singleton<InputController>.Instance;
		Load();
		if (localizeGO != null)
		{
			Localize();
		}
		if (read)
		{
			manager.readNum.Add(this);
		}
	}

	private void Localize()
	{
		if (localized)
		{
			return;
		}
		localized = true;
		string mTranslation = localizeGO.mTranslation;
		string[] separator = new string[1] { ">>" };
		string[] array = mTranslation.Split(separator, StringSplitOptions.None);
		localizeIndex = 0;
		for (int i = 0; i < array.Length; i++)
		{
			if (hoverText != "" && i == 0)
			{
				hoverText = array[localizeIndex];
				localizeIndex++;
			}
			contents[i].content = array[localizeIndex];
			localizeIndex++;
		}
	}

	private void Update()
	{
		if (input.HasInputs())
		{
			LeftKey = input.GetInput("Left");
			RightKey = input.GetInput("Right");
			InteractKey = input.GetInput("Interact");
			DropKey = input.GetInput("Drop");
			InventoryKey = input.GetInput("Inventory");
			LightKey = input.GetInput("Light");
		}
		if (gameManager.isPaused || inventory.isOpen)
		{
			return;
		}
		if (!reading)
		{
			if (InteractManager.InteractingObject == base.gameObject)
			{
				if (hoverText != "")
				{
					inventory.interactMessage.text = hoverText;
					hoverTextOn = true;
				}
				if (Input.GetKeyDown(InteractManager.interactKey))
				{
					Read();
				}
			}
			else if (hoverTextOn)
			{
				inventory.interactMessage.text = "";
				hoverTextOn = false;
			}
			return;
		}
		inventory.interactMessage.text = "";
		if (Input.GetKeyDown(LeftKey))
		{
			if (pageNum > 0)
			{
				pageNum--;
				manager.contentText.text = contents[pageNum].content;
			}
		}
		else if (Input.GetKeyDown(RightKey) && pageNum < contents.Count - 1)
		{
			pageNum++;
			manager.contentText.text = contents[pageNum].content;
		}
		if (Input.GetKeyDown(InteractKey) || Input.GetKeyDown(KeyCode.Escape))
		{
			reading = false;
			manager.reading = false;
			OnClose.Invoke();
			gameManager.LockPlayerControls(Controller: true, Interact: true, CursorVisible: false);
			Cursor.lockState = CursorLockMode.Locked;
			Cursor.visible = false;
			Time.timeScale = 1f;
		}
		manager.curPageNum = pageNum;
	}

	public void Read()
	{
		if (!isRead)
		{
			isRead = true;
			OnReadFirstTime.Invoke();
		}
		OnRead.Invoke();
		manager.Read(this);
		reading = true;
		read = true;
		manager.reading = true;
		pageNum = 0;
		manager.contentText.text = contents[pageNum].content;
		manager.maxPageNum = contents.Count - 1;
		if (contents.Count > 1)
		{
			manager.multiplePagesControls.gameObject.SetActive(value: true);
		}
		else
		{
			manager.multiplePagesControls.gameObject.SetActive(value: false);
		}
		gameManager.LockPlayerControls(Controller: false, Interact: false, CursorVisible: false);
	}
}
