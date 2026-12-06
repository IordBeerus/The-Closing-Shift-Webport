using System;
using System.Collections;
using UnityEngine;

public class FieldOfView : MonoBehaviour
{
	public float viewRadius;

	[Range(0f, 360f)]
	public float viewAngle;

	public float offsetHeight = 0.5f;

	public string targetTag = "Player";

	public LayerMask targetMask;

	public LayerMask obstacleMask;

	public LayerMask lowerObstacleMask;

	[Header("Visual Debug")]
	public GameObject hittingGO;

	public bool visualizeDebug;

	[Header("Debug")]
	public bool canSeePlayer;

	public Transform visibleTarget;

	private Coroutine co;

	private void Update()
	{
		if (co == null)
		{
			co = StartCoroutine(FindTargetsWithDelay(0.2f));
		}
	}

	private IEnumerator FindTargetsWithDelay(float Delay)
	{
		yield return new WaitForSeconds(Delay);
		FindVisibleTargets();
		co = null;
	}

	private void FindVisibleTargets()
	{
		canSeePlayer = false;
		visibleTarget = null;
		Collider[] array = Physics.OverlapSphere(base.transform.position + base.transform.up * offsetHeight, viewRadius, targetMask);
		for (int i = 0; i < array.Length; i++)
		{
			Transform transform = array[i].transform;
			Vector3 normalized = (transform.position + Vector3.up - base.transform.position).normalized;
			if (!(Vector3.Angle(base.transform.forward, normalized) < viewAngle / 2f))
			{
				continue;
			}
			float num = Vector3.Distance(base.transform.position, transform.position);
			if (!Physics.Raycast(new Ray(base.transform.position + base.transform.up * offsetHeight, normalized), out var hitInfo, num, obstacleMask))
			{
				visibleTarget = transform;
				if (transform.CompareTag(targetTag) && num < viewRadius)
				{
					if (visualizeDebug)
					{
						Debug.DrawLine(base.transform.position + base.transform.up * offsetHeight, transform.position, Color.green, 0.1f);
					}
					canSeePlayer = true;
				}
			}
			else if (visualizeDebug)
			{
				hittingGO = hitInfo.collider.gameObject;
				Debug.DrawLine(base.transform.position + base.transform.up * offsetHeight, transform.position, Color.red, 0.1f);
			}
		}
	}

	public Vector3 DirFromAngle(float angleInDegrees, bool angleIsGlobal)
	{
		if (!angleIsGlobal)
		{
			angleInDegrees += base.transform.eulerAngles.y;
		}
		return new Vector3(Mathf.Sin(angleInDegrees * ((float)Math.PI / 180f)), 0f, Mathf.Cos(angleInDegrees * ((float)Math.PI / 180f)));
	}
}
