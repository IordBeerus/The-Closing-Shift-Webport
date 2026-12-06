using UnityEngine;

[ExecuteInEditMode]
public class MagicLightSource : MonoBehaviour
{
	public Material reveal1;

	public Material reveal2;

	public Material reveal3;

	public Material reveal4;

	public Material reveal5;

	public Light lightComp;

	private AM_Inventory inventory;

	private void Start()
	{
		inventory = AM_Inventory.Instance;
	}

	private void Update()
	{
		if (inventory != null && (bool)inventory.itemInHand && inventory.itemInHand.name == "UVLight")
		{
			reveal1.SetVector("_LightPosition", lightComp.transform.position);
			reveal1.SetVector("_LightDirection", -lightComp.transform.forward);
			reveal1.SetFloat("_LightAngle", lightComp.spotAngle);
			reveal2.SetVector("_LightPosition", lightComp.transform.position);
			reveal2.SetVector("_LightDirection", -lightComp.transform.forward);
			reveal2.SetFloat("_LightAngle", lightComp.spotAngle);
			reveal3.SetVector("_LightPosition", lightComp.transform.position);
			reveal3.SetVector("_LightDirection", -lightComp.transform.forward);
			reveal3.SetFloat("_LightAngle", lightComp.spotAngle);
			reveal4.SetVector("_LightPosition", lightComp.transform.position);
			reveal4.SetVector("_LightDirection", -lightComp.transform.forward);
			reveal4.SetFloat("_LightAngle", lightComp.spotAngle);
			reveal5.SetVector("_LightPosition", lightComp.transform.position);
			reveal5.SetVector("_LightDirection", -lightComp.transform.forward);
			reveal5.SetFloat("_LightAngle", lightComp.spotAngle);
		}
	}

	private void OnDisable()
	{
		reveal1.SetFloat("_LightAngle", 0f);
		reveal2.SetFloat("_LightAngle", 0f);
		reveal3.SetFloat("_LightAngle", 0f);
		reveal4.SetFloat("_LightAngle", 0f);
		reveal5.SetFloat("_LightAngle", 0f);
	}
}
