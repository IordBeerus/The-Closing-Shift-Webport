using UnityEngine;

public class Ending_Kanae : MonoBehaviour
{
	private bool run;

	private Animator anim;

	public AudioClip sfxStatic;

	public AudioClip sfxOnContact;

	public SkinnedMeshRenderer mesh;

	public SkinnedMeshRenderer mesh2;

	private AudioSource AS;

	private void Start()
	{
		anim = GetComponent<Animator>();
		AS = GetComponent<AudioSource>();
	}

	private void Update()
	{
		if (run)
		{
			base.transform.localPosition = new Vector3(base.transform.localPosition.x + Time.deltaTime * 10f, base.transform.localPosition.y, base.transform.localPosition.z);
		}
	}

	public void RunTowardsPlayer()
	{
		run = true;
		anim.Play("Run");
		AS.clip = sfxStatic;
		AS.Play();
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			Debug.Log("asdf");
			mesh.enabled = false;
			mesh2.enabled = false;
			AS.clip = sfxOnContact;
			AS.spatialBlend = 0f;
			AS.loop = false;
			AS.Play();
		}
	}
}
