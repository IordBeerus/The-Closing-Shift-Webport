using System;
using UnityEngine;

[AddComponentMenu("BoneCracker Games/Realistic Car Controller/Misc/RCC Truck Trailer")]
[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(ConfigurableJoint))]
public class RCC_TruckTrailer : MonoBehaviour
{
	[Serializable]
	public class TrailerWheel
	{
		public WheelCollider wheelCollider;

		public Transform wheelModel;

		public void Torque(float torque)
		{
			wheelCollider.motorTorque = torque;
		}

		public void Brake(float torque)
		{
			wheelCollider.brakeTorque = torque;
		}
	}

	private class JointRestrictions
	{
		public ConfigurableJointMotion motionX;

		public ConfigurableJointMotion motionY;

		public ConfigurableJointMotion motionZ;

		public ConfigurableJointMotion angularMotionX;

		public ConfigurableJointMotion angularMotionY;

		public ConfigurableJointMotion angularMotionZ;

		public void Get(ConfigurableJoint configurableJoint)
		{
			motionX = configurableJoint.xMotion;
			motionY = configurableJoint.yMotion;
			motionZ = configurableJoint.zMotion;
			angularMotionX = configurableJoint.angularXMotion;
			angularMotionY = configurableJoint.angularYMotion;
			angularMotionZ = configurableJoint.angularZMotion;
		}

		public void Set(ConfigurableJoint configurableJoint)
		{
			configurableJoint.xMotion = motionX;
			configurableJoint.yMotion = motionY;
			configurableJoint.zMotion = motionZ;
			configurableJoint.angularXMotion = angularMotionX;
			configurableJoint.angularYMotion = angularMotionY;
			configurableJoint.angularZMotion = angularMotionZ;
		}

		public void Reset(ConfigurableJoint configurableJoint)
		{
			configurableJoint.xMotion = ConfigurableJointMotion.Free;
			configurableJoint.yMotion = ConfigurableJointMotion.Free;
			configurableJoint.zMotion = ConfigurableJointMotion.Free;
			configurableJoint.angularXMotion = ConfigurableJointMotion.Free;
			configurableJoint.angularYMotion = ConfigurableJointMotion.Free;
			configurableJoint.angularZMotion = ConfigurableJointMotion.Free;
		}
	}

	private RCC_CarControllerV3 carController;

	private Rigidbody rigid;

	private ConfigurableJoint joint;

	public TrailerWheel[] trailerWheels;

	public Transform COM;

	public GameObject legs;

	private bool isSleeping;

	private float timer;

	public bool attached;

	private JointRestrictions jointRestrictions = new JointRestrictions();

	private RCC_Light[] lights;

	private void Start()
	{
		rigid = GetComponent<Rigidbody>();
		joint = GetComponentInParent<ConfigurableJoint>();
		jointRestrictions.Get(joint);
		rigid.interpolation = RigidbodyInterpolation.None;
		rigid.interpolation = RigidbodyInterpolation.Interpolate;
		joint.configuredInWorldSpace = true;
		if ((bool)joint.connectedBody)
		{
			AttachTrailer(joint.connectedBody.gameObject.GetComponent<RCC_CarControllerV3>());
			return;
		}
		carController = null;
		joint.connectedBody = null;
		jointRestrictions.Reset(joint);
	}

	private void FixedUpdate()
	{
		attached = joint.connectedBody;
		rigid.centerOfMass = base.transform.InverseTransformPoint(COM.transform.position);
		if ((bool)carController)
		{
			for (int i = 0; i < trailerWheels.Length; i++)
			{
				trailerWheels[i].Torque(carController.throttleInput * (attached ? 1f : 0f));
				trailerWheels[i].Brake(attached ? 0f : 5000f);
			}
		}
	}

	private void Update()
	{
		if (rigid.velocity.magnitude < 0.01f && Mathf.Abs(rigid.angularVelocity.magnitude) < 0.01f)
		{
			isSleeping = true;
		}
		else
		{
			isSleeping = false;
		}
		if (timer > 0f)
		{
			timer -= Time.deltaTime;
		}
		timer = Mathf.Clamp01(timer);
		WheelAlign();
	}

	public void WheelAlign()
	{
		if (isSleeping)
		{
			return;
		}
		for (int i = 0; i < trailerWheels.Length; i++)
		{
			if (!trailerWheels[i].wheelModel)
			{
				Debug.LogError(base.transform.name + " wheel of the " + base.transform.name + " is missing wheel model. This wheel is disabled");
				base.enabled = false;
				break;
			}
			Vector3 pos = Vector3.zero;
			Quaternion quat = Quaternion.identity;
			trailerWheels[i].wheelCollider.GetWorldPose(out pos, out quat);
			trailerWheels[i].wheelModel.transform.position = pos;
			trailerWheels[i].wheelModel.transform.rotation = quat;
		}
	}

	public void DetachTrailer()
	{
		carController.attachedTrailer = null;
		carController = null;
		lights = null;
		timer = 1f;
		joint.connectedBody = null;
		jointRestrictions.Reset(joint);
		if ((bool)legs)
		{
			legs.SetActive(value: true);
		}
		if ((bool)RCC_SceneManager.Instance.activePlayerCamera && RCC_SceneManager.Instance.activePlayerCamera.TPSAutoFocus)
		{
			StartCoroutine(RCC_SceneManager.Instance.activePlayerCamera.AutoFocus());
		}
	}

	public void AttachTrailer(RCC_CarControllerV3 vehicle)
	{
		if (!(timer > 0f))
		{
			carController = vehicle;
			lights = base.gameObject.GetComponentsInChildren<RCC_Light>();
			timer = 1f;
			joint.connectedBody = vehicle.rigid;
			joint.autoConfigureConnectedAnchor = false;
			Vector3 connectedAnchor = joint.connectedAnchor;
			connectedAnchor.x = 0f;
			joint.connectedAnchor = connectedAnchor;
			jointRestrictions.Set(joint);
			if ((bool)legs)
			{
				legs.SetActive(value: false);
			}
			RCC_Light[] array = lights;
			foreach (RCC_Light obj in array)
			{
				obj.carController = carController;
				obj.Init();
			}
			vehicle.attachedTrailer = this;
			if ((bool)RCC_SceneManager.Instance.activePlayerCamera && RCC_SceneManager.Instance.activePlayerCamera.TPSAutoFocus)
			{
				StartCoroutine(RCC_SceneManager.Instance.activePlayerCamera.AutoFocus(base.transform, carController.transform));
			}
		}
	}

	private void Reset()
	{
		if (COM == null)
		{
			GameObject gameObject = new GameObject("COM");
			gameObject.transform.SetParent(base.transform, worldPositionStays: false);
			gameObject.transform.localPosition = Vector3.zero;
			gameObject.transform.localRotation = Quaternion.identity;
			gameObject.transform.localScale = Vector3.one;
			COM = gameObject.transform;
		}
		if (base.transform.Find("Wheel Models") == null)
		{
			GameObject obj = new GameObject("Wheel Models");
			obj.transform.SetParent(base.transform, worldPositionStays: false);
			obj.transform.localPosition = Vector3.zero;
			obj.transform.localRotation = Quaternion.identity;
			obj.transform.localScale = Vector3.one;
		}
		if (base.transform.Find("Wheel Colliders") == null)
		{
			GameObject obj2 = new GameObject("Wheel Colliders");
			obj2.transform.SetParent(base.transform, worldPositionStays: false);
			obj2.transform.localPosition = Vector3.zero;
			obj2.transform.localRotation = Quaternion.identity;
			obj2.transform.localScale = Vector3.one;
		}
		GetComponent<Rigidbody>().mass = 5000f;
	}
}
