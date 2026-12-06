using UnityEngine;

[AddComponentMenu("BoneCracker Games/Realistic Car Controller/Misc/RCC Spawner")]
public class RCC_Spawner : MonoBehaviour
{
	private void Start()
	{
		int num = PlayerPrefs.GetInt("SelectedRCCVehicle", 0);
		RCC.SpawnRCC(RCC_DemoVehicles.Instance.vehicles[num], base.transform.position, base.transform.rotation, registerAsPlayerVehicle: true, isControllable: true, isEngineRunning: true);
	}
}
