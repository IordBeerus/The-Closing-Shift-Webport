using UnityEngine;

[AddComponentMenu("BoneCracker Games/Realistic Car Controller/Misc/RCC Trailer Attacher")]
public class RCC_TrailerAttachPoint : MonoBehaviour
{
	private void OnTriggerEnter(Collider col)
	{
		RCC_TrailerAttachPoint component = col.gameObject.GetComponent<RCC_TrailerAttachPoint>();
		if ((bool)component)
		{
			RCC_CarControllerV3 componentInParent = component.gameObject.GetComponentInParent<RCC_CarControllerV3>();
			if ((bool)componentInParent)
			{
				base.transform.root.SendMessage("AttachTrailer", componentInParent, SendMessageOptions.DontRequireReceiver);
			}
		}
	}

	private void Reset()
	{
		if (GetComponent<BoxCollider>() == null)
		{
			base.gameObject.AddComponent<BoxCollider>().isTrigger = true;
		}
	}
}
