using UnityEngine;

public class AnxietySystem_Light : MonoBehaviour
{
	private float level;

	private float playerDist;

	private AnxietySystem master;

	private HFPS_GameManager gameManager;

	private Light lite;

	private Vector3 dir;

	private bool inLight;

	private void Start()
	{
		master = AnxietySystem.Instance;
		gameManager = Singleton<HFPS_GameManager>.Instance;
		lite = GetComponent<Light>();
	}

	private void Update()
	{
		playerDist = Vector3.Distance(base.transform.position, gameManager.Player.transform.position);
		dir = gameManager.Player.transform.position - base.transform.position;
		if (inLight)
		{
			master.inLight = false;
			inLight = false;
		}
		if (playerDist < lite.range * 0.8f && Physics.Raycast(base.transform.position, dir, out var hitInfo, lite.range, master.litRayMask) && hitInfo.collider.gameObject.layer == master.playerLayer)
		{
			master.inLight = true;
			inLight = true;
		}
	}
}
