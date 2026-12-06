using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Events;

public class Kubinashi_Mannequin : MonoBehaviour
{
	public AudioSource hitSound;

	private Kubinashi_Mannequin_Manager manager;

	private FlashlightAttackManager flashlight;

	public float takeDmgSpd = 0.3f;

	public float health = 100f;

	public bool correctOne;

	private bool lightIn;

	public UnityEvent OnComplete;

	private void Start()
	{
		manager = Kubinashi_Mannequin_Manager.Instance;
		flashlight = FlashlightAttackManager.Instance;
	}

	private void Update()
	{
		if (hitSound.isPlaying)
		{
			Debug.Log("hitting sound playing!!");
		}
		Audio();
		if (correctOne)
		{
			if (!base.gameObject.CompareTag("Enemy"))
			{
				base.gameObject.tag = "Enemy";
				base.gameObject.layer = LayerMask.NameToLayer("Enemy");
			}
			HittingMannequin();
		}
		else
		{
			if (base.gameObject.CompareTag("Enemy"))
			{
				base.gameObject.layer = LayerMask.NameToLayer("Default");
				base.gameObject.tag = "Untagged";
			}
			lightIn = false;
		}
	}

	private void Audio()
	{
		if (lightIn)
		{
			if (!hitSound.isPlaying)
			{
				hitSound.Play();
			}
		}
		else if (hitSound.isPlaying)
		{
			hitSound.Stop();
		}
	}

	private void HittingMannequin()
	{
		if (flashlight.curWeapon != null && flashlight.affectedObjJustInTrg != null)
		{
			if (flashlight.curWeapon.name == "Flashlight" && flashlight.affectedObjJustInTrg == base.gameObject)
			{
				lightIn = true;
				health -= Time.deltaTime * takeDmgSpd;
				if (health <= 0f)
				{
					correctOne = false;
					health = 100f;
					SpawnKubinashi();
				}
			}
			else
			{
				lightIn = false;
			}
		}
		lightIn = false;
	}

	private void SpawnKubinashi()
	{
		OnComplete.Invoke();
		manager.kubinashi.bodyMat.color = manager.kubinashi.defaultClr;
		manager.kubinashi.gameObject.SetActive(value: true);
		manager.kubinashi.GetComponent<NavMeshAgent>().Warp(base.transform.position);
		manager.kubinashi.transform.rotation = base.transform.rotation;
		if (manager.kubinashi.state != "chasing")
		{
			manager.kubinashi.stateMachine.ChangeState(Kubinashi_Chasing.Instance);
		}
	}
}
