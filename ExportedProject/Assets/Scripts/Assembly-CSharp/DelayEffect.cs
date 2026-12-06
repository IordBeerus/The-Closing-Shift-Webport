using UnityEngine;

public class DelayEffect : MonoBehaviour
{
	public float amount = 0.02f;

	public float maxAmount = 0.03f;

	public float smooth = 3f;

	private Vector3 def;

	[HideInInspector]
	public bool isEnabled;

	private void Start()
	{
		isEnabled = true;
		def = base.transform.localPosition;
	}

	private void Update()
	{
		if (Cursor.lockState != CursorLockMode.None)
		{
			float num = (0f - Input.GetAxis("Mouse X")) * amount;
			float num2 = (0f - Input.GetAxis("Mouse Y")) * amount;
			if (num > maxAmount)
			{
				num = maxAmount;
			}
			if (num < 0f - maxAmount)
			{
				num = 0f - maxAmount;
			}
			if (num2 > maxAmount)
			{
				num2 = maxAmount;
			}
			if (num2 < 0f - maxAmount)
			{
				num2 = 0f - maxAmount;
			}
			if (isEnabled)
			{
				Vector3 b = new Vector3(def.x + num, def.y + num2, def.z);
				base.transform.localPosition = Vector3.Lerp(base.transform.localPosition, b, Time.deltaTime * smooth);
			}
		}
	}
}
