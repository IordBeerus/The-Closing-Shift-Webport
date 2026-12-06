using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Grandma_AI : Enemy_AI
{
	[Header("grandma behavior")]
	public FieldOfView lookBehindFov;

	public List<ClockProperty> clocks;

	private Coroutine spdChangeCo;

	private Coroutine rotateCo;

	public Coroutine clockResetCo;

	public ClockPuzzle currentClock;

	public Transform currentClockWP;

	public Transform currentTaskWP;

	public string currentTask;

	[Header("Audio")]
	public AudioSource GrandmaAS;

	public Vector2 randoTime = new Vector2(30f, 120f);

	public List<AudioClip> onPatrol;

	public List<AudioClip> onDetection;

	public List<AudioClip> onPlayerLost;

	private Coroutine patrolSfxCo;

	private Coroutine detectionSfxCo;

	private Coroutine playerLostSfxCo;

	private bool wasChasing;

	private bool playOnce;

	public bool clockBeingEditted;

	public bool grandmaStoppedOnce;

	public override void Start()
	{
		base.Start();
	}

	public override void Update()
	{
		if (!(state == "dead"))
		{
			base.Update();
			LookBack();
			CheckIfClockNeedsResetting();
			GrandmaAudio();
			CheckIfPlayerIsEdittingClock();
		}
	}

	private void CheckIfPlayerIsEdittingClock()
	{
		if (state == "check the clock" && clockBeingEditted)
		{
			base.stateMachine.ChangeState(Chasing.Instance);
		}
	}

	private void GrandmaAudio()
	{
		if (state == "patrolling")
		{
			StopOtherCoroutines(patrolSfxCo);
			if (patrolSfxCo == null)
			{
				patrolSfxCo = StartCoroutine(RandomPlayer(onPatrol, hasChanceOfPlaying: false));
			}
		}
		else if (state == "chasing")
		{
			StopOtherCoroutines(detectionSfxCo);
			if (detectionSfxCo == null)
			{
				detectionSfxCo = StartCoroutine(RandomPlayer(onDetection, hasChanceOfPlaying: true));
			}
			wasChasing = true;
		}
		if (state == "patrolling" && wasChasing)
		{
			StopOtherCoroutines(playerLostSfxCo);
			wasChasing = false;
			if (playerLostSfxCo == null)
			{
				playerLostSfxCo = StartCoroutine(RandomPlayer(onPlayerLost, hasChanceOfPlaying: true));
			}
		}
	}

	private void StopOtherCoroutines(Coroutine co)
	{
		if (co == patrolSfxCo)
		{
			if (detectionSfxCo != null)
			{
				StopCoroutine(detectionSfxCo);
				detectionSfxCo = null;
			}
			if (playerLostSfxCo != null)
			{
				StopCoroutine(playerLostSfxCo);
				playerLostSfxCo = null;
			}
		}
		else if (co == detectionSfxCo)
		{
			if (patrolSfxCo != null)
			{
				StopCoroutine(patrolSfxCo);
				patrolSfxCo = null;
			}
			if (playerLostSfxCo != null)
			{
				StopCoroutine(playerLostSfxCo);
				playerLostSfxCo = null;
			}
		}
		else if (co == playerLostSfxCo)
		{
			if (detectionSfxCo != null)
			{
				StopCoroutine(detectionSfxCo);
				detectionSfxCo = null;
			}
			if (patrolSfxCo != null)
			{
				StopCoroutine(patrolSfxCo);
				patrolSfxCo = null;
			}
		}
	}

	private IEnumerator RandomPlayer(List<AudioClip> sfxs, bool hasChanceOfPlaying)
	{
		UnityEngine.Random.InitState(DateTime.Now.Millisecond);
		float seconds = 0f;
		if (patrolSfxCo != null)
		{
			seconds = UnityEngine.Random.Range(randoTime.x, randoTime.y);
		}
		yield return new WaitForSeconds(seconds);
		if (hasChanceOfPlaying)
		{
			if (UnityEngine.Random.Range(0f, 1f) < 0.5f)
			{
				GrandmaAS.Stop();
				GrandmaAS.clip = sfxs[UnityEngine.Random.Range(0, sfxs.Count - 1)];
				GrandmaAS.Play();
			}
		}
		else
		{
			GrandmaAS.Stop();
			GrandmaAS.clip = sfxs[UnityEngine.Random.Range(0, sfxs.Count - 1)];
			GrandmaAS.Play();
		}
	}

	public override void ChaseState()
	{
		if (state == "attacking" || state == "dead" || state == "takeDamage")
		{
			if (spdChangeCo != null)
			{
				StopCoroutine(spdChangeCo);
				spdChangeCo = null;
			}
			return;
		}
		if (CanSeePlayer() && state != "chasing")
		{
			base.stateMachine.ChangeState(Chasing.Instance);
		}
		if (!(state == "chasing"))
		{
			return;
		}
		RandomizeChaseSpeed();
		if (DistanceToPlayer() > loseDist)
		{
			if (chaseCo == null)
			{
				chaseCo = StartCoroutine(LoseTimer());
			}
		}
		else if (chaseCo != null)
		{
			StopCoroutine(chaseCo);
			chaseCo = null;
		}
	}

	private void RandomizeChaseSpeed()
	{
		if (spdChangeCo == null)
		{
			spdChangeCo = StartCoroutine(SpeedChangeInterval());
		}
	}

	private IEnumerator SpeedChangeInterval()
	{
		Debug.Log("asdf");
		yield return new WaitForSeconds(UnityEngine.Random.Range(0f, 3f));
		float num = UnityEngine.Random.Range(runSpd, runSpd * 1.5f);
		runInterval = num - 1f;
		agent.speed = num;
		anim.SetFloat("RunningSteps", num * 1.2f);
		spdChangeCo = null;
	}

	public IEnumerator ResettingClock()
	{
		yield return new WaitForSeconds(1.5f);
		clockResetCo = null;
	}

	private void CheckIfClockNeedsResetting()
	{
		if (state == "patrolling" && currentClock != null)
		{
			ClockIsEdited(currentClock);
		}
	}

	public void ClockIsEdited(ClockPuzzle clock)
	{
		clockBeingEditted = true;
		if (!(state == "patrolling"))
		{
			return;
		}
		for (int i = 0; i < clocks.Count; i++)
		{
			if (clocks[i].clock == clock)
			{
				currentClockWP = clocks[i].clockWP;
				currentTaskWP = clocks[i].taskWP;
				currentClock = clocks[i].clock;
				currentTask = clocks[i].taskName;
				base.stateMachine.ChangeState(Grandma_GoToClockRoom.Instance);
			}
		}
	}

	private void LookBack()
	{
		if (CanSeePlayerBehind())
		{
			if (idleCo != null)
			{
				StopCoroutine(idleCo);
				idleCo = null;
			}
			if (rotateCo == null)
			{
				rotateCo = StartCoroutine(LookBehind());
			}
		}
	}

	private IEnumerator LookBehind()
	{
		base.stateMachine.ChangeState(Idling.Instance);
		rotateToTarget = true;
		yield return new WaitForSeconds(1.5f);
		rotateToTarget = false;
		if (!CanSeePlayer())
		{
			base.stateMachine.ChangeState(Patrolling.Instance);
		}
		rotateCo = null;
	}

	private bool CanSeePlayerBehind()
	{
		if (state != "chasing" && state != "attacking" && lookBehindFov.canSeePlayer)
		{
			return true;
		}
		return false;
	}

	public void Stabbed()
	{
		base.stateMachine.ChangeState(Dead.Instance);
	}
}
