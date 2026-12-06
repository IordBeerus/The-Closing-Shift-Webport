using System.Collections;
using UnityEngine;

public class Jorogumo_Behavior : MonoBehaviour
{
	public float rotateSpd = 1f;

	public GameObject projectile;

	public Transform shootPos;

	public FieldOfView fov;

	public Vector2 shootInterval = new Vector2(0.3f, 1f);

	public AudioSource detectedAS;

	public AudioSource deathAS;

	private PlayerController player;

	private Coroutine shootCo;

	public Animator SpiderAnim;

	public Animator TorsoAnim;

	private bool detected;

	private bool attacking;

	private bool dead;

	private Coroutine attackingCo;

	private void Start()
	{
		player = Singleton<PlayerController>.Instance;
	}

	private void Update()
	{
		if (!dead)
		{
			Rotate();
			Attack();
		}
	}

	private void Rotate()
	{
		if (Time.timeScale == 0f)
		{
			return;
		}
		if (!fov.canSeePlayer || !attacking)
		{
			base.transform.Rotate(Vector3.up * rotateSpd, Space.Self);
			detected = false;
			return;
		}
		if (!detected)
		{
			detected = true;
			if (!detectedAS.isPlaying)
			{
				detectedAS.Play();
			}
		}
		Quaternion b = Quaternion.LookRotation(player.transform.position - base.transform.position);
		Vector3 euler = new Vector3(0f, Quaternion.Slerp(base.transform.rotation, b, 5f * Time.deltaTime).eulerAngles.y, 0f);
		base.transform.rotation = Quaternion.Euler(euler);
	}

	private void Attack()
	{
		if (fov.canSeePlayer)
		{
			attacking = true;
			if (shootCo == null)
			{
				shootCo = StartCoroutine(ShootInterval());
			}
			if (attackingCo != null)
			{
				StopCoroutine(attackingCo);
				attackingCo = null;
			}
		}
		else if (attacking)
		{
			if (shootCo == null)
			{
				shootCo = StartCoroutine(ShootInterval());
			}
			if (attackingCo == null)
			{
				attackingCo = StartCoroutine(AttackForget());
			}
		}
		else
		{
			SpiderAnim.Play("Walk");
			TorsoAnim.Play("Walk");
		}
	}

	private IEnumerator AttackForget()
	{
		yield return new WaitForSeconds(4f);
		attacking = false;
	}

	private IEnumerator ShootInterval()
	{
		GameObject obj = Object.Instantiate(projectile);
		obj.transform.position = shootPos.position;
		Quaternion rotation = Quaternion.LookRotation(player.transform.position - shootPos.position);
		obj.transform.rotation = rotation;
		SpiderAnim.Play("Attack");
		TorsoAnim.Play("Attack");
		yield return new WaitForSeconds(Random.Range(shootInterval.x, shootInterval.y));
		shootCo = null;
	}

	public void Die()
	{
		deathAS.Play();
		dead = true;
	}
}
