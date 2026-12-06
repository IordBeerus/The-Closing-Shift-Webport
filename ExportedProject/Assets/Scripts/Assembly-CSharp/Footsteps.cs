using System;
using System.Collections;
using ThunderWire.Helpers;
using UnityEngine;

public class Footsteps : MonoBehaviour
{
	[Serializable]
	public class footsteps
	{
		public string groundTag;

		public AudioClip[] footstep;
	}

	[Header("Main")]
	public AudioSource soundsGO;

	private CharacterController controller;

	private PlayerController playerController;

	private RandomHelper rand = new RandomHelper();

	[Header("Player Footsteps")]
	[Tooltip("Element 0 is always Untagged/Concrete and 1 is ladder")]
	public footsteps[] m_Footsteps;

	[Space(5f)]
	[Header("Audio Volume")]
	public float audioVolumeCrouch = 0.1f;

	public float audioVolumeWalk = 0.2f;

	public float audioVolumeRun = 0.3f;

	public float audioVolumeWater = 0.3f;

	[Header("Audio Step Lenght")]
	public float stepLengthWalk = 0.75f;

	public bool realStepWalk;

	public float extraWalkLenght;

	public float stepLengthRun = 0.3f;

	public bool realStepRun;

	public float extraRunLenght;

	public float stepLengthCrouch = 0.75f;

	public bool realStepCrouch;

	public float extraCrouchLenght;

	[Header("Water Settings")]
	public string WaterFootstepTag = "Water";

	private bool step = true;

	private string curMat;

	private float speed;

	[HideInInspector]
	public bool inWater;

	private bool isRemovingFoam;

	private void Awake()
	{
		step = true;
		controller = GetComponent<CharacterController>();
		playerController = GetComponent<PlayerController>();
	}

	private void OnControllerColliderHit(ControllerColliderHit hit)
	{
		speed = controller.velocity.magnitude;
		float num = playerController.walkSpeed - 0.5f;
		float num2 = playerController.runningSpeed - 0.5f;
		float num3 = playerController.crouchSpeed - 0.5f;
		float num4 = playerController.inWaterSpeed - 0.5f;
		curMat = hit.gameObject.tag;
		if (playerController.state != 2 && step && controller.isGrounded && hit.normal.y > 0.3f)
		{
			for (int i = 0; i < m_Footsteps.Length; i++)
			{
				if (m_Footsteps[i].footstep.Length == 0 || inWater || !(curMat == m_Footsteps[i].groundTag))
				{
					continue;
				}
				if (playerController.state == 0)
				{
					if (!playerController.run && speed >= num)
					{
						StartCoroutine(WalkOnGround());
					}
					if (playerController.run && speed >= num2 && speed > num)
					{
						StartCoroutine(RunOnGround());
					}
				}
				else if (speed >= num3 && speed < num)
				{
					StartCoroutine(CrouchOnGrouund());
				}
			}
		}
		if (!playerController.emiter)
		{
			return;
		}
		if (inWater && !playerController.onLadder)
		{
			if (playerController.state == 0 && step && speed >= num4)
			{
				StartCoroutine(WalkOnWater());
			}
			if (GetComponent<CharacterController>().velocity.magnitude > 1f)
			{
				if (playerController.emiter.isStopped)
				{
					playerController.emiter.Play(withChildren: true);
				}
			}
			else if (playerController.emiter.isPlaying)
			{
				playerController.emiter.Stop(withChildren: true, ParticleSystemStopBehavior.StopEmitting);
			}
		}
		else if (!isRemovingFoam)
		{
			playerController.emiter.Stop(withChildren: true, ParticleSystemStopBehavior.StopEmitting);
			StartCoroutine(RemoveFoam());
			isRemovingFoam = true;
		}
	}

	private IEnumerator RemoveFoam()
	{
		yield return new WaitForSeconds(2f);
		UnityEngine.Object.Destroy(playerController.emiter.gameObject);
		isRemovingFoam = false;
	}

	public void PlayLadderSound()
	{
		soundsGO.PlayOneShot(m_Footsteps[1].footstep[rand.Range(0, m_Footsteps[1].footstep.Length)], audioVolumeWalk);
	}

	public IEnumerator JumpLand()
	{
		if (!soundsGO.enabled)
		{
			yield break;
		}
		for (int i = 0; i < m_Footsteps.Length; i++)
		{
			if (curMat == m_Footsteps[i].groundTag)
			{
				soundsGO.PlayOneShot(m_Footsteps[i].footstep[rand.Range(0, m_Footsteps[i].footstep.Length)], 0.5f);
				yield return new WaitForSeconds(0.12f);
				soundsGO.PlayOneShot(m_Footsteps[i].footstep[rand.Range(0, m_Footsteps[i].footstep.Length)], 0.4f);
			}
		}
	}

	private IEnumerator WalkOnGround()
	{
		for (int i = 0; i < m_Footsteps.Length; i++)
		{
			if (!(curMat == m_Footsteps[i].groundTag))
			{
				continue;
			}
			step = false;
			soundsGO.PlayOneShot(m_Footsteps[i].footstep[rand.Range(0, m_Footsteps[i].footstep.Length)], audioVolumeWalk);
			if (!realStepWalk)
			{
				yield return new WaitForSeconds(stepLengthWalk);
			}
			else
			{
				yield return new WaitUntil(() => !soundsGO.isPlaying);
				if (extraWalkLenght > 0f)
				{
					yield return new WaitForSeconds(extraWalkLenght);
				}
			}
			step = true;
		}
	}

	private IEnumerator RunOnGround()
	{
		for (int i = 0; i < m_Footsteps.Length; i++)
		{
			if (!(curMat == m_Footsteps[i].groundTag))
			{
				continue;
			}
			step = false;
			soundsGO.PlayOneShot(m_Footsteps[i].footstep[rand.Range(0, m_Footsteps[i].footstep.Length)], audioVolumeRun);
			if (!realStepRun)
			{
				yield return new WaitForSeconds(stepLengthRun);
			}
			else
			{
				yield return new WaitUntil(() => !soundsGO.isPlaying);
				if (extraRunLenght > 0f)
				{
					yield return new WaitForSeconds(extraRunLenght);
				}
			}
			step = true;
		}
	}

	private IEnumerator CrouchOnGrouund()
	{
		for (int i = 0; i < m_Footsteps.Length; i++)
		{
			if (!(curMat == m_Footsteps[i].groundTag))
			{
				continue;
			}
			step = false;
			soundsGO.PlayOneShot(m_Footsteps[i].footstep[rand.Range(0, m_Footsteps[i].footstep.Length)], audioVolumeCrouch);
			if (!realStepCrouch)
			{
				yield return new WaitForSeconds(stepLengthCrouch);
			}
			else
			{
				yield return new WaitUntil(() => !soundsGO.isPlaying);
				if (extraCrouchLenght > 0f)
				{
					yield return new WaitForSeconds(extraCrouchLenght);
				}
			}
			step = true;
		}
	}

	private IEnumerator WalkOnWater()
	{
		for (int i = 0; i < m_Footsteps.Length; i++)
		{
			if (m_Footsteps[i].groundTag == WaterFootstepTag)
			{
				step = false;
				soundsGO.PlayOneShot(m_Footsteps[i].footstep[rand.Range(0, m_Footsteps[i].footstep.Length)], audioVolumeWater);
				yield return new WaitUntil(() => !soundsGO.isPlaying);
				step = true;
			}
		}
	}
}
