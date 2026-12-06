using UnityEngine;

public class WH_AchievementHandler : MonoBehaviour
{
	private int die10Times;

	private int talkToRinas;

	public static WH_AchievementHandler Instance;

	private void Awake()
	{
		Instance = this;
	}

	private void Start()
	{
		die10Times = ES3.Load("Die10Times", "Achievement.es3", 0);
		talkToRinas = ES3.Load("TalkToAllRinas", "Achievement.es3", 0);
	}

	public void Die10Times()
	{
		die10Times++;
		ES3.Save("Die10Times", die10Times, "Achievement.es3");
		if (die10Times >= 10)
		{
			AchievementManager.Instance.UnlockSteamAchievement("NEW_ACHIEVEMENT_1_2");
		}
	}

	public void TalkToAllRinas()
	{
		talkToRinas++;
		ES3.Save("TalkToAllRinas", talkToRinas, "Achievement.es3");
		if (talkToRinas >= 12)
		{
			AchievementManager.Instance.UnlockSteamAchievement("NEW_ACHIEVEMENT_1_4");
		}
	}
}
