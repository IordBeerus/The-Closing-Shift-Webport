using System.Collections;
using UnityEngine;

public class CarDriving : MonoBehaviour
{
	public Transform playerPos;

	public Transform getOutPos;

	private HFPS_GameManager gameManager;

	private bool onCar;

	private InputController input;

	private KeyCode forwardKey;

	private IT_Car car;

	private void Start()
	{
		gameManager = Singleton<HFPS_GameManager>.Instance;
		input = Singleton<InputController>.Instance;
		car = GetComponent<IT_Car>();
	}

	private void Update()
	{
		if (input.HasInputs())
		{
			forwardKey = input.GetInput("Forward");
		}
		if (!onCar)
		{
			return;
		}
		gameManager.Player.transform.position = playerPos.position;
		if (Input.GetKey(forwardKey))
		{
			if (!car.moving)
			{
				car.StartMoving();
			}
		}
		else if (car.moving)
		{
			car.StopMoving();
		}
	}

	public void StartDriving()
	{
		gameManager.Player.transform.SetParent(playerPos);
		gameManager.LockPlayerMovementOnly();
		Singleton<PlayerController>.Instance.gravity = 0f;
		gameManager.Player.GetComponent<CharacterController>().enabled = false;
		onCar = true;
	}

	public void StopDriving()
	{
		StartCoroutine(StopEngine());
	}

	private IEnumerator StopEngine()
	{
		onCar = false;
		yield return new WaitForSeconds(3f);
		gameManager.Player.transform.parent = null;
		gameManager.LockPlayerControls(Controller: true);
		Singleton<PlayerController>.Instance.gravity = 24f;
		gameManager.Player.GetComponent<CharacterController>().enabled = true;
		gameManager.Player.transform.position = getOutPos.position;
	}
}
