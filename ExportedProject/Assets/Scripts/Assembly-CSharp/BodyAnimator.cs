using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;

public class BodyAnimator : MonoBehaviour
{
	private HFPS_GameManager gameManager;

	private PlayerController controller;

	public Animator anim;

	private Transform cam;

	[Header("Main")]
	public static BodyAnimator Instance;

	public Transform MiddleSpine;

	public LayerMask InvisibleMask;

	public float TurnSmooth;

	public float AdjustSmooth;

	public float OverrideSmooth;

	public float BackOverrideSmooth;

	[Header("Right Strafe")]
	public float RightAngle;

	public float UpRightAngle;

	public float BackRightAngle;

	[Header("Left Strafe")]
	public float LeftAngle;

	public float UpLeftAngle;

	public float BackLeftAngle;

	[Header("Misc")]
	public bool enableShadows = true;

	public bool visibleToCamera = true;

	public bool proneDisableBody;

	[Header("Body Adjustment")]
	[Space(10f)]
	public Vector3 originalOffset;

	[Space(5f)]
	public Vector3 runningOffset;

	[Space(5f)]
	public Vector3 crouchOffset;

	[Space(5f)]
	public Vector3 jumpOffset;

	[Space(5f)]
	public Vector3 proneOffset;

	[Space(5f)]
	public Vector3 turnOffset;

	[Space(10f)]
	public Vector3 bodyAngle;

	[Space(5f)]
	public Vector2 spineMaxRotation;

	private Vector3 localEuler;

	private float tempArmsWeight;

	private float mouseRotation;

	private float inputX;

	private float inputY;

	private float spineAngle;

	private bool m_fwd;

	private bool m_bwd;

	private bool m_lt;

	private bool m_rt;

	private Vector3 yRotation;

	private bool waitFixed;

	[Header("Arms")]
	[HideInInspector]
	public AM_Inventory inventory;

	public string armsFLashlightAnimation = "HoldFlashlight";

	public string armsHaraeAnimation = "HoldHarae";

	private void Awake()
	{
		Instance = this;
		gameManager = Object.FindObjectOfType<HFPS_GameManager>();
		controller = base.transform.root.gameObject.GetComponentInChildren<PlayerController>();
		cam = base.transform.root.gameObject.GetComponentInChildren<ScriptManager>().MainCameraBlur.transform;
		anim = GetComponent<Animator>();
	}

	private void Start()
	{
		inventory = AM_Inventory.Instance;
		anim.SetBool("Idle", value: true);
		localEuler = base.transform.localEulerAngles;
		originalOffset = base.transform.localPosition;
		if (!enableShadows)
		{
			SkinnedMeshRenderer[] componentsInChildren = base.gameObject.GetComponentsInChildren<SkinnedMeshRenderer>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].shadowCastingMode = ShadowCastingMode.Off;
			}
		}
		if (!visibleToCamera)
		{
			SkinnedMeshRenderer[] componentsInChildren = base.gameObject.GetComponentsInChildren<SkinnedMeshRenderer>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].gameObject.layer = InvisibleMask;
			}
		}
	}

	private void CustomUpdate()
	{
		if (inventory.isUsingFlashlight)
		{
			anim.SetBool(armsFLashlightAnimation, value: true);
		}
		else
		{
			anim.SetBool(armsFLashlightAnimation, value: false);
		}
		if (inventory.isUsingHarae)
		{
			anim.SetBool(armsHaraeAnimation, value: true);
		}
		else
		{
			anim.SetBool(armsHaraeAnimation, value: false);
		}
	}

	private void Update()
	{
		CustomUpdate();
		mouseRotation = Input.GetAxis("Mouse X");
		m_fwd = Input.GetKey(controller.ForwardKey);
		m_bwd = Input.GetKey(controller.BackwardKey);
		m_lt = Input.GetKey(controller.LeftKey);
		m_rt = Input.GetKey(controller.RightKey);
		inputX = controller.inputX;
		inputY = controller.inputY;
		if (controller.controllable)
		{
			if (!waitFixed)
			{
				StartCoroutine(WaitAfterControllable());
			}
			else
			{
				if (controller.run && controller.state != 1 && controller.velMagnitude > 0.2f && Input.GetKey(controller.ForwardKey))
				{
					base.transform.localPosition = Vector3.Lerp(base.transform.localPosition, runningOffset, Time.deltaTime * AdjustSmooth);
				}
				else if (!controller.IsGrounded())
				{
					base.transform.localPosition = Vector3.Lerp(base.transform.localPosition, jumpOffset, Time.deltaTime * AdjustSmooth);
				}
				else if (controller.state == 1)
				{
					base.transform.localPosition = Vector3.Lerp(base.transform.localPosition, crouchOffset, Time.deltaTime * AdjustSmooth);
				}
				else if (controller.state == 2)
				{
					base.transform.localPosition = Vector3.Lerp(base.transform.localPosition, proneOffset, Time.deltaTime * AdjustSmooth);
				}
				else if ((m_lt && !m_fwd && !m_bwd) || (m_rt && !m_fwd && !m_bwd))
				{
					base.transform.localPosition = Vector3.Lerp(base.transform.localPosition, turnOffset, Time.deltaTime * AdjustSmooth);
				}
				else
				{
					base.transform.localPosition = Vector3.Lerp(base.transform.localPosition, originalOffset, Time.deltaTime * AdjustSmooth);
				}
				if (controller.velMagnitude > 0.2f)
				{
					if (m_rt)
					{
						if (m_rt && !m_fwd && !m_bwd)
						{
							localEuler.y = Mathf.Lerp(localEuler.y, RightAngle, Time.deltaTime * TurnSmooth);
						}
						else if (m_rt && m_fwd && !m_bwd)
						{
							localEuler.y = Mathf.Lerp(localEuler.y, UpRightAngle, Time.deltaTime * TurnSmooth);
						}
						else if (m_rt && !m_fwd && m_bwd)
						{
							localEuler.y = Mathf.Lerp(localEuler.y, BackRightAngle, Time.deltaTime * TurnSmooth);
						}
					}
					if (m_lt)
					{
						if (m_lt && !m_fwd && !m_bwd)
						{
							localEuler.y = Mathf.Lerp(localEuler.y, LeftAngle, Time.deltaTime * TurnSmooth);
						}
						else if (m_lt && m_fwd && !m_bwd)
						{
							localEuler.y = Mathf.Lerp(localEuler.y, UpLeftAngle, Time.deltaTime * TurnSmooth);
						}
						else if (m_lt && !m_fwd && m_bwd)
						{
							localEuler.y = Mathf.Lerp(localEuler.y, BackLeftAngle, Time.deltaTime * TurnSmooth);
						}
					}
				}
				if (!m_rt && !m_lt)
				{
					localEuler.y = Mathf.Lerp(localEuler.y, 0f, Time.deltaTime * TurnSmooth);
				}
				if (!controller.IsGrounded())
				{
					anim.SetBool("isJumping", value: true);
					anim.SetBool("Idle", value: false);
					tempArmsWeight = Mathf.Lerp(tempArmsWeight, 1f, Time.deltaTime * OverrideSmooth);
				}
				else
				{
					if (!controller.MoveKeyPressed())
					{
						anim.SetBool("Idle", value: true);
					}
					anim.SetBool("isJumping", value: false);
					tempArmsWeight = Mathf.Lerp(tempArmsWeight, 0f, Time.deltaTime * BackOverrideSmooth);
					if (controller.controllable && gameManager.IsEnabled<MouseLook>())
					{
						if (mouseRotation > 0.1f)
						{
							anim.SetBool("TurningRight", value: true);
							anim.SetBool("TurningLeft", value: false);
						}
						else if (mouseRotation < -0.1f)
						{
							anim.SetBool("TurningRight", value: false);
							anim.SetBool("TurningLeft", value: true);
						}
						else if (mouseRotation == 0f)
						{
							anim.SetBool("TurningRight", value: false);
							anim.SetBool("TurningLeft", value: false);
						}
					}
					else
					{
						anim.SetBool("TurningRight", value: false);
						anim.SetBool("TurningLeft", value: false);
					}
					if (controller.velMagnitude > 0.2f)
					{
						anim.SetBool("Idle", value: false);
						anim.SetBool("Run", controller.run);
					}
					else
					{
						anim.SetBool("Run", value: false);
						inputY = 0f;
					}
				}
				anim.SetBool("Crouch", controller.state == 1 || controller.state == 2);
				if (controller.velMagnitude > 0.2f)
				{
					if (m_fwd || m_bwd)
					{
						anim.SetBool("MoveForward", m_fwd);
						anim.SetBool("MoveBackward", m_bwd);
					}
					else if (m_lt || m_rt)
					{
						anim.SetBool("MoveForward", value: true);
						anim.SetBool("MoveBackward", value: false);
					}
					else
					{
						anim.SetBool("MoveForward", value: false);
						anim.SetBool("MoveBackward", value: false);
					}
				}
				else
				{
					anim.SetBool("MoveForward", value: false);
					anim.SetBool("MoveBackward", value: false);
				}
			}
		}
		else
		{
			waitFixed = false;
			anim.SetBool("MoveForward", value: false);
			anim.SetBool("MoveBackward", value: false);
			anim.SetBool("TurningRight", value: false);
			anim.SetBool("TurningLeft", value: false);
			anim.SetBool("Run", value: false);
			if (controller.IsGrounded())
			{
				tempArmsWeight = Mathf.Lerp(tempArmsWeight, 0f, Time.deltaTime * BackOverrideSmooth);
				anim.SetBool("isJumping", value: false);
				anim.SetBool("Idle", value: true);
				if (controller.state == 0)
				{
					base.transform.localPosition = Vector3.Lerp(base.transform.localPosition, originalOffset, Time.deltaTime * AdjustSmooth);
				}
			}
			else
			{
				anim.SetBool("isJumping", value: true);
			}
			localEuler.y = Mathf.Lerp(localEuler.y, 0f, Time.deltaTime * TurnSmooth);
		}
		if (proneDisableBody)
		{
			if ((double)base.transform.localPosition.y <= (double)proneOffset.y + 0.1 && (double)base.transform.localPosition.z <= (double)proneOffset.z + 0.1)
			{
				SkinnedMeshRenderer[] componentsInChildren = base.gameObject.GetComponentsInChildren<SkinnedMeshRenderer>();
				for (int i = 0; i < componentsInChildren.Length; i++)
				{
					componentsInChildren[i].enabled = false;
				}
			}
			else
			{
				SkinnedMeshRenderer[] componentsInChildren = base.gameObject.GetComponentsInChildren<SkinnedMeshRenderer>();
				for (int i = 0; i < componentsInChildren.Length; i++)
				{
					componentsInChildren[i].enabled = true;
				}
			}
		}
		else
		{
			SkinnedMeshRenderer[] componentsInChildren = base.gameObject.GetComponentsInChildren<SkinnedMeshRenderer>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].enabled = true;
			}
		}
		anim.SetLayerWeight(anim.GetLayerIndex("Arms Layer"), tempArmsWeight);
		base.transform.localEulerAngles = localEuler + bodyAngle;
		Vector3 vector = base.transform.InverseTransformPoint(cam.position);
		spineAngle = Mathf.RoundToInt(Mathf.Atan2(vector.x, vector.z) * 57.29578f);
		spineAngle = Mathf.Clamp(spineAngle, spineMaxRotation.x, spineMaxRotation.y);
		yRotation = new Vector3(MiddleSpine.localEulerAngles.x, spineAngle, MiddleSpine.localEulerAngles.z);
	}

	private IEnumerator WaitAfterControllable()
	{
		yield return new WaitForFixedUpdate();
		waitFixed = true;
	}

	private void LateUpdate()
	{
		MiddleSpine.localRotation = Quaternion.Euler(yRotation);
		anim.transform.localPosition = Vector3.zero;
	}
}
