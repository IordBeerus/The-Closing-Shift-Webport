using UnityEngine;

public class NPCHealth : MonoBehaviour
{
	[Header("Setup")]
	public Transform Hips;

	public string FleshTag = "Flesh";

	[Header("Character Health")]
	public int Health;

	public AudioClip HtAudio;

	private Rigidbody[] RigidbodyCache;

	public Collider[] ColliderCache;

	[HideInInspector]
	public bool damageTaken;

	private void Awake()
	{
		RigidbodyCache = Hips.GetComponentsInChildren<Rigidbody>();
		ColliderCache = Hips.GetComponentsInChildren<Collider>();
	}

	private void Start()
	{
		Ragdoll(enabled: false);
		Collider[] colliderCache = ColliderCache;
		foreach (Collider obj in colliderCache)
		{
			obj.gameObject.AddComponent<NPCBodyPart>().health = this;
			obj.gameObject.tag = FleshTag;
		}
	}

	private void Update()
	{
		if (Health <= 0 || (double)Health <= 0.9)
		{
			Health = 0;
			Ragdoll(enabled: true);
		}
	}

	public void Damage(int damage)
	{
		if (Health > 0)
		{
			Health -= damage;
			damageTaken = true;
			if ((bool)HtAudio)
			{
				AudioSource.PlayClipAtPoint(HtAudio, base.transform.position, 1f);
			}
		}
	}

	private void Ragdoll(bool enabled)
	{
		Rigidbody[] rigidbodyCache = RigidbodyCache;
		foreach (Rigidbody rigidbody in rigidbodyCache)
		{
			Physics.IgnoreCollision(rigidbody.GetComponent<Collider>(), Camera.main.transform.root.gameObject.GetComponentInChildren<PlayerController>().gameObject.GetComponent<Collider>());
			if (enabled)
			{
				rigidbody.isKinematic = false;
				rigidbody.useGravity = true;
				rigidbody.GetComponent<Collider>().isTrigger = false;
			}
			else
			{
				rigidbody.isKinematic = true;
				rigidbody.useGravity = false;
				rigidbody.GetComponent<Collider>().isTrigger = true;
			}
		}
	}
}
