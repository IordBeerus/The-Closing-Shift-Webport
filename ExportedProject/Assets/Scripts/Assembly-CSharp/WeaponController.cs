using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WeaponController : MonoBehaviour, ISwitcher, ISwitcherWallHit
{
	[Serializable]
	public class m_bulletmarks
	{
		public string Tag;

		public GameObject BulletHole;

		public bool isFlesh;
	}

	[HideInInspector]
	public fireMode currentMode = fireMode.Semi;

	public fireMode firstMode = fireMode.Semi;

	public fireMode secondMode = fireMode.Burst;

	public Aim aimMode;

	[Header("Setup")]
	public ScriptManager scriptManager;

	private InputController inputManager;

	private HFPS_GameManager gameManager;

	private PlayerController playerController;

	private PlayerFunctions playerFunctions;

	[HideInInspector]
	public Inventory inventory;

	[Header("Weapon Inventory Settings")]
	public int weaponID;

	public int bulletsID;

	[Header("Weapon Bullets")]
	[Tooltip("Bullets in Magazine")]
	public int bulletsRemaining;

	[Tooltip("Bullets per Magazine")]
	public int bulletsPerMag = 20;

	[Tooltip("Current Weapon Bullets")]
	public int bullets;

	[Header("Weapon Configuration")]
	public LayerMask layerMask;

	public int damage = 20;

	public float fireRateFirstMode = 0.1f;

	public float fireRateSecondMode = 0.1f;

	public float range = 250f;

	public float force = 200f;

	public float hitforce = 20f;

	private float fireRate = 0.1f;

	[Header("Accuracy Settings")]
	public float baseInaccuracyAIM = 0.005f;

	public float baseInaccuracyHIP = 1.5f;

	public float inaccuracyIncreaseOverTime = 0.2f;

	public float inaccuracyDecreaseOverTime = 0.5f;

	public float maxInaccuracyHIP = 5f;

	public float maxInaccuracyAIM = 1f;

	private float maximumInaccuracy;

	private float triggerTime = 0.05f;

	private float baseInaccuracy;

	[Header("Aiming")]
	public Texture scopeTexture;

	public Vector3 aimPosition;

	public float aimSpeed = 0.25f;

	public float zoomSpeed = 0.5f;

	public int FOV = 40;

	private bool aiming;

	private Vector3 curVect;

	private Vector3 hipPosition = Vector3.zero;

	private float scopeTime;

	private bool inScope;

	[Header("Burst Settings")]
	public int shotsPerBurst = 3;

	public float burstTime = 0.07f;

	[Header("Shotgun Settings")]
	public int pelletsPerShot = 10;

	[Header("Kickback")]
	public Transform kickGO;

	public float kickUp = 0.5f;

	public float kickSideways = 0.5f;

	[Space(3f)]
	[Tooltip("Element ’0’ is always Default bullet hole.")]
	public m_bulletmarks[] Bulletmarks;

	private List<string> tags = new List<string>();

	[Header("Audio")]
	public AudioSource aSource;

	public AudioClip soundDraw;

	public AudioClip soundFire;

	public AudioClip soundEmpty;

	public AudioClip switchModeSound;

	private Animation weaponAnim;

	private Animator weaponAnimator;

	[Header("Animations")]
	public string fireAnim = "Fire";

	[Range(0f, 5f)]
	public float fireAnimSpeed = 1f;

	[Space(5f)]
	public string drawAnim = "Draw";

	[Range(0f, 5f)]
	public float drawAnimSpeed = 1f;

	[Space(5f)]
	public string hideAnim = "Hide";

	[Range(0f, 5f)]
	public float hideAnimSpeed = 1f;

	[Space(5f)]
	public string reloadAnim = "Reload";

	[Range(0f, 5f)]
	public float reloadAnimSpeed = 1f;

	public string switchAnim = "SwitchAnim";

	public string idleAnim;

	public string emptyGun = "Empty";

	[Header("Shotgun Animations")]
	public string shotgunReloadEnd;

	public float backToIdleTime = 5f;

	public string shotgunIdleToAim;

	public string shotgunAimToIdle;

	[Header("MuzzleFlash/Light")]
	public Renderer muzzleFlash;

	public Light muzzleLight;

	private Camera mainCamera;

	private Camera wepCamera;

	[HideInInspector]
	public bool reloading;

	[HideInInspector]
	public bool selected;

	private bool showUI;

	private bool canSwicthMode = true;

	private bool draw;

	private bool playing;

	private bool isFiring;

	private bool bursting;

	private bool muzzleShow;

	private float nextFireTime;

	private RaycastHit hit;

	private float camFOV = 65f;

	private bool wallHit;

	private KeyCode SwitchFireModeKey = KeyCode.M;

	private KeyCode ZoomKey;

	private KeyCode FireKey;

	private KeyCode ReloadKey;

	private bool shotgunReloading;

	private bool shotgunFiring;

	private bool shotgunIdle = true;

	private Coroutine shotgunIdleCo;

	private void Awake()
	{
		mainCamera = Camera.main;
		wepCamera = Camera.main.transform.parent.GetChild(1).GetComponent<Camera>();
		playerController = base.transform.root.GetComponent<PlayerController>();
		inputManager = scriptManager.GetScript<InputController>();
		gameManager = scriptManager.GetScript<HFPS_GameManager>();
		weaponAnim = base.transform.GetChild(0).GetComponent<Animation>();
		if (weaponAnim == null)
		{
			weaponAnimator = base.transform.GetChild(0).GetComponent<Animator>();
		}
	}

	private void Start()
	{
		inventory = scriptManager.GetScript<Inventory>();
		playerFunctions = scriptManager.GetScript<PlayerFunctions>();
		camFOV = playerFunctions.NormalFOV;
		muzzleFlash.enabled = false;
		muzzleLight.enabled = false;
		hipPosition = base.transform.GetChild(0).localPosition;
		currentMode = firstMode;
		fireRate = fireRateFirstMode;
		aiming = false;
		for (int i = 0; i < Bulletmarks.Length; i++)
		{
			if (tags.Count != Bulletmarks.Length)
			{
				tags.Add(Bulletmarks[i].Tag);
			}
		}
	}

	private void Update()
	{
		if (currentMode == fireMode.Shotgun)
		{
			ShotgunBackToIdle();
		}
		if ((bool)inputManager && inputManager.HasInputs())
		{
			FireKey = inputManager.GetInput("Fire");
			ReloadKey = inputManager.GetInput("Reload");
			ZoomKey = inputManager.GetInput("Zoom");
		}
		if ((bool)inventory && weaponID != -1 && bulletsID != -1)
		{
			if (inventory.CheckItemInventory(weaponID))
			{
				inventory.SetItemAmount(weaponID, bulletsRemaining);
			}
			if (inventory.CheckItemInventory(bulletsID))
			{
				bullets = inventory.GetItemAmount(bulletsID);
			}
			else
			{
				bullets = 0;
			}
		}
		if ((bool)gameManager)
		{
			if (showUI)
			{
				gameManager.AmmoUI.SetActive(value: true);
				gameManager.BulletsText.text = bulletsRemaining.ToString();
				gameManager.MagazinesText.text = bullets.ToString();
			}
			else
			{
				gameManager.AmmoUI.SetActive(value: false);
			}
		}
		if (!base.transform.GetChild(0).gameObject.activeSelf || !scriptManager.ScriptEnabledGlobal || wallHit)
		{
			return;
		}
		if (selected)
		{
			if (Cursor.lockState == CursorLockMode.None)
			{
				return;
			}
			if (Input.GetKeyDown(FireKey))
			{
				if (currentMode == fireMode.Semi)
				{
					FireSemi();
				}
				else if (currentMode == fireMode.Burst)
				{
					StartCoroutine(FireBurst());
				}
				else if (currentMode == fireMode.Shotgun)
				{
					FireShotgun();
				}
				if (bulletsRemaining > 0)
				{
					shotgunFiring = true;
					isFiring = true;
				}
			}
			if (Input.GetKey(FireKey) && currentMode == fireMode.Auto)
			{
				FireSemi();
				if (bulletsRemaining > 0)
				{
					isFiring = true;
				}
			}
			if (Input.GetKeyDown(ReloadKey))
			{
				StartCoroutine(Reload());
			}
		}
		if (Input.GetKey(ZoomKey) && !reloading && selected)
		{
			if (!aiming)
			{
				shotgunReloading = false;
				aiming = true;
				curVect = aimPosition - base.transform.GetChild(0).transform.localPosition;
				scopeTime = Time.time + aimSpeed;
			}
			if (base.transform.GetChild(0).localPosition != aimPosition && aiming)
			{
				if (Mathf.Abs(Vector3.Distance(base.transform.GetChild(0).localPosition, aimPosition)) < curVect.magnitude / aimSpeed * Time.deltaTime)
				{
					base.transform.GetChild(0).localPosition = aimPosition;
				}
				else
				{
					base.transform.GetChild(0).localPosition += curVect / aimSpeed * Time.deltaTime;
				}
			}
			if (aimMode == Aim.Sniper && Time.time >= scopeTime && !inScope)
			{
				inScope = true;
				Component[] componentsInChildren = GetComponentsInChildren<Renderer>();
				componentsInChildren = componentsInChildren;
				for (int i = 0; i < componentsInChildren.Length; i++)
				{
					(componentsInChildren[i] as Renderer).enabled = false;
				}
			}
		}
		else
		{
			if (aiming)
			{
				aiming = false;
				inScope = false;
				curVect = hipPosition - base.transform.GetChild(0).localPosition;
				if (aimMode == Aim.Sniper)
				{
					Component[] componentsInChildren = GetComponentsInChildren<Renderer>();
					componentsInChildren = componentsInChildren;
					for (int i = 0; i < componentsInChildren.Length; i++)
					{
						Renderer renderer = componentsInChildren[i] as Renderer;
						if (renderer.name != "muzzle_flash")
						{
							renderer.enabled = true;
						}
					}
				}
			}
			if (Mathf.Abs(Vector3.Distance(base.transform.GetChild(0).localPosition, hipPosition)) < curVect.magnitude / aimSpeed * Time.deltaTime)
			{
				base.transform.GetChild(0).localPosition = hipPosition;
			}
			else
			{
				base.transform.GetChild(0).localPosition += curVect / aimSpeed * Time.deltaTime;
			}
		}
		if (playerController.velMagnitude > 3f)
		{
			triggerTime += inaccuracyDecreaseOverTime;
		}
		if (isFiring)
		{
			triggerTime += inaccuracyIncreaseOverTime;
		}
		else if (playerController.velMagnitude < 3f)
		{
			triggerTime -= inaccuracyDecreaseOverTime;
		}
		if (triggerTime >= maximumInaccuracy)
		{
			triggerTime = maximumInaccuracy;
		}
		if (triggerTime <= baseInaccuracy)
		{
			triggerTime = baseInaccuracy;
		}
		if (nextFireTime > Time.time)
		{
			isFiring = false;
		}
		if (Input.GetKeyDown(SwitchFireModeKey) && secondMode != fireMode.None && canSwicthMode)
		{
			if (currentMode != firstMode)
			{
				StartCoroutine(FirstFireMode());
			}
			else
			{
				StartCoroutine(SecondFireMode());
			}
		}
	}

	private void FixedUpdate()
	{
		if (base.transform.GetChild(0).gameObject.activeSelf && !inScope)
		{
			if (muzzleShow)
			{
				muzzleFlash.transform.localRotation = Quaternion.AngleAxis(UnityEngine.Random.value * 360f, Vector3.forward);
				muzzleFlash.enabled = true;
				muzzleLight.enabled = true;
				muzzleShow = false;
			}
			else
			{
				muzzleFlash.enabled = false;
				muzzleLight.enabled = false;
			}
		}
	}

	private void OnGUI()
	{
		if (selected && scopeTexture != null && inScope)
		{
			GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), scopeTexture, ScaleMode.StretchToFill);
		}
	}

	private IEnumerator FirstFireMode()
	{
		canSwicthMode = false;
		selected = false;
		aSource.clip = switchModeSound;
		aSource.Play();
		PlayAnimationName(switchAnim, 1f);
		yield return new WaitForSeconds(0.6f);
		currentMode = firstMode;
		fireRate = fireRateFirstMode;
		selected = true;
		canSwicthMode = true;
	}

	private IEnumerator SecondFireMode()
	{
		canSwicthMode = false;
		selected = false;
		aSource.clip = switchModeSound;
		aSource.Play();
		yield return new WaitForSeconds(0.6f);
		currentMode = secondMode;
		fireRate = fireRateSecondMode;
		selected = true;
		canSwicthMode = true;
	}

	private void FireSemi()
	{
		if (reloading || bulletsRemaining <= 0)
		{
			if (bulletsRemaining == 0)
			{
				StartCoroutine(OutOfAmmo());
			}
			return;
		}
		if (Time.time - fireRate > nextFireTime)
		{
			nextFireTime = Time.time - Time.deltaTime;
		}
		while (nextFireTime < Time.time)
		{
			FireOneBullet();
			nextFireTime = Time.time + fireRate;
		}
	}

	private IEnumerator FireBurst()
	{
		int shotCounter = 0;
		if (reloading || bursting || bulletsRemaining <= 0)
		{
			if (bulletsRemaining <= 0)
			{
				StartCoroutine(OutOfAmmo());
			}
			yield break;
		}
		if (Time.time - fireRate > nextFireTime)
		{
			nextFireTime = Time.time - Time.deltaTime;
		}
		if (Time.time > nextFireTime)
		{
			while (shotCounter < shotsPerBurst)
			{
				bursting = true;
				shotCounter++;
				if (bulletsRemaining > 0)
				{
					FireOneBullet();
				}
				yield return new WaitForSeconds(burstTime);
			}
			nextFireTime = Time.time + fireRate;
		}
		bursting = false;
	}

	private void FireShotgun()
	{
		shotgunReloading = false;
		if (reloading || bulletsRemaining <= 0 || draw)
		{
			if (bulletsRemaining == 0)
			{
				StartCoroutine(OutOfAmmo());
				weaponAnimator.Play(emptyGun);
			}
			return;
		}
		int num = 0;
		if (Time.time - fireRate > nextFireTime)
		{
			nextFireTime = Time.time - Time.deltaTime;
		}
		if (!(Time.time > nextFireTime))
		{
			return;
		}
		aSource.PlayOneShot(soundFire, 1f);
		while (num < pelletsPerShot)
		{
			FireOnePellet();
			num++;
			if (weaponAnim != null)
			{
				weaponAnim.Rewind(fireAnim);
				weaponAnim.Play(fireAnim);
			}
			if (weaponAnimator != null)
			{
				weaponAnimator.Play(fireAnim, -1, 0f);
				weaponAnimator.Play(fireAnim);
			}
			muzzleShow = true;
			kickGO.localRotation = Quaternion.Euler(kickGO.localRotation.eulerAngles - new Vector3(kickUp, UnityEngine.Random.Range(0f - kickSideways, kickSideways), 0f));
		}
		bulletsRemaining--;
		nextFireTime = Time.time + fireRate;
	}

	private void FireOneBullet()
	{
		if (nextFireTime > Time.time || draw)
		{
			if (bulletsRemaining <= 0)
			{
				StartCoroutine(OutOfAmmo());
			}
			return;
		}
		Ray ray = mainCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
		_ = mainCamera.transform.position;
		if (Physics.Raycast(ray, out hit, range, layerMask))
		{
			Vector3 point = hit.point;
			Quaternion rot = Quaternion.FromToRotation(Vector3.up, hit.normal);
			if ((bool)hit.rigidbody)
			{
				hit.rigidbody.AddForceAtPosition(ray.direction * hitforce, hit.point);
			}
			BulletMark(hit, point, rot);
		}
		aSource.PlayOneShot(soundFire);
		PlayAnimationName(fireAnim, fireAnimSpeed);
		muzzleShow = true;
		kickGO.localRotation = Quaternion.Euler(kickGO.localRotation.eulerAngles - new Vector3(kickUp, UnityEngine.Random.Range(0f - kickSideways, kickSideways), 0f));
		bulletsRemaining--;
	}

	private void FireOnePellet()
	{
		Vector3 vector = base.gameObject.transform.TransformDirection(new Vector3(UnityEngine.Random.Range(-0.01f, 0.01f) * triggerTime, UnityEngine.Random.Range(-0.01f, 0.01f) * triggerTime, 1f));
		if (Physics.Raycast(mainCamera.transform.position, vector, out hit, range, layerMask))
		{
			Vector3 point = hit.point;
			Quaternion rot = Quaternion.FromToRotation(Vector3.up, hit.normal);
			if ((bool)hit.rigidbody)
			{
				hit.rigidbody.AddForceAtPosition(vector * hitforce, hit.point);
			}
			BulletMark(hit, point, rot);
		}
	}

	private void BulletMark(RaycastHit hit, Vector3 contact, Quaternion rot)
	{
		float num = UnityEngine.Random.Range(0.5f, 1f);
		string text = "";
		text = ((!hit.collider.gameObject.GetComponent<CustomTag>()) ? hit.collider.tag : hit.collider.gameObject.GetComponent<CustomTag>().Tag);
		if (Bulletmarks.Length == 0)
		{
			return;
		}
		for (int i = 0; i < Bulletmarks.Length; i++)
		{
			if (text == Bulletmarks[i].Tag)
			{
				if (!Bulletmarks[i].isFlesh)
				{
					GameObject obj = UnityEngine.Object.Instantiate(Bulletmarks[i].BulletHole, contact, rot);
					obj.transform.localPosition += 0.02f * hit.normal;
					obj.transform.localScale = new Vector3(num, num, num);
					obj.transform.parent = hit.transform;
				}
				else
				{
					UnityEngine.Object.Instantiate(Bulletmarks[i].BulletHole, contact, rot);
					hit.collider.SendMessageUpwards("ApplyDamage", damage, SendMessageOptions.DontRequireReceiver);
				}
			}
			if (!tags.Contains(text))
			{
				GameObject obj2 = UnityEngine.Object.Instantiate(Bulletmarks[0].BulletHole, contact, rot);
				obj2.transform.localPosition += 0.02f * hit.normal;
				obj2.transform.localScale = new Vector3(num, num, num);
				obj2.transform.parent = hit.transform;
			}
		}
	}

	private float GetAnimationLenght(string AnimationName)
	{
		if (weaponAnim != null)
		{
			return weaponAnim[AnimationName].length;
		}
		AnimationClip[] animationClips = weaponAnimator.runtimeAnimatorController.animationClips;
		float result = 0f;
		AnimationClip[] array = animationClips;
		foreach (AnimationClip animationClip in array)
		{
			if (animationClip.name == AnimationName)
			{
				result = animationClip.length;
			}
		}
		return result;
	}

	private void PlayAnimationName(string AnimationName, float AnimationSpeed)
	{
		if (weaponAnim != null)
		{
			weaponAnim[AnimationName].speed = AnimationSpeed;
			weaponAnim.Rewind(AnimationName);
			weaponAnim.Play(AnimationName, PlayMode.StopAll);
		}
		else
		{
			weaponAnimator.Play(AnimationName, -1, 0f);
			weaponAnimator.SetFloat("speed", AnimationSpeed);
		}
	}

	private IEnumerator OutOfAmmo()
	{
		if (!reloading && !playing && (bool)soundEmpty)
		{
			AudioSource.PlayClipAtPoint(soundEmpty, mainCamera.transform.position, 0.3f);
		}
		yield break;
	}

	private IEnumerator Reload()
	{
		if (currentMode == fireMode.Shotgun)
		{
			if (bullets > 0 && bulletsRemaining != bulletsPerMag)
			{
				if (shotgunReloading)
				{
					yield break;
				}
				PlayAnimationName(reloadAnim, reloadAnimSpeed);
				shotgunReloading = true;
				yield return new WaitUntil(() => !shotgunReloading || bulletsRemaining == bulletsPerMag || bullets == 0);
				if (bullets == 0 || bulletsRemaining == bulletsPerMag)
				{
					PlayAnimationName(shotgunReloadEnd, 1f);
				}
				shotgunReloading = false;
			}
		}
		else
		{
			if (reloading)
			{
				yield break;
			}
			int bulletsToFullMag = bulletsPerMag - bulletsRemaining;
			reloading = true;
			canSwicthMode = false;
			if (bullets > 0 && bulletsRemaining != bulletsPerMag)
			{
				PlayAnimationName(reloadAnim, reloadAnimSpeed);
				yield return new WaitForSeconds(GetAnimationLenght(reloadAnim) / reloadAnimSpeed);
				inventory.RemoveItemAmount(bulletsID, bulletsToFullMag);
				if (bullets >= bulletsToFullMag)
				{
					bulletsRemaining = bulletsPerMag;
				}
				else
				{
					bulletsRemaining += bullets;
				}
				bullets = inventory.GetItemAmount(bulletsID);
			}
		}
		reloading = false;
		canSwicthMode = true;
		isFiring = false;
	}

	public void ShotgunBackToIdle()
	{
		if (aiming)
		{
			if (shotgunIdle)
			{
				shotgunIdle = false;
				PlayAnimationName(shotgunIdleToAim, 1f);
			}
			if (shotgunIdleCo != null)
			{
				StopCoroutine(shotgunIdleCo);
				shotgunIdleCo = null;
			}
		}
		else if (shotgunIdleCo == null)
		{
			shotgunIdleCo = StartCoroutine(BackToIdleTimer());
		}
		if (shotgunFiring)
		{
			shotgunFiring = false;
			if (shotgunIdle)
			{
				shotgunIdle = false;
			}
			if (shotgunIdleCo != null)
			{
				StopCoroutine(shotgunIdleCo);
				shotgunIdleCo = null;
			}
		}
		else if (shotgunIdleCo == null)
		{
			shotgunIdleCo = StartCoroutine(BackToIdleTimer());
		}
	}

	private IEnumerator BackToIdleTimer()
	{
		yield return new WaitForSeconds(20f);
		PlayAnimationName(shotgunAimToIdle, 1f);
		shotgunIdle = true;
	}

	public void ShotgunInsertOneShell()
	{
		inventory.RemoveItemAmount(bulletsID, 1);
		bullets++;
		bulletsRemaining++;
	}

	public void Select()
	{
		StartCoroutine(SelectEvent());
		showUI = true;
	}

	public void Deselect()
	{
		StartCoroutine(DeselectEvent());
	}

	public void OnWallHit(bool hit)
	{
		wallHit = hit;
	}

	private IEnumerator SelectEvent()
	{
		base.transform.GetChild(0).gameObject.SetActive(value: true);
		scriptManager.GetScript<PlayerFunctions>().zoomEnabled = false;
		draw = true;
		canSwicthMode = false;
		aSource.clip = soundDraw;
		aSource.Play();
		if (weaponAnim != null)
		{
			weaponAnim[drawAnim].speed = 1f;
			PlayAnimationName(drawAnim, drawAnimSpeed);
			yield return new WaitUntil(() => !weaponAnim.isPlaying);
		}
		if (weaponAnimator != null)
		{
			weaponAnimator.SetFloat("speed", 1f);
			PlayAnimationName(drawAnim, drawAnimSpeed);
			yield return new WaitUntil(() => !weaponAnimator.GetCurrentAnimatorStateInfo(0).IsName(drawAnim));
		}
		draw = false;
		reloading = false;
		canSwicthMode = true;
		selected = true;
	}

	private IEnumerator DeselectEvent()
	{
		if (!selected)
		{
			yield break;
		}
		showUI = false;
		selected = false;
		playerFunctions.zoomEnabled = true;
		base.transform.GetChild(0).localPosition = hipPosition;
		if (weaponAnim != null && weaponAnim.gameObject.activeSelf)
		{
			PlayAnimationName(hideAnim, hideAnimSpeed);
		}
		if (weaponAnimator != null && weaponAnimator.gameObject.activeSelf)
		{
			PlayAnimationName(hideAnim, hideAnimSpeed);
		}
		if (weaponAnim != null)
		{
			yield return new WaitUntil(() => !weaponAnim.isPlaying);
			weaponAnim.gameObject.SetActive(value: false);
		}
		if (weaponAnimator != null)
		{
			yield return new WaitUntil(() => !weaponAnimator.GetCurrentAnimatorStateInfo(0).IsName(hideAnim));
			weaponAnimator.gameObject.SetActive(value: false);
		}
	}

	public void Disable()
	{
		if (weaponAnim != null)
		{
			weaponAnim.Play(drawAnim);
			weaponAnim[drawAnim].speed = 0f;
		}
		if (weaponAnimator != null)
		{
			weaponAnimator.Play(drawAnim);
			weaponAnimator.SetFloat("speed", 0f);
		}
		playerFunctions.zoomEnabled = true;
		selected = false;
		showUI = false;
		base.transform.GetChild(0).localPosition = hipPosition;
		StartCoroutine(DoDisable());
	}

	private IEnumerator DoDisable()
	{
		if (weaponAnim != null)
		{
			yield return new WaitUntil(() => weaponAnim[drawAnim].speed == 0f);
			weaponAnim.gameObject.SetActive(value: false);
		}
		if (weaponAnimator != null)
		{
			yield return new WaitUntil(() => weaponAnimator.GetFloat("speed") == 0f);
			weaponAnimator.gameObject.SetActive(value: false);
		}
	}

	public void EnableItem()
	{
		base.transform.GetChild(0).gameObject.SetActive(value: true);
		scriptManager.GetScript<PlayerFunctions>().zoomEnabled = false;
		if (weaponAnim != null)
		{
			weaponAnim.Play(idleAnim);
		}
		if (weaponAnimator != null)
		{
			weaponAnimator.Play(idleAnim);
		}
		draw = false;
		reloading = false;
		canSwicthMode = true;
		selected = true;
		showUI = true;
	}
}
