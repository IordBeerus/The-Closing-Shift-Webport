using UnityEngine;

[RequireComponent(typeof(Animator))]
public class NPCLookAt : MonoBehaviour
{
	public Transform head;

	public Vector3 lookAtTargetPosition;

	public float lookAtCoolTime = 0.2f;

	public float lookAtHeatTime = 0.2f;

	public bool looking = true;

	private Vector3 lookAtPosition;

	private Animator animator;

	private float lookAtWeight;

	private void Start()
	{
		if (!head)
		{
			Debug.LogError("No head transform - LookAt disabled");
			base.enabled = false;
		}
		else
		{
			animator = GetComponent<Animator>();
			lookAtTargetPosition = head.position + base.transform.forward;
			lookAtPosition = lookAtTargetPosition;
		}
	}

	private void OnAnimatorIK(int layerIndex)
	{
		lookAtTargetPosition.y = head.position.y;
		float num = (looking ? 1f : 0f);
		Vector3 current = lookAtPosition - head.position;
		Vector3 target = lookAtTargetPosition - head.position;
		current = Vector3.RotateTowards(current, target, 6.28f * Time.deltaTime, float.PositiveInfinity);
		lookAtPosition = head.position + current;
		float num2 = ((num > lookAtWeight) ? lookAtHeatTime : lookAtCoolTime);
		lookAtWeight = Mathf.MoveTowards(lookAtWeight, num, Time.deltaTime / num2);
		animator.SetLookAtWeight(lookAtWeight, 0.2f, 0.5f, 0.7f, 0.5f);
		animator.SetLookAtPosition(lookAtPosition);
	}
}
