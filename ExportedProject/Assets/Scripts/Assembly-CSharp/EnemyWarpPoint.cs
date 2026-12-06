using UnityEngine;

public class EnemyWarpPoint : MonoBehaviour
{
	public Enemy_AI enemy;

	public Transform warpPt;

	public static EnemyWarpPoint Instance;

	private void Awake()
	{
		Instance = this;
	}

	private void Update()
	{
		base.transform.LookAt(enemy.transform.position);
		base.transform.localEulerAngles = new Vector3(0f, base.transform.localEulerAngles.y, 0f);
	}
}
