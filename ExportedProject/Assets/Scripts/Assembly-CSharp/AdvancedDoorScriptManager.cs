using ChillasArtGames.AdvancedDoorScript;
using UnityEngine;

public class AdvancedDoorScriptManager : MonoBehaviour
{
	public AdvancedDoorScript_Database database;

	public AudioClip locked;

	public AudioClip unlock;

	public static AdvancedDoorScriptManager Instance { get; private set; }

	private void Awake()
	{
		Instance = this;
	}

	public AudioClip GetOpenSound(DoorMaterialType doorMat)
	{
		for (int i = 0; i < database.doorTypes.Count; i++)
		{
			if (doorMat == database.doorTypes[i].doorMatType)
			{
				return database.doorTypes[i].open;
			}
		}
		return null;
	}

	public AudioClip GetCloseSound(DoorMaterialType doorMat)
	{
		for (int i = 0; i < database.doorTypes.Count; i++)
		{
			if (doorMat == database.doorTypes[i].doorMatType)
			{
				return database.doorTypes[i].close;
			}
		}
		return null;
	}
}
