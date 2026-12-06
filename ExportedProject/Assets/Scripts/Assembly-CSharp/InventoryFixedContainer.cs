using UnityEngine;

public class InventoryFixedContainer : MonoBehaviour
{
	public string ContainerName;

	public void UseObject()
	{
		Singleton<Inventory>.Instance.ShowFixedInventoryContainer(ContainerName);
	}
}
