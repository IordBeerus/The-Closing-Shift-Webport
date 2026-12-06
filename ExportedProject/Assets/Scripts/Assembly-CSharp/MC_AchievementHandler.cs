using UnityEngine;

public class MC_AchievementHandler : MonoBehaviour
{
	private int SaveNum;

	private int TravelNum;

	private void Start()
	{
		SaveNum = ES3.Load("JustInCase", SaveSystemManager.Instance.CurrentFile, 0);
		TravelNum = ES3.Load("Dogsbody", SaveSystemManager.Instance.CurrentFile, 0);
	}

	public void Windmills()
	{
		AchievementManager.Instance.UnlockSteamAchievement("NEW_ACHIEVEMENT_1_0");
	}

	public void Dogsbody()
	{
		TravelNum++;
		ES3.Save("Dogsbody", TravelNum, SaveSystemManager.Instance.CurrentFile);
		if (TravelNum >= 15)
		{
			AchievementManager.Instance.UnlockSteamAchievement("NEW_ACHIEVEMENT_1_1");
		}
	}

	public void JustInCase()
	{
		SaveNum++;
		ES3.Save("JustInCase", SaveNum, SaveSystemManager.Instance.CurrentFile);
		if (SaveNum >= 10)
		{
			AchievementManager.Instance.UnlockSteamAchievement("NEW_ACHIEVEMENT_1_2");
		}
	}

	public void BadEnding()
	{
		AchievementManager.Instance.UnlockSteamAchievement("NEW_ACHIEVEMENT_1_3");
	}

	public void GoodEnding()
	{
		AchievementManager.Instance.UnlockSteamAchievement("NEW_ACHIEVEMENT_1_4");
	}

	public void ThePark()
	{
		AchievementManager.Instance.UnlockSteamAchievement("NEW_ACHIEVEMENT_1_6");
	}
}
