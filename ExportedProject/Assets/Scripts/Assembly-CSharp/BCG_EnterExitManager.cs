using System.Collections.Generic;
using UnityEngine;

[AddComponentMenu("BoneCracker Games/Shared Assets/Enter-Exit/BCG Main Enter Exit Manager")]
public class BCG_EnterExitManager : MonoBehaviour
{
	private static BCG_EnterExitManager instance;

	public BCG_EnterExitPlayer activePlayer;

	public List<GameObject> cachedMainCameras = new List<GameObject>();

	public List<BCG_EnterExitPlayer> cachedPlayers = new List<BCG_EnterExitPlayer>();

	public List<BCG_EnterExitVehicle> cachedVehicles = new List<BCG_EnterExitVehicle>();

	public BCG_EnterExitCharacterUICanvas cachedCanvas;

	internal float waitTime = 5f;

	public static BCG_EnterExitManager Instance
	{
		get
		{
			if (instance == null)
			{
				instance = Object.FindObjectOfType<BCG_EnterExitManager>();
				if (instance == null)
				{
					instance = new GameObject("_BCGEnterExitManager").AddComponent<BCG_EnterExitManager>();
				}
			}
			return instance;
		}
	}

	private void Awake()
	{
		BCG_EnterExitPlayer.OnBCGPlayerSpawned += BCG_Player_OnBCGPlayerSpawned;
		BCG_EnterExitPlayer.OnBCGPlayerDestroyed += BCG_Player_OnBCGPlayerDestroyed;
		BCG_EnterExitVehicle.OnBCGVehicleSpawned += BCG_Player_OnBCGVehicleSpawned;
		BCG_EnterExitPlayer.OnBCGPlayerEnteredAVehicle += BCG_Player_OnBCGPlayerEnteredAVehicle;
		BCG_EnterExitPlayer.OnBCGPlayerExitedFromAVehicle += BCG_Player_OnBCGPlayerExitedFromAVehicle;
		BCG_EnterExitCharacterUICanvas.OnBCGPlayerCanvasSpawned += BCG_EnterExitCharacterUICanvas_OnBCGPlayerCanvasSpawned;
	}

	private void Start()
	{
		for (int i = 0; i < cachedMainCameras.Count; i++)
		{
			cachedMainCameras[i].SendMessage("ToggleCamera", false, SendMessageOptions.DontRequireReceiver);
		}
	}

	private void Update()
	{
		waitTime += Time.deltaTime;
	}

	public void BCG_Player_OnBCGPlayerSpawned(BCG_EnterExitPlayer player)
	{
		if (!cachedPlayers.Contains(player))
		{
			cachedPlayers.Add(player);
		}
		if (activePlayer == null)
		{
			activePlayer = player;
		}
	}

	public void BCG_Player_OnBCGPlayerDestroyed(BCG_EnterExitPlayer player)
	{
		if (cachedPlayers.Contains(player))
		{
			cachedPlayers.Remove(player);
		}
		if (activePlayer == player)
		{
			activePlayer = null;
		}
	}

	public void BCG_Player_OnBCGVehicleSpawned(BCG_EnterExitVehicle player)
	{
		if (!cachedVehicles.Contains(player))
		{
			cachedVehicles.Add(player);
		}
		if (!cachedMainCameras.Contains(player.correspondingCamera))
		{
			cachedMainCameras.Add(player.correspondingCamera);
			player.correspondingCamera.SendMessage("ToggleCamera", false, SendMessageOptions.DontRequireReceiver);
		}
	}

	public void BCG_Player_OnBCGPlayerEnteredAVehicle(BCG_EnterExitPlayer player, BCG_EnterExitVehicle vehicle)
	{
		if (waitTime < 1f)
		{
			return;
		}
		MonoBehaviour.print("Player Named " + player.name + " has entered a vehicle named " + vehicle.name);
		player.inVehicle = vehicle;
		player.gameObject.SetActive(value: false);
		player.transform.SetParent(vehicle.transform, worldPositionStays: true);
		player.transform.localPosition = Vector3.zero;
		player.transform.localRotation = Quaternion.identity;
		player.transform.position = vehicle.transform.position;
		if (player.isTPSController)
		{
			player.characterCamera.gameObject.SetActive(value: false);
		}
		if ((bool)cachedCanvas)
		{
			cachedCanvas.displayType = BCG_EnterExitCharacterUICanvas.DisplayType.InVehicle;
		}
		for (int i = 0; i < cachedMainCameras.Count; i++)
		{
			if (cachedMainCameras[i] != vehicle.correspondingCamera)
			{
				cachedMainCameras[i].SendMessage("ToggleCamera", false, SendMessageOptions.DontRequireReceiver);
				continue;
			}
			cachedMainCameras[i].SendMessage("ToggleCamera", true, SendMessageOptions.DontRequireReceiver);
			cachedMainCameras[i].SendMessage("SetTarget", vehicle.gameObject, SendMessageOptions.DontRequireReceiver);
		}
		vehicle.gameObject.SendMessage("SetCanControl", true, SendMessageOptions.DontRequireReceiver);
		vehicle.gameObject.SendMessage("SetExternalControl", false, SendMessageOptions.DontRequireReceiver);
		vehicle.gameObject.SendMessage("SetEngine", true, SendMessageOptions.DontRequireReceiver);
		vehicle.driver = player;
		RCC_SceneManager.Instance.activePlayerVehicle = vehicle.GetComponent<RCC_CarControllerV3>();
		waitTime = 0f;
	}

	public void BCG_Player_OnBCGPlayerExitedFromAVehicle(BCG_EnterExitPlayer player, BCG_EnterExitVehicle vehicle)
	{
		if (!(waitTime < 1f))
		{
			MonoBehaviour.print("Player Named " + player.name + " has exited from a vehicle named " + vehicle.name);
			player.inVehicle = null;
			player.transform.SetParent(null);
			player.transform.rotation = Quaternion.Euler(0f, vehicle.transform.rotation.y, 0f);
			if ((bool)cachedCanvas)
			{
				cachedCanvas.displayType = BCG_EnterExitCharacterUICanvas.DisplayType.OnFoot;
			}
			if ((bool)vehicle.getOutPosition)
			{
				player.transform.position = vehicle.getOutPosition.position;
			}
			else
			{
				player.transform.position = vehicle.transform.position;
				player.transform.position += vehicle.transform.right * -1.5f;
			}
			player.gameObject.SetActive(value: true);
			if (player.isTPSController)
			{
				player.characterCamera.gameObject.SetActive(value: true);
			}
			for (int i = 0; i < cachedMainCameras.Count; i++)
			{
				cachedMainCameras[i].SendMessage("ToggleCamera", false, SendMessageOptions.DontRequireReceiver);
			}
			vehicle.gameObject.SendMessage("SetCanControl", false, SendMessageOptions.DontRequireReceiver);
			vehicle.gameObject.SendMessage("SetExternalControl", true, SendMessageOptions.DontRequireReceiver);
			vehicle.gameObject.SendMessage("SetEngine", BCG_EnterExitSettings.Instance.keepEnginesAlive, SendMessageOptions.DontRequireReceiver);
			vehicle.driver = null;
			RCC_SceneManager.Instance.activePlayerVehicle = null;
			waitTime = 0f;
		}
	}

	public void BCG_EnterExitCharacterUICanvas_OnBCGPlayerCanvasSpawned(BCG_EnterExitCharacterUICanvas canvas)
	{
		cachedCanvas = canvas;
		if ((bool)activePlayer)
		{
			if (activePlayer.inVehicle != null)
			{
				cachedCanvas.displayType = BCG_EnterExitCharacterUICanvas.DisplayType.InVehicle;
			}
			else
			{
				cachedCanvas.displayType = BCG_EnterExitCharacterUICanvas.DisplayType.OnFoot;
			}
		}
	}

	public void Interact()
	{
		if (activePlayer.inVehicle == null && (bool)activePlayer.targetVehicle)
		{
			activePlayer.GetIn(activePlayer.targetVehicle);
		}
		else
		{
			activePlayer.GetOut();
		}
	}

	private void OnDisable()
	{
		BCG_EnterExitPlayer.OnBCGPlayerSpawned -= BCG_Player_OnBCGPlayerSpawned;
		BCG_EnterExitPlayer.OnBCGPlayerDestroyed -= BCG_Player_OnBCGPlayerDestroyed;
		BCG_EnterExitVehicle.OnBCGVehicleSpawned -= BCG_Player_OnBCGVehicleSpawned;
		BCG_EnterExitPlayer.OnBCGPlayerEnteredAVehicle -= BCG_Player_OnBCGPlayerEnteredAVehicle;
		BCG_EnterExitPlayer.OnBCGPlayerExitedFromAVehicle -= BCG_Player_OnBCGPlayerExitedFromAVehicle;
		BCG_EnterExitCharacterUICanvas.OnBCGPlayerCanvasSpawned -= BCG_EnterExitCharacterUICanvas_OnBCGPlayerCanvasSpawned;
	}
}
