using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class PlayerStamina : MonoBehaviour
{
	public Enemy_AI enemy;

	private PlayerController playerController;

	private HFPS_GameManager gameManager;

	public Image staminaBar;

	public float depleteSpd = 0.2f;

	public float regenSpd = 0.25f;

	[Space]
	public float chaseDepleteSpd = 0.1f;

	public float chaseRegenSpd = 0.4f;

	private Coroutine tempDisable;

	private bool chased;

	private void Start()
	{
		playerController = Singleton<PlayerController>.Instance;
		gameManager = Singleton<HFPS_GameManager>.Instance;
	}

	private void Update()
	{
		if (gameManager.inventoryOpen || gameManager.PlayerDeadPanel.activeSelf || gameManager.isPaused)
		{
			staminaBar.transform.parent.gameObject.SetActive(value: false);
		}
		else
		{
			staminaBar.transform.parent.gameObject.SetActive(value: true);
		}
		if (staminaBar.fillAmount == 1f)
		{
			staminaBar.transform.parent.gameObject.SetActive(value: false);
		}
		else
		{
			staminaBar.transform.parent.gameObject.SetActive(value: true);
		}
		if (playerController.canRun && playerController.run && staminaBar.fillAmount >= 0f)
		{
			if (!chased)
			{
				staminaBar.fillAmount -= Time.deltaTime * depleteSpd;
			}
			else
			{
				staminaBar.fillAmount -= Time.deltaTime * chaseDepleteSpd;
			}
		}
		else if (playerController.canRun && !playerController.run)
		{
			if (!chased)
			{
				staminaBar.fillAmount += Time.deltaTime * regenSpd;
			}
			if (chased)
			{
				staminaBar.fillAmount += Time.deltaTime * chaseRegenSpd;
			}
		}
		if (staminaBar.fillAmount <= 0f)
		{
			playerController.run = false;
			if (tempDisable == null)
			{
				tempDisable = StartCoroutine(RunTemporaryDisable());
			}
		}
		if (enemy != null)
		{
			_ = enemy.gameObject.activeSelf;
		}
	}

	private IEnumerator RunTemporaryDisable()
	{
		playerController.canRun = false;
		yield return new WaitForSeconds(2f);
		playerController.canRun = true;
		tempDisable = null;
	}
}
