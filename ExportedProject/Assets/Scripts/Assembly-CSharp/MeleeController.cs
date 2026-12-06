using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class MeleeController : MonoBehaviour, ISwitcher, ISwitcherWallHit
{
	[Serializable]
	public class Hitmark
	{
		public string Tag;

		public GameObject HitMark;

		public AudioClip HitSound;

		[Range(0f, 1f)]
		public float HitVolume = 1f;
	}

	private ScriptManager scriptManager;

	private InputController inputControl;

	private PlayerController playerControl;

	private ItemSwitcher switcher;

	private Inventory Inventory;

	private Animation anim;

	private Animator animator;

	private Camera cam;

	private int switcherID;

	public List<Hitmark> hitmarks = new List<Hitmark>();

	[Header("Main")]
	public LayerMask HitLayer;

	public float HitDistance;

	public float HitForce;

	public float HitWaitDelay;

	public Vector2Int AttackDamage;

	public float HitSpeed;

	[Header("Inventory")]
	public int ItemInventoryID;

	[Header("Kickback")]
	public Vector3 SwayKickback;

	public float SwaySpeed = 0.1f;

	[Header("Animation")]
	public GameObject MeleeGO;

	public string DrawAnim;

	[Range(0f, 5f)]
	public float DrawSpeed = 1f;

	public string HideAnim;

	[Range(0f, 5f)]
	public float HideSpeed = 1f;

	public bool dontRandomizeAttack;

	public List<string> AttackAnim;

	[Range(0f, 5f)]
	public float AttackSpeed = 1f;

	[Header("Sounds")]
	public AudioSource audioSource;

	[Space(5f)]
	public AudioClip DrawSound;

	[Range(0f, 1f)]
	public float DrawVolume = 1f;

	[Space(5f)]
	public AudioClip HideSound;

	[Range(0f, 1f)]
	public float HideVolume = 1f;

	[Space(5f)]
	public AudioClip SwaySound;

	[Range(0f, 1f)]
	public float SwayVolume = 1f;

	private KeyCode AttackKey;

	private bool isSelected;

	public bool wallHit;

	private int attackIndex;

	private Coroutine attackDelayCo;

	private void Awake()
	{
		anim = MeleeGO.GetComponent<Animation>();
		scriptManager = base.transform.root.GetComponentInChildren<ScriptManager>();
		playerControl = base.transform.root.GetComponent<PlayerController>();
		switcher = base.transform.root.GetComponentInChildren<ItemSwitcher>();
		if (anim == null)
		{
			animator = MeleeGO.GetComponent<Animator>();
		}
	}

	private void Start()
	{
		inputControl = Singleton<InputController>.Instance;
		Inventory = Singleton<Inventory>.Instance;
		cam = Camera.main;
		if (anim != null)
		{
			anim[DrawAnim].speed = DrawSpeed;
			anim[HideAnim].speed = HideSpeed;
			return;
		}
		animator.SetFloat("drawSpeed", DrawSpeed);
		animator.SetFloat("hideSpeed", HideSpeed);
		animator.SetFloat("attackSpeed", AttackSpeed);
		if (MeleeGO.activeSelf)
		{
			MeleeGO.SetActive(value: false);
		}
	}

	public void Select()
	{
		if (anim != null)
		{
			if (anim.isPlaying)
			{
				return;
			}
			anim.Play(DrawAnim);
		}
		else
		{
			animator.Play(DrawAnim);
		}
		MeleeGO.SetActive(value: true);
		PlaySound(DrawSound, DrawVolume);
		StartCoroutine(SelectCoroutine());
	}

	private IEnumerator SelectCoroutine()
	{
		if (anim != null)
		{
			yield return new WaitUntil(() => !anim.isPlaying);
		}
		else
		{
			yield return new WaitUntil(() => animator.GetCurrentAnimatorStateInfo(0).IsName("Idle"));
		}
		isSelected = true;
	}

	public void Deselect()
	{
		if (anim != null)
		{
			if (anim.isPlaying)
			{
				return;
			}
			anim.Play(HideAnim);
		}
		else
		{
			if (!animator.GetCurrentAnimatorStateInfo(0).IsName("Idle"))
			{
				return;
			}
			animator.Play(HideAnim);
		}
		PlaySound(HideSound, HideVolume);
		StartCoroutine(DeselectCoroutine());
	}

	private IEnumerator DeselectCoroutine()
	{
		if (anim != null)
		{
			yield return new WaitUntil(() => !anim.isPlaying);
		}
		else
		{
			yield return new WaitUntil(() => animator.GetCurrentAnimatorStateInfo(0).IsName("Idle"));
		}
		isSelected = false;
		MeleeGO.SetActive(value: false);
	}

	public void Disable()
	{
		isSelected = false;
		MeleeGO.SetActive(value: false);
	}

	public void EnableItem()
	{
		MeleeGO.SetActive(value: true);
		isSelected = true;
	}

	public void OnWallHit(bool Hit)
	{
		wallHit = Hit;
	}

	private void PlaySound(AudioClip clip, float volume)
	{
		if ((bool)clip)
		{
			audioSource.volume = volume;
			audioSource.clip = clip;
			audioSource.Play();
		}
	}

	private void Update()
	{
		if (inputControl.HasInputs())
		{
			AttackKey = inputControl.GetInput("Fire");
		}
		if (!Inventory.CheckItemInventory(ItemInventoryID) || !scriptManager.ScriptGlobalState || !isSelected || wallHit || !Input.GetKeyDown(AttackKey))
		{
			return;
		}
		if (anim != null)
		{
			if (anim.isPlaying)
			{
				return;
			}
			PlaySound(SwaySound, SwayVolume);
			if (!dontRandomizeAttack)
			{
				attackIndex = UnityEngine.Random.Range(0, AttackAnim.Count - 1);
				anim.Play(AttackAnim[attackIndex]);
			}
			else
			{
				anim.Play(AttackAnim[attackIndex]);
				attackIndex++;
				if (attackIndex >= AttackAnim.Count)
				{
					attackIndex = 0;
				}
			}
			StartCoroutine(SwayMelee(SwayKickback, SwaySpeed));
			Ray ray = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
			if (Physics.Raycast(ray, out var hitInfo, HitDistance, HitLayer))
			{
				StartCoroutine(Hit(hitInfo, ray.direction));
			}
		}
		else if (attackDelayCo == null)
		{
			attackDelayCo = StartCoroutine(AttackDelay());
		}
	}

	private IEnumerator AttackDelay()
	{
		PlaySound(SwaySound, SwayVolume);
		if (!dontRandomizeAttack)
		{
			attackIndex = UnityEngine.Random.Range(0, AttackAnim.Count - 1);
			animator.Play(AttackAnim[attackIndex]);
		}
		else
		{
			animator.Play(AttackAnim[attackIndex]);
			attackIndex++;
			if (attackIndex >= AttackAnim.Count)
			{
				attackIndex = 0;
			}
		}
		StartCoroutine(SwayMelee(SwayKickback, SwaySpeed));
		Ray ray = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
		if (Physics.Raycast(ray, out var hitInfo, HitDistance, HitLayer))
		{
			StartCoroutine(Hit(hitInfo, ray.direction));
		}
		yield return new WaitForSeconds(HitSpeed);
		attackDelayCo = null;
	}

	private IEnumerator Hit(RaycastHit hit, Vector3 dir)
	{
		yield return new WaitForSeconds(HitWaitDelay);
		hit.collider.SendMessageUpwards("ApplyDamage", UnityEngine.Random.Range(AttackDamage.x, AttackDamage.y), SendMessageOptions.DontRequireReceiver);
		if ((bool)hit.rigidbody)
		{
			hit.rigidbody.AddForceAtPosition(dir * (HitForce * 10f), hit.point);
		}
		if (hitmarks.Any((Hitmark mark) => mark.Tag == hit.collider.tag))
		{
			SpawnHitmark(hitmarks.SingleOrDefault((Hitmark mark) => mark.Tag == hit.collider.tag), hit);
		}
		else if (hitmarks.Count > 0)
		{
			SpawnHitmark(hitmarks[0], hit);
		}
	}

	private void SpawnHitmark(Hitmark hitmark, RaycastHit hit)
	{
		bool flag = true;
		if ((bool)hit.collider.GetComponent<InteractiveItem>() && hit.collider.GetComponent<InteractiveItem>().examineType != InteractiveItem.ExamineType.None)
		{
			flag = false;
		}
		if (flag)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(hitmark.HitMark, hit.point, Quaternion.FromToRotation(Vector3.up, hit.normal));
			gameObject.transform.SetParent(hit.collider.transform);
			Vector3 vector = gameObject.transform.InverseTransformPoint(cam.transform.position);
			int num = Mathf.RoundToInt(Mathf.Atan2(vector.x, vector.z) * 57.29578f);
			gameObject.transform.RotateAround(hit.point, hit.normal, num);
			if ((bool)hitmark.HitSound && (bool)gameObject.GetComponent<AudioSource>())
			{
				AudioSource component = gameObject.GetComponent<AudioSource>();
				component.clip = hitmark.HitSound;
				component.volume = hitmark.HitVolume;
				component.Play();
			}
		}
		else
		{
			AudioSource.PlayClipAtPoint(hitmark.HitSound, hit.transform.position, hitmark.HitVolume);
		}
	}

	private IEnumerator SwayMelee(Vector3 pos, float time)
	{
		Quaternion s = playerControl.fallEffect.localRotation;
		Quaternion sw = playerControl.fallEffectWeap.localRotation;
		Quaternion e = playerControl.fallEffect.localRotation * Quaternion.Euler(pos);
		float r = 1f / time;
		float t = 0f;
		while (t < 1f)
		{
			t += Time.deltaTime * r;
			playerControl.fallEffect.localRotation = Quaternion.Slerp(s, e, t);
			playerControl.fallEffectWeap.localRotation = Quaternion.Slerp(sw, e, t);
			yield return null;
		}
	}
}
