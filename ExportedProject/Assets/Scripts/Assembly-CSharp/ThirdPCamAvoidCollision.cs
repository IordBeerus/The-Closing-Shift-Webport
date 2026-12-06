using UnityEngine;

public class ThirdPCamAvoidCollision : MonoBehaviour
{
	public HFPS_GameManager gameManager;

	public Transform player;

	public Transform camDefaultPos;

	public float camOffset = 0.25f;

	public LayerMask detectionLayer;

	private float camDist;

	private RaycastHit hit;

	private void Start()
	{
		camDist = Vector3.Distance(player.position, camDefaultPos.position);
		gameManager = Singleton<HFPS_GameManager>.Instance;
	}

	private void Update()
	{
		if (!gameManager.isPlayerLocked)
		{
			if (Physics.Linecast(player.position, camDefaultPos.position, out hit, detectionLayer))
			{
				base.transform.localPosition = new Vector3(0f, 0f, camDist - Vector3.Distance(player.position, hit.point) + camOffset);
			}
			else
			{
				base.transform.localPosition = Vector3.zero;
			}
		}
	}
}
