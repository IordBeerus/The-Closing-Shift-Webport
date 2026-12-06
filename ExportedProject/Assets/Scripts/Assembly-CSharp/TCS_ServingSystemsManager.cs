using UnityEngine;

public class TCS_ServingSystemsManager : MonoBehaviour
{
	public delegate void StartServe();

	public delegate void EndServe();

	public static TCS_ServingSystemsManager Instance;

	public StartServe startServe;

	public StartServe endServe;

	public AudioClip wrongIngredient;

	public TCS_OrderStickerMachine orderMachineCounter;

	public TCS_OrderStickerMachine orderMachineDriveThru;

	private void Awake()
	{
		Instance = this;
	}

	public void StartServing()
	{
		if (startServe != null)
		{
			startServe();
		}
	}

	public void EndServing()
	{
		if (endServe != null)
		{
			endServe();
		}
	}
}
