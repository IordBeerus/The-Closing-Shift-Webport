using UnityEngine;

public class ObjectFaceTarget : MonoBehaviour
{
	public enum ActivationType
	{
		Interact = 0,
		Trigger = 1,
		Start = 2,
		Script = 3,
		FaceAllTheTime = 4
	}

	public ActivationType activationType;

	public bool ignoreY = true;

	public Transform target;

	private InteractManager intManager;

	private void Start()
	{
		intManager = InteractManager.Instance;
		base.gameObject.layer = LayerMask.NameToLayer(intManager.InteractLayer);
	}

	private void Update()
	{
		if (activationType == ActivationType.Start && base.isActiveAndEnabled && base.gameObject.activeSelf)
		{
			Activation();
		}
		if (InteractManager.InteractingObject == base.gameObject && activationType == ActivationType.Interact && Input.GetKeyDown(InteractManager.interactKey))
		{
			Activation();
		}
		if (activationType == ActivationType.FaceAllTheTime)
		{
			Activation();
		}
	}

	public void Activation()
	{
		Vector3 forward = target.position - base.transform.position;
		if (ignoreY)
		{
			forward.y = 0f;
		}
		base.transform.rotation = Quaternion.LookRotation(forward);
	}
}
