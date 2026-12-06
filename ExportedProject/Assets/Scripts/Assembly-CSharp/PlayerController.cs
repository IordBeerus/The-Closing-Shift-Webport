using System.Collections;
using System.Collections.Generic;
using ThunderWire.Helpers;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Footsteps))]
public class PlayerController : Singleton<PlayerController>
{
	[Header("Main Setup")]
	public CharacterController controller;

	public ScriptManager scriptManager;

	private ItemSwitcher switcher;

	private InputController inputManager;

	private HealthManager hm;

	private Footsteps footsteps;

	private Rigidbody rb;

	private HFPS_GameManager gameManager;

	private RandomHelper rand = new RandomHelper();

	[Header("Movement Speed")]
	public bool smoothMovement;

	public float walkSpeed = 4f;

	public float runningSpeed = 7f;

	public float crouchSpeed = 2f;

	public float proneSpeed = 1f;

	public float inWaterSpeed = 2f;

	public float inWaterJumpSpeed = 5f;

	public float jumpSpeed = 7f;

	public float climbSpeed = 1.5f;

	public float climbRate = 0.5f;

	public float pushSpeed = 0.2f;

	public float startWalkSpeed = 2f;

	public float stopWalkSpeed = 2.2f;

	public int stateTransitionSpeed = 3;

	[Header("Player")]
	public float baseGravity = 24f;

	public float fallDamageMultiplier = 5f;

	public float standFallTreshold = 8f;

	public float crouchFallTreshold = 4f;

	public float slideLimit = 45f;

	public float groundCheckOffset;

	public bool airControl;

	[Header("Custom modifiers")]
	public bool fallDamage = true;

	public bool fallCamEffect;

	public bool headbob = true;

	public LayerMask ignoreItemLayer;

	public float camNormalHeight = 0.9f;

	public float camCrouchHeight = 0.15f;

	private float camProneHeight = -0.4f;

	private float rayDistance;

	public float gravity = 24f;

	private float fallingDamageThreshold;

	private float fallDistance;

	private float slideSpeed = 8f;

	private float antiBumpFactor = 0.75f;

	private float antiBunnyHopFactor = 1f;

	private float spamWaitTime = 0.5f;

	private bool antiSpam;

	public bool sliding;

	private bool falling;

	[Header("Animations Camera")]
	public Animation cameraAnimations;

	[SerializeField]
	private string runAnimation = "CameraRun";

	[Range(0f, 5f)]
	public float runAnimSpeed;

	[SerializeField]
	private string walkAnimation = "CameraWalk";

	[Range(0f, 5f)]
	public float walkAnimSpeed;

	[SerializeField]
	private string idleAnimation = "CameraIdle";

	[Header("Animations Arms")]
	public Animation armsAnimations;

	[SerializeField]
	private string armsRunAnimation = "ArmsRun";

	[SerializeField]
	private string armsWalkAnimation = "ArmsWalk";

	[SerializeField]
	private string armsIdleAnimation = "ArmsIdle";

	public float adjustAnimSpeed = 7f;

	[Header("In Water")]
	public ParticleSystem waterFoam;

	[HideInInspector]
	public ParticleSystem emiter;

	[Header("Other")]
	public LayerMask checkDistanceMask;

	public Transform playerWeapGO;

	public Transform cameraGO;

	public Transform fallEffect;

	public Transform fallEffectWeap;

	public AudioSource aSource;

	[HideInInspector]
	public int state;

	[HideInInspector]
	public bool onLadder;

	[HideInInspector]
	private Vector3 moveDirection = Vector3.zero;

	public bool run;

	public bool canRun = true;

	public bool canJump = true;

	[HideInInspector]
	public bool grounded;

	[HideInInspector]
	public bool controllable = true;

	[HideInInspector]
	public float speed;

	[HideInInspector]
	public float velMagnitude;

	private RaycastHit hit;

	private bool useLadder = true;

	private float playTime;

	private float climbDownThreshold = -0.4f;

	private float highestPoint;

	private int jumpTimer;

	private Vector3 climbDirection = Vector3.up;

	private Vector3 lateralMove = Vector3.zero;

	private Vector3 ladderMovement = Vector3.zero;

	private Vector3 contactPoint;

	private Vector3 currentPosition;

	private Vector3 lastPosition;

	[HideInInspector]
	public KeyCode ForwardKey;

	[HideInInspector]
	public KeyCode BackwardKey;

	[HideInInspector]
	public KeyCode LeftKey;

	[HideInInspector]
	public KeyCode RightKey;

	private KeyCode JumpKey;

	private KeyCode RunKey;

	private KeyCode CrouchKey;

	private KeyCode ProneKey;

	private KeyCode ZoomKey;

	[HideInInspector]
	public float inputY;

	[HideInInspector]
	public float inputX;

	[HideInInspector]
	public Animation headbobAnim;

	[Header("Third person settings")]
	public bool thirdPerson = true;

	public ThirdPCamAvoidCollision camAvoid;

	public Transform camOffsetPar;

	public GameObject playerMesh;

	public GameObject playerBag;

	[Header("On Crouch")]
	public List<GameObject> hidingMeshes;

	[Header("WalkHome Properties")]
	public float HaraeWalkSpd = 1.5f;

	public Image stumbleBar;

	public Image leftClickOn;

	public Image leftClickOff;

	public float decreaseSpd = 0.005f;

	public float increaseSpd = 0.1f;

	public AudioClip stumbleSfx;

	public AudioClip getUpSfx;

	private bool panicStumbled;

	private bool panicSlipped;

	private bool playerUnstumble;

	private bool playStumbleSound;

	private bool unstumble;

	private bool showStumbleBar;

	private AnxietySystem anxietySystem;

	private Coroutine stumbleCo;

	private Coroutine stumbleCdCo;

	private AudioSource playerDamageAS;

	private AM_Inventory inventory;

	private InputController input;

	private bool haraeSwitch;

	private float defaultWalkSpd;

	private BodyAnimator bodyAnim;

	private KeyCode UseKey;

	private Coroutine bodyEnableCo;

	private Coroutine clickFlickerCo;

	private void Awake()
	{
		inputManager = scriptManager.GetScript<InputController>();
		hm = GetComponent<HealthManager>();
		footsteps = GetComponent<Footsteps>();
		rb = GetComponent<Rigidbody>();
	}

	private void Start()
	{
		headbobAnim = base.transform.GetChild(0).GetComponent<Animation>();
		headbobAnim.enabled = headbob;
		rayDistance = controller.height / 2f + 1.1f;
		slideLimit = controller.slopeLimit - 0.2f;
		cameraAnimations.wrapMode = WrapMode.Loop;
		armsAnimations.wrapMode = WrapMode.Loop;
		armsAnimations.Stop();
		cameraAnimations[runAnimation].speed = runAnimSpeed;
		cameraAnimations[walkAnimation].speed = walkAnimSpeed;
		switcher = scriptManager.GetScript<ItemSwitcher>();
		anxietySystem = AnxietySystem.Instance;
		gameManager = Singleton<HFPS_GameManager>.Instance;
		playerDamageAS = base.gameObject.AddComponent<AudioSource>();
		inventory = AM_Inventory.Instance;
		defaultWalkSpd = walkSpeed;
		bodyAnim = BodyAnimator.Instance;
		input = Singleton<InputController>.Instance;
	}

	private void CheckIfUsingHarae()
	{
		if (inventory.isUsingHarae)
		{
			if (!haraeSwitch)
			{
				haraeSwitch = true;
				canRun = false;
				walkSpeed = HaraeWalkSpd;
				bodyAnim.anim.SetFloat("WalkSpeed", 0.5f);
			}
		}
		else if (haraeSwitch)
		{
			haraeSwitch = false;
			canRun = true;
			walkSpeed = defaultWalkSpd;
			bodyAnim.anim.SetFloat("WalkSpeed", 1f);
		}
	}

	private void ThirdPersonSettings()
	{
		if (thirdPerson)
		{
			camAvoid.enabled = true;
			camOffsetPar.localPosition = Vector3.forward * -2.34f;
			playerMesh.SetActive(value: true);
			playerBag.SetActive(value: true);
		}
		else
		{
			camAvoid.enabled = false;
			camOffsetPar.localPosition = Vector3.zero;
			playerMesh.SetActive(value: false);
			playerBag.SetActive(value: false);
		}
	}

	private void Update()
	{
		if (inputManager.HasInputs())
		{
			UseKey = input.GetInput("Interact");
		}
		Stumble();
		ThirdPersonSettings();
		if (hm.isDead)
		{
			gameManager.LockPlayerControls(Controller: false);
		}
		CheckIfUsingHarae();
		base.transform.SetSiblingIndex(1);
		headbobAnim.enabled = headbob;
		if ((bool)inputManager && inputManager.HasInputs())
		{
			ForwardKey = inputManager.GetInput("Forward");
			BackwardKey = inputManager.GetInput("Backward");
			LeftKey = inputManager.GetInput("Left");
			RightKey = inputManager.GetInput("Right");
			JumpKey = inputManager.GetInput("Jump");
			RunKey = inputManager.GetInput("Run");
			CrouchKey = inputManager.GetInput("Crouch");
			ProneKey = inputManager.GetInput("Prone");
			ZoomKey = inputManager.GetInput("Zoom");
		}
		velMagnitude = controller.velocity.magnitude;
		if (controllable)
		{
			if (Input.GetKey(ForwardKey))
			{
				if (smoothMovement)
				{
					inputY = InputHelper.GetKeyAxis(Axis.Forward, inputY, lerpIn: true, startWalkSpeed);
				}
				else
				{
					inputY = 1f;
				}
			}
			else if (inputY > 0f)
			{
				if (smoothMovement)
				{
					inputY = InputHelper.GetKeyAxis(Axis.Forward, inputY, lerpIn: false, stopWalkSpeed);
				}
				else
				{
					inputY = 0f;
				}
			}
			else if (Input.GetKey(BackwardKey))
			{
				if (smoothMovement)
				{
					inputY = InputHelper.GetKeyAxis(Axis.Backward, inputY, lerpIn: true, startWalkSpeed);
				}
				else
				{
					inputY = -1f;
				}
			}
			else if (inputY < 0f)
			{
				if (smoothMovement)
				{
					inputY = InputHelper.GetKeyAxis(Axis.Backward, inputY, lerpIn: false, stopWalkSpeed);
				}
				else
				{
					inputY = 0f;
				}
			}
			if (Input.GetKey(LeftKey))
			{
				if (smoothMovement)
				{
					inputX = InputHelper.GetKeyAxis(Axis.Left, inputX, lerpIn: true, startWalkSpeed);
				}
				else
				{
					inputX = -1f;
				}
			}
			else if (inputX < 0f)
			{
				if (smoothMovement)
				{
					inputX = InputHelper.GetKeyAxis(Axis.Left, inputX, lerpIn: false, stopWalkSpeed);
				}
				else
				{
					inputX = 0f;
				}
			}
			else if (Input.GetKey(RightKey))
			{
				if (smoothMovement)
				{
					inputX = InputHelper.GetKeyAxis(Axis.Right, inputX, lerpIn: true, startWalkSpeed);
				}
				else
				{
					inputX = 1f;
				}
			}
			else if (inputX > 0f)
			{
				if (smoothMovement)
				{
					inputX = InputHelper.GetKeyAxis(Axis.Right, inputX, lerpIn: false, stopWalkSpeed);
				}
				else
				{
					inputX = 0f;
				}
			}
		}
		else
		{
			inputX = 0f;
			inputY = 0f;
		}
		float num = ((inputX != 0f && inputY != 0f) ? 0.7071f : 1f);
		if (onLadder)
		{
			LadderUpdate();
			highestPoint = base.transform.position.y;
			run = false;
			fallDistance = 0f;
			grounded = false;
			armsAnimations.CrossFade(armsIdleAnimation);
			cameraAnimations.CrossFade(idleAnimation);
			return;
		}
		if (grounded)
		{
			gravity = baseGravity;
			if (Physics.Raycast(base.transform.position, -Vector3.up, out hit, rayDistance, ignoreItemLayer))
			{
				if (Vector3.Angle(hit.normal, Vector3.up) > slideLimit)
				{
					sliding = true;
				}
				else
				{
					sliding = false;
				}
			}
			if (canRun && state == 0)
			{
				if (Input.GetKey(RunKey) && Input.GetKey(ForwardKey) && !Input.GetKey(ZoomKey) && !footsteps.inWater && controllable)
				{
					run = true;
				}
				else
				{
					run = false;
				}
			}
			if (falling)
			{
				falling = false;
				fallDistance = highestPoint - currentPosition.y;
				if (fallDistance > fallingDamageThreshold && fallDamage)
				{
					ApplyFallingDamage(fallDistance);
				}
				if (fallDistance < fallingDamageThreshold && fallDistance > 0.1f && state < 2)
				{
					footsteps.JumpLand();
				}
			}
			if (sliding)
			{
				Vector3 normal = hit.normal;
				moveDirection = new Vector3(normal.x, 0f - normal.y, normal.z);
				Vector3.OrthoNormalize(ref normal, ref moveDirection);
				moveDirection *= slideSpeed;
				sliding = false;
			}
			else
			{
				if (state == 0)
				{
					if (run)
					{
						speed = runningSpeed;
					}
					else if (Input.GetKey(ZoomKey))
					{
						speed = crouchSpeed;
					}
					else if (!footsteps.inWater)
					{
						speed = walkSpeed;
					}
					else
					{
						speed = inWaterSpeed;
					}
				}
				else if (state == 1)
				{
					speed = crouchSpeed;
					run = false;
				}
				else if (state == 2)
				{
					speed = proneSpeed;
					run = false;
				}
				moveDirection = new Vector3(inputX * num, 0f - antiBumpFactor, inputY * num);
				moveDirection = base.transform.TransformDirection(moveDirection);
				moveDirection *= speed;
				if (controllable && canJump)
				{
					if (!Input.GetKey(JumpKey))
					{
						jumpTimer++;
					}
					else if ((float)jumpTimer >= antiBunnyHopFactor)
					{
						jumpTimer = 0;
						if (state == 0)
						{
							if (!footsteps.inWater)
							{
								moveDirection.y = jumpSpeed;
							}
							else
							{
								moveDirection.y = inWaterJumpSpeed;
							}
						}
						if (state > 0 && CheckDistance() > 1.6f)
						{
							state = 0;
							StartCoroutine(AntiSpam());
						}
					}
				}
			}
		}
		else
		{
			currentPosition = base.transform.position;
			if (currentPosition.y > lastPosition.y)
			{
				highestPoint = base.transform.position.y;
				falling = true;
			}
			if (!falling)
			{
				highestPoint = base.transform.position.y;
				falling = true;
			}
			if (airControl)
			{
				moveDirection.x = inputX * speed;
				moveDirection.z = inputY * speed;
				moveDirection = base.transform.TransformDirection(moveDirection);
			}
		}
		if (grounded)
		{
			if (!run && velMagnitude > crouchSpeed)
			{
				armsAnimations[armsWalkAnimation].speed = adjustAnimSpeed;
				armsAnimations.CrossFade(armsWalkAnimation);
				cameraAnimations.CrossFade(walkAnimation);
			}
			else if (run && velMagnitude > walkSpeed)
			{
				armsAnimations[armsRunAnimation].speed = adjustAnimSpeed;
				armsAnimations.CrossFade(armsRunAnimation);
				cameraAnimations.CrossFade(runAnimation);
			}
			else if (velMagnitude < crouchSpeed)
			{
				armsAnimations.CrossFade(armsIdleAnimation);
				cameraAnimations.CrossFade(idleAnimation);
			}
		}
		else
		{
			armsAnimations.CrossFade(armsIdleAnimation);
			cameraAnimations.CrossFade(idleAnimation);
			run = false;
		}
		if (!footsteps.inWater && controllable && !antiSpam)
		{
			if (Input.GetKeyDown(CrouchKey))
			{
				if (state == 0 || state == 2)
				{
					if (CheckDistance() > 1.6f)
					{
						state = 1;
						if (bodyEnableCo != null)
						{
							StopCoroutine(bodyEnableCo);
						}
						if (hidingMeshes.Count > 0)
						{
							for (int i = 0; i < hidingMeshes.Count; i++)
							{
								hidingMeshes[i].layer = LayerMask.NameToLayer("Invisible");
							}
						}
					}
				}
				else if (state > 0 && CheckDistance() > 1.6f)
				{
					state = 0;
					if (bodyEnableCo == null)
					{
						bodyEnableCo = StartCoroutine(DelayedBodyEnable());
					}
					else
					{
						StopCoroutine(bodyEnableCo);
						bodyEnableCo = StartCoroutine(DelayedBodyEnable());
					}
				}
				StartCoroutine(AntiSpam());
			}
			if (Input.GetKeyDown(ProneKey))
			{
				if (state < 2)
				{
					state = 2;
				}
				else if (state == 2 && CheckDistance() > 1.6f)
				{
					state = 0;
				}
				StartCoroutine(AntiSpam());
			}
		}
		if (state == 0)
		{
			controller.height = 1.5f;
			controller.center = new Vector3(0f, 0f, 0f);
			fallingDamageThreshold = standFallTreshold;
			if (cameraGO.localPosition.y > camNormalHeight)
			{
				cameraGO.localPosition = new Vector3(cameraGO.localPosition.x, camNormalHeight, cameraGO.localPosition.z);
			}
			else if (cameraGO.localPosition.y < camNormalHeight)
			{
				cameraGO.localPosition = new Vector3(cameraGO.localPosition.x, cameraGO.localPosition.y + Time.deltaTime * (float)stateTransitionSpeed, cameraGO.localPosition.z);
			}
		}
		else if (state == 1)
		{
			controller.height = 0.8f;
			controller.center = new Vector3(0f, -0.3f, 0f);
			fallingDamageThreshold = crouchFallTreshold;
			if (cameraGO.localPosition.y != camCrouchHeight)
			{
				if (cameraGO.localPosition.y > camCrouchHeight)
				{
					cameraGO.localPosition = new Vector3(cameraGO.localPosition.x, cameraGO.localPosition.y - Time.deltaTime * (float)stateTransitionSpeed, cameraGO.localPosition.z);
				}
				if (cameraGO.localPosition.y < camCrouchHeight)
				{
					cameraGO.localPosition = new Vector3(cameraGO.localPosition.x, cameraGO.localPosition.y + Time.deltaTime * (float)stateTransitionSpeed, cameraGO.localPosition.z);
				}
			}
		}
		else if (state == 2)
		{
			controller.height = 0.6f;
			controller.center = new Vector3(0f, -0.7f, 0f);
			fallingDamageThreshold = crouchFallTreshold;
			if (cameraGO.localPosition.y < camProneHeight)
			{
				cameraGO.localPosition = new Vector3(cameraGO.localPosition.x, camProneHeight, cameraGO.localPosition.z);
			}
			else if (cameraGO.localPosition.y > camProneHeight)
			{
				cameraGO.localPosition = new Vector3(cameraGO.localPosition.x, cameraGO.localPosition.y - Time.deltaTime * (float)(stateTransitionSpeed + 1), cameraGO.localPosition.z);
			}
		}
		moveDirection.y -= gravity * Time.deltaTime;
		grounded = (controller.Move(moveDirection * Time.deltaTime) & CollisionFlags.Below) != 0;
	}

	private IEnumerator DelayedBodyEnable()
	{
		yield return new WaitForSeconds(1f);
		if (hidingMeshes.Count > 0)
		{
			for (int i = 0; i < hidingMeshes.Count; i++)
			{
				hidingMeshes[i].layer = LayerMask.NameToLayer("Default");
			}
		}
	}

	private IEnumerator LeftClickUIFlicker()
	{
		yield return new WaitForSeconds(0.05f);
		leftClickOn.gameObject.SetActive(!leftClickOn.gameObject.activeSelf);
		clickFlickerCo = null;
	}

	private void PanicStumble()
	{
		if (stumbleCdCo == null)
		{
			if (hm.isDead && stumbleCo != null)
			{
				StopCoroutine(stumbleCo);
				stumbleCo = null;
			}
			if (anxietySystem.inPanic && run && stumbleCo == null)
			{
				stumbleCo = StartCoroutine(StumbleDur());
			}
		}
	}

	private void Stumble()
	{
		if (stumbleBar.gameObject.activeSelf && clickFlickerCo == null)
		{
			clickFlickerCo = StartCoroutine(LeftClickUIFlicker());
		}
		if (showStumbleBar)
		{
			stumbleBar.fillAmount -= decreaseSpd * Time.deltaTime;
			stumbleBar.gameObject.SetActive(value: true);
		}
		else
		{
			stumbleBar.gameObject.SetActive(value: false);
		}
		if (panicStumbled)
		{
			ActivateQTE();
		}
		if (!panicStumbled && unstumble && playerUnstumble)
		{
			playerUnstumble = false;
			gameManager.LockPlayerControls(Controller: true, Interact: true, CursorVisible: false);
		}
	}

	private void ActivateQTE()
	{
		playerUnstumble = true;
		if (!playStumbleSound)
		{
			playStumbleSound = true;
			AudioSource.PlayClipAtPoint(stumbleSfx, base.transform.position);
		}
		if (Input.GetKeyDown(UseKey))
		{
			AudioSource.PlayClipAtPoint(getUpSfx, base.transform.position);
			stumbleBar.fillAmount += increaseSpd;
		}
		Unstumble();
	}

	private void Unstumble()
	{
		if (stumbleBar.fillAmount >= 1f && !unstumble)
		{
			unstumble = true;
			stumbleBar.fillAmount = 0f;
			StartCoroutine(GetUpFromStumble());
		}
	}

	private IEnumerator StumbleDur()
	{
		unstumble = false;
		if (hm.DamageSounds.Length != 0)
		{
			playerDamageAS.PlayOneShot(hm.DamageSounds[rand.Range(0, hm.DamageSounds.Length)], hm.Volume);
		}
		panicStumbled = true;
		anxietySystem.playerBodyAnim.SetBool("PanicStumble", value: true);
		gameManager.LockPlayerMovementOnly();
		yield return new WaitForSeconds(1f);
		showStumbleBar = true;
	}

	private IEnumerator GetUpFromStumble()
	{
		showStumbleBar = false;
		panicStumbled = false;
		anxietySystem.playerBodyAnim.SetBool("PanicStumble", value: false);
		yield return new WaitForSeconds(1.7f);
		stumbleCdCo = StartCoroutine(StumbleCD());
		playerUnstumble = true;
		stumbleCo = null;
	}

	private IEnumerator StumbleCD()
	{
		yield return new WaitForSeconds(5f);
		stumbleCdCo = null;
	}

	private void OnControllerColliderHit(ControllerColliderHit hit)
	{
		Rigidbody attachedRigidbody = hit.collider.attachedRigidbody;
		if (anxietySystem != null && hit.collider.gameObject.layer == 0 && (controller.collisionFlags & CollisionFlags.Sides) != CollisionFlags.None)
		{
			PanicStumble();
		}
		if (controller.collisionFlags != CollisionFlags.Below && !(attachedRigidbody == null) && !attachedRigidbody.isKinematic)
		{
			new Vector3(hit.moveDirection.x, 0f, hit.moveDirection.z);
		}
	}

	private void LateUpdate()
	{
		lastPosition = currentPosition;
	}

	private IEnumerator FallCamera(Vector3 d, Vector3 dw, float ta)
	{
		if (!fallCamEffect)
		{
			yield return null;
		}
		Quaternion s = fallEffect.localRotation;
		Quaternion sw = fallEffectWeap.localRotation;
		Quaternion e = fallEffect.localRotation * Quaternion.Euler(d);
		float r = 1f / ta;
		float t = 0f;
		while (t < 1f)
		{
			t += Time.deltaTime * r;
			fallEffect.localRotation = Quaternion.Slerp(s, e, t);
			fallEffectWeap.localRotation = Quaternion.Slerp(sw, e, t);
			yield return null;
		}
	}

	private void ApplyFallingDamage(float fallDistance)
	{
		hm.ApplyDamage(fallDistance * fallDamageMultiplier, "Fall");
		hm.painPanel.GetComponent<Animator>().Play("Red");
		if (state < 2)
		{
			StartCoroutine(footsteps.JumpLand());
		}
	}

	public void PlayerInWater(float top)
	{
		Vector3 position = base.transform.position;
		position.y = top;
		if (emiter == null)
		{
			emiter = Object.Instantiate(waterFoam, position, base.transform.rotation);
		}
		emiter.transform.position = position;
	}

	public bool IsGrounded()
	{
		if (Physics.OverlapSphere(base.transform.position + controller.center - new Vector3(0f, controller.height / 2f + groundCheckOffset, 0f), controller.radius, checkDistanceMask).Length != 0 || grounded)
		{
			return true;
		}
		return false;
	}

	public bool MoveKeyPressed()
	{
		if (Input.GetKey(ForwardKey) || Input.GetKey(BackwardKey) || Input.GetKey(LeftKey) || Input.GetKey(RightKey))
		{
			return true;
		}
		return false;
	}

	private float CheckDistance()
	{
		Vector3 vector = base.transform.position + controller.center - new Vector3(0f, controller.height / 2f, 0f);
		if (Physics.SphereCast(vector, controller.radius - 0.1f, base.transform.up, out var hitInfo, 10f, checkDistanceMask))
		{
			Debug.DrawLine(vector, hitInfo.point, Color.yellow, 2f);
			return hitInfo.distance;
		}
		Debug.DrawLine(vector, hitInfo.point, Color.yellow, 2f);
		return 3f;
	}

	private void OnTriggerStay(Collider collider)
	{
		if (collider.tag == "Ladder" && useLadder)
		{
			switcher.FreeHands(free: true);
			onLadder = true;
		}
	}

	private void OnTriggerExit(Collider collider)
	{
		if (collider.tag == "Ladder")
		{
			switcher.FreeHands(free: false);
			onLadder = false;
			useLadder = true;
		}
	}

	private void LadderUpdate()
	{
		float y = Camera.main.gameObject.transform.forward.y;
		if (onLadder)
		{
			Vector3 normalized = climbDirection.normalized;
			normalized *= inputY;
			normalized *= (float)((y > climbDownThreshold) ? 1 : (-1));
			lateralMove = new Vector3(inputX, 0f, inputY);
			lateralMove = base.transform.TransformDirection(lateralMove);
			ladderMovement = normalized + lateralMove;
			controller.Move(ladderMovement * climbSpeed * Time.deltaTime);
			if (inputY == 1f && !aSource.isPlaying && Time.time >= playTime)
			{
				PlayLadderSound();
			}
			if (Input.GetKey(JumpKey))
			{
				useLadder = false;
				onLadder = false;
			}
		}
	}

	private void PlayLadderSound()
	{
		footsteps.PlayLadderSound();
		playTime = Time.time + climbRate;
	}

	private void OnDrawGizmos()
	{
		Gizmos.DrawWireSphere(base.transform.position + controller.center - new Vector3(0f, controller.height / 2f + groundCheckOffset, 0f), controller.radius);
	}

	private IEnumerator AntiSpam()
	{
		antiSpam = true;
		yield return new WaitForSeconds(spamWaitTime);
		antiSpam = false;
	}

	public void ChangePlayerState(int stateNum)
	{
		state = stateNum;
	}

	public void ChangeRunSpeed(float spd)
	{
		runningSpeed = spd;
	}

	public void ToggleRun(bool toggle)
	{
		canRun = toggle;
		if (!toggle)
		{
			run = false;
		}
	}
}
