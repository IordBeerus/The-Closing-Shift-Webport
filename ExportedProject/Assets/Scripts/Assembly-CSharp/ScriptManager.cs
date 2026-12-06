using System;
using UnityEngine;
using UnityEngine.PostProcessing;

public class ScriptManager : Singleton<ScriptManager>
{
	[Header("Main Scripts")]
	public HFPS_GameManager m_GameManager;

	public InputController m_InputController;

	[Header("Blur")]
	public Blur MainCameraBlur;

	public Blur ArmsCameraBlur;

	[Header("Other")]
	public AudioSource SoundEffects;

	private ItemSwitcher bl_ItemSwitcher;

	private InteractManager bl_InteractManager;

	private Inventory bl_Inventory;

	private PlayerFunctions bl_PlayerFunctions;

	private PostProcessingBehaviour postProcessingBehaviour;

	[HideInInspector]
	public bool ScriptEnabledGlobal;

	[HideInInspector]
	public bool ScriptGlobalState;

	private void Awake()
	{
		bl_Inventory = m_GameManager.inventoryScript;
		bl_ItemSwitcher = GetComponentInChildren<ItemSwitcher>(includeInactive: true);
		bl_InteractManager = GetComponent<InteractManager>();
		bl_PlayerFunctions = GetComponent<PlayerFunctions>();
		if ((bool)Camera.main.GetComponent<PostProcessingBehaviour>())
		{
			postProcessingBehaviour = Camera.main.GetComponent<PostProcessingBehaviour>();
			postProcessingBehaviour.enabled = true;
		}
	}

	private void Start()
	{
		ScriptEnabledGlobal = true;
		ScriptGlobalState = true;
	}

	public T GetScript<T>() where T : MonoBehaviour
	{
		return (T)ReturnScript(typeof(T));
	}

	private object ReturnScript(Type type)
	{
		if (type == typeof(ItemSwitcher))
		{
			return bl_ItemSwitcher;
		}
		if (type == typeof(InputController))
		{
			return m_InputController;
		}
		if (type == typeof(HFPS_GameManager))
		{
			return m_GameManager;
		}
		if (type == typeof(InteractManager))
		{
			return bl_InteractManager;
		}
		if (type == typeof(Inventory))
		{
			return bl_Inventory;
		}
		if (type == typeof(PlayerFunctions))
		{
			return bl_PlayerFunctions;
		}
		return null;
	}
}
