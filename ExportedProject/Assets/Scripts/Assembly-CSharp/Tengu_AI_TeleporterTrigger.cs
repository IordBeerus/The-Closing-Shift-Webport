using UnityEngine;

public class Tengu_AI_TeleporterTrigger : MonoBehaviour
{
	public Transform spawnPoint;

	private Tengu_AI tengu;

	private void Start()
	{
		tengu = Tengu_AI.TenguInstance;
	}

	public void PlayerEnteredTrigger()
	{
		tengu.TriggeredFlickeringLight(spawnPoint);
	}
}
