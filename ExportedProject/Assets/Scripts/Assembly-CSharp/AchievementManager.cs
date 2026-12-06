using Steamworks;
using UnityEngine;

public class AchievementManager : MonoBehaviour
{
	public bool DisableAchievements;

	[Space]
	public string LockAchievementName = "NEW_ACHIEVEMENT_1_";

	public static AchievementManager Instance;

	private void Awake()
	{
		Instance = this;
	}

	public void UnlockSteamAchievement(string ID)
	{
		if (!SteamManager.Initialized)
		{
			return;
		}
		if (!DisableAchievements && !TestSteamAchievement(ID))
		{
			SteamUserStats.SetAchievement(ID);
			SteamUserStats.StoreStats();
		}
	}

	private bool TestSteamAchievement(string ID)
	{
		bool pbAchieved = false;
		SteamUserStats.GetAchievement(ID, out pbAchieved);
		return pbAchieved;
	}

	private void LockAchievement()
	{
		if (!SteamManager.Initialized)
		{
			return;
		}
		SteamUserStats.ClearAchievement(LockAchievementName);
		SteamUserStats.StoreStats();
	}
}
