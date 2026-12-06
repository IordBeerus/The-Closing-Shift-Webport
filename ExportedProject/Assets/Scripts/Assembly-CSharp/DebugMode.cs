using UnityEngine;

public class DebugMode : MonoBehaviour
{
	public GameObject debug7Sign;

	public GameObject debug8Sign;

	public GameObject debug9Sign;

	public Transform noclipParent;

	public Transform player;

	private bool changed7;

	private bool changed8;

	private bool changed9;

	private bool inDebug;

	private bool enemyFrozen;

	private void Update()
	{
		if (changed7)
		{
			debug7Sign.SetActive(value: true);
		}
		else
		{
			debug7Sign.SetActive(value: false);
		}
		if (changed9)
		{
			if (Input.GetKeyDown(KeyCode.W))
			{
				noclipParent.position += base.transform.forward * Time.deltaTime * 5f;
				if (Input.GetKeyDown(KeyCode.LeftShift))
				{
					noclipParent.position += base.transform.forward * Time.deltaTime * 10f;
				}
			}
			if (Input.GetKeyDown(KeyCode.A))
			{
				noclipParent.Translate(-base.transform.right * Time.deltaTime * 5f);
				if (Input.GetKeyDown(KeyCode.LeftShift))
				{
					noclipParent.Translate(-base.transform.right * Time.deltaTime * 10f);
				}
			}
			if (Input.GetKeyDown(KeyCode.S))
			{
				noclipParent.Translate(-base.transform.forward * Time.deltaTime * 5f);
				if (Input.GetKeyDown(KeyCode.LeftShift))
				{
					noclipParent.Translate(-base.transform.forward * Time.deltaTime * 10f);
				}
			}
			if (Input.GetKeyDown(KeyCode.D))
			{
				noclipParent.Translate(base.transform.right * Time.deltaTime * 5f);
				if (Input.GetKeyDown(KeyCode.LeftShift))
				{
					noclipParent.Translate(base.transform.right * Time.deltaTime * 10f);
				}
			}
			if (Input.GetKeyDown(KeyCode.E))
			{
				noclipParent.Translate(Vector3.up * Time.deltaTime * 5f);
				if (Input.GetKeyDown(KeyCode.LeftShift))
				{
					noclipParent.Translate(Vector3.up * Time.deltaTime * 10f);
				}
			}
			if (Input.GetKeyDown(KeyCode.Q))
			{
				noclipParent.Translate(-Vector3.up * Time.deltaTime * 5f);
				if (Input.GetKeyDown(KeyCode.LeftShift))
				{
					noclipParent.Translate(-Vector3.up * Time.deltaTime * 10f);
				}
			}
		}
		if (!Input.GetKey(KeyCode.LeftAlt) || !Input.GetKey(KeyCode.LeftControl))
		{
			return;
		}
		if (Input.GetKeyDown(KeyCode.Alpha7))
		{
			if (!changed7)
			{
				Time.timeScale = 7f;
				changed7 = true;
			}
			else
			{
				Time.timeScale = 1f;
				changed7 = false;
			}
		}
		if (Input.GetKeyDown(KeyCode.Alpha9))
		{
			if (!changed9)
			{
				Singleton<HFPS_GameManager>.Instance.LockPlayerMovementOnly();
				debug9Sign.SetActive(value: true);
				player.SetParent(noclipParent);
				changed9 = true;
			}
			else
			{
				debug9Sign.SetActive(value: false);
				player.SetParent(null);
				Singleton<HFPS_GameManager>.Instance.LockPlayerControls(Controller: true, Interact: true, CursorVisible: true);
				changed9 = false;
			}
		}
	}
}
