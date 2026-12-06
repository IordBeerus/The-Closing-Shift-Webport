using UnityEngine;

public class SmoothFlashlight : MonoBehaviour
{
	public float speed = 3f;

	private Vector3 vectOffset;

	private GameObject goFollow;

	private Light lite;

	private AM_Inventory inventory;

	private bool hasFL = true;

	private void Start()
	{
		goFollow = Camera.main.gameObject;
		base.transform.position = goFollow.transform.position;
		vectOffset = base.transform.position - goFollow.transform.position;
		lite = GetComponent<Light>();
		inventory = AM_Inventory.Instance;
	}

	private void Update()
	{
		if (hasFL)
		{
			base.transform.position = goFollow.transform.position + vectOffset;
			base.transform.rotation = Quaternion.Slerp(base.transform.rotation, goFollow.transform.rotation, speed * Time.deltaTime);
			if (Input.GetKeyDown(KeyCode.F) && lite != null)
			{
				lite.enabled = !lite.enabled;
			}
			lite.enabled = true;
		}
		else
		{
			lite.enabled = false;
		}
	}
}
