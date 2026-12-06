using UnityEngine;

public class ObjectiveNotification : MonoBehaviour
{
	public void CompleteObjective()
	{
		Object.Destroy(base.gameObject);
	}
}
