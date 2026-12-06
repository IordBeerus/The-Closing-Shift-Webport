using UnityEngine;

public class ToggleMaterialEmission : MonoBehaviour
{
	public void ToggleEmission(bool toggle)
	{
		if (toggle)
		{
			GetComponent<Material>().EnableKeyword("_EMISSION");
		}
		else
		{
			GetComponent<Material>().DisableKeyword("_EMISSION");
		}
	}
}
