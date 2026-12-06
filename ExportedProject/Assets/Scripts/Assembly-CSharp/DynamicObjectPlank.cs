using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(AudioSource))]
public class DynamicObjectPlank : MonoBehaviour
{
	public float strenght;

	public AudioClip[] woodCrack;

	private Rigidbody plankRB;

	private GameObject player;

	private AudioSource audioSource;

	private void Awake()
	{
		audioSource = GetComponent<AudioSource>();
		plankRB = GetComponent<Rigidbody>();
		plankRB.isKinematic = true;
		plankRB.useGravity = false;
	}

	private void Start()
	{
		player = Singleton<HFPS_GameManager>.Instance.Player;
		Physics.IgnoreCollision(GetComponent<Collider>(), player.GetComponent<Collider>());
	}

	public void UseObject()
	{
		if ((bool)plankRB)
		{
			plankRB.isKinematic = false;
			plankRB.useGravity = true;
			if (woodCrack.Length != 0)
			{
				audioSource.PlayOneShot(woodCrack[Random.Range(0, woodCrack.Length)]);
			}
			plankRB.AddForce(-Camera.main.transform.forward * strenght * 10f, ForceMode.Force);
			base.gameObject.tag = "Untagged";
			base.gameObject.layer = 0;
			Object.Destroy(this);
		}
	}
}
