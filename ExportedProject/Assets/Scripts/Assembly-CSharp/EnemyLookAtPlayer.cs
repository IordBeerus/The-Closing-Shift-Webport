using UnityEngine;

public class EnemyLookAtPlayer : MonoBehaviour
{
	[TextArea]
	public string description = "attach this script on the neck.";

	public Transform target;

	public bool dontFacePlayer;

	public bool stopScript;

	public bool YRotOnly;

	public bool alwaysFace;

	public bool parentToDummies;

	public bool setRotA = true;

	public Quaternion rotOffsetA;

	public bool setRotB = true;

	public Quaternion rotOffsetB;

	public FieldOfView fovScript;

	[Space]
	public float clamp = 60f;

	public float lookSpd = 4f;

	public float returnlookSpd = 0.5f;

	public float enableDistance = 7f;

	public float heightOffset;

	public Transform followPivot;

	public Transform defaultPivot;

	public Transform neckBone;

	public Transform headBone;

	private float angle;

	private Transform dummyAPivot;

	private Transform dummyBPivot;

	private Transform brokenNeck;

	public void GetRotForA()
	{
		rotOffsetA = brokenNeck.localRotation;
	}

	public void GetRotForB()
	{
		rotOffsetB = brokenNeck.localRotation;
	}

	private void Start()
	{
		SetupPivots();
		BreakNeck();
	}

	private void SetupPivots()
	{
		neckBone = base.transform;
		headBone = base.transform.GetChild(0);
		followPivot = new GameObject("FollowPivot").transform;
		defaultPivot = new GameObject("DefaultPivot").transform;
		followPivot.transform.SetParent(neckBone);
		defaultPivot.transform.SetParent(neckBone);
		followPivot.transform.localPosition = Vector3.zero;
		defaultPivot.transform.localPosition = Vector3.zero;
		defaultPivot.transform.localRotation = Quaternion.identity;
		followPivot.transform.localRotation = Quaternion.identity;
		dummyAPivot = new GameObject("Pivot").transform;
		dummyBPivot = new GameObject("Pivot").transform;
		dummyAPivot.transform.SetParent(followPivot);
		dummyBPivot.transform.SetParent(defaultPivot);
		dummyAPivot.transform.localPosition = Vector3.forward * 2f;
		dummyBPivot.transform.localPosition = Vector3.forward * 2f;
		dummyAPivot.transform.localRotation = Quaternion.identity;
		dummyBPivot.transform.localRotation = Quaternion.identity;
	}

	private void BreakNeck()
	{
		brokenNeck = Object.Instantiate(defaultPivot, neckBone);
		brokenNeck.name = "SeveredHeadParent";
		headBone.parent = brokenNeck;
		brokenNeck.localPosition = followPivot.localPosition;
		brokenNeck.localRotation = Quaternion.identity;
	}

	private void Update()
	{
		if (brokenNeck == null)
		{
			BreakNeck();
		}
		brokenNeck.localPosition = Vector3.up * heightOffset;
		DummyA();
		angle = Quaternion.Angle(followPivot.rotation, defaultPivot.rotation);
		if (!stopScript)
		{
			if (!dontFacePlayer && target != null)
			{
				if (TargetDist() < enableDistance)
				{
					if (!parentToDummies)
					{
						if (angle < clamp)
						{
							HeadFollowDummyA();
						}
						else
						{
							HeadFollowDummyB();
						}
					}
					else if (fovScript.canSeePlayer)
					{
						HeadFollowDummyA();
					}
					else
					{
						HeadFollowDummyB();
					}
				}
				else
				{
					HeadFollowDummyB();
				}
			}
			else if (dontFacePlayer)
			{
				HeadFollowDummyB();
			}
			else if (alwaysFace)
			{
				HeadFollowDummyA();
			}
		}
		Debug.DrawLine(followPivot.position, followPivot.GetChild(0).position, Color.blue);
	}

	private float TargetDist()
	{
		if (target != null)
		{
			return Vector3.Distance(base.transform.position, target.position);
		}
		return enableDistance;
	}

	private void DummyA()
	{
		if (!(target == null))
		{
			if (YRotOnly)
			{
				Vector3 forward = target.position - followPivot.position;
				forward.x = 0f;
				forward.z = 0f;
				Quaternion b = Quaternion.LookRotation(forward);
				Quaternion rotation = followPivot.rotation;
				followPivot.rotation = Quaternion.Slerp(rotation, b, Time.deltaTime * lookSpd);
			}
			else
			{
				Quaternion b2 = Quaternion.LookRotation(target.position - followPivot.position);
				Quaternion rotation2 = followPivot.rotation;
				followPivot.rotation = Quaternion.Slerp(rotation2, b2, Time.deltaTime * lookSpd);
			}
		}
	}

	private void HeadFollowDummyA()
	{
		if (!parentToDummies)
		{
			Quaternion b = Quaternion.LookRotation(dummyAPivot.position - base.transform.position);
			Quaternion rotation = brokenNeck.rotation;
			brokenNeck.rotation = Quaternion.Slerp(rotation, b, Time.deltaTime * lookSpd);
			return;
		}
		brokenNeck.parent = followPivot;
		if (!setRotA)
		{
			brokenNeck.transform.localRotation = rotOffsetA;
		}
	}

	private void HeadFollowDummyB()
	{
		if (!parentToDummies)
		{
			Quaternion b = Quaternion.LookRotation(dummyBPivot.position - base.transform.position);
			Quaternion rotation = brokenNeck.rotation;
			brokenNeck.rotation = Quaternion.Slerp(rotation, b, Time.deltaTime * returnlookSpd);
			return;
		}
		brokenNeck.parent = defaultPivot;
		if (!setRotA)
		{
			brokenNeck.transform.localRotation = rotOffsetB;
		}
	}

	public void Disable()
	{
		dontFacePlayer = true;
	}

	public void Enable()
	{
		dontFacePlayer = false;
	}

	public void DisableScript()
	{
		stopScript = true;
	}

	public void EnableScript()
	{
		stopScript = false;
	}

	public void EnableAlwaysFace()
	{
		alwaysFace = true;
	}

	public void DisableAlwaysFace()
	{
		alwaysFace = false;
	}
}
