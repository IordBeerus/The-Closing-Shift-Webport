using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class EndingTrigger : MonoBehaviour
{
	public Hanako_BossMode BossHanako;

	public UnityEvent Ending1;

	[Space]
	public UnityEvent Ending2N3;

	public GameObject ending2n3Portal;

	public float spawnPortalTimer = 10f;

	private AM_Inventory inventory;

	private void Start()
	{
		inventory = AM_Inventory.Instance;
	}

	public void EndingTriggered()
	{
		HS_AchievementHandler.Instance.CompleteWithoutBandage();
		if (inventory.FindItemInInventory("Omamori") != -1)
		{
			Ending2N3.Invoke();
			StartCoroutine(SpawnPortalWithDelay());
		}
		else
		{
			Ending1.Invoke();
		}
	}

	private IEnumerator SpawnPortalWithDelay()
	{
		yield return new WaitForSeconds(spawnPortalTimer);
		ending2n3Portal.transform.position = BossHanako.transform.position + Vector3.up;
		ending2n3Portal.gameObject.SetActive(value: true);
	}
}
