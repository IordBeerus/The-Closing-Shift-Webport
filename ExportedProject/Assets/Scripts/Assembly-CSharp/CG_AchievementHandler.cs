using UnityEngine;

public class CG_AchievementHandler : MonoBehaviour
{
	private int peekNum;

	private int patronCollectNum;

	public static CG_AchievementHandler Instance;

	private PatronCardManager patronManager;

	private void Awake()
	{
		Instance = this;
	}

	private void Start()
	{
		peekNum = ES3.Load("Paranoia", "Patrons.es3", 0);
		patronCollectNum = ES3.Load("Collector", "Patrons.es3", 0);
		patronManager = PatronCardManager.Instance;
	}

	public void Collector()
	{
		patronCollectNum++;
		ES3.Save("Collector", patronCollectNum, "Patrons.es3");
	}

	public void Ending()
	{
		AchievementManager.Instance.UnlockSteamAchievement("NEW_ACHIEVEMENT_1_1");
	}

	public void DeliveryPackage()
	{
		AchievementManager.Instance.UnlockSteamAchievement("NEW_ACHIEVEMENT_1_2");
	}

	public void TheHouse()
	{
		AchievementManager.Instance.UnlockSteamAchievement("NEW_ACHIEVEMENT_1_3");
	}

	public void HitoikiNursingHome()
	{
		AchievementManager.Instance.UnlockSteamAchievement("NEW_ACHIEVEMENT_1_4");
	}

	public void Paranoia()
	{
		peekNum++;
		ES3.Save("Paranoia", peekNum, "Patrons.es3");
		if (peekNum >= 3)
		{
			AchievementManager.Instance.UnlockSteamAchievement("NEW_ACHIEVEMENT_1_5");
		}
	}
}
