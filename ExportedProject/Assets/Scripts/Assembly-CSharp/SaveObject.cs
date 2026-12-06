using System.Collections.Generic;
using Newtonsoft.Json.Linq;
using UnityEngine;

public class SaveObject : MonoBehaviour, ISaveable
{
	public enum SaveType
	{
		Transform = 0,
		TransformRigidbody = 1,
		Position = 2,
		Rotation = 3,
		RendererActive = 4,
		ObjectActive = 5
	}

	public SaveType saveType;

	public Dictionary<string, object> OnSave()
	{
		if (saveType == SaveType.Transform)
		{
			return new Dictionary<string, object>
			{
				{
					"obj_enabled",
					GetComponent<MeshRenderer>().enabled
				},
				{
					"position",
					base.transform.position
				},
				{
					"angles",
					base.transform.eulerAngles
				}
			};
		}
		if (saveType == SaveType.TransformRigidbody)
		{
			return new Dictionary<string, object>
			{
				{
					"obj_enabled",
					GetComponent<MeshRenderer>().enabled
				},
				{
					"position",
					base.transform.position
				},
				{
					"angles",
					base.transform.eulerAngles
				},
				{
					"rigidbody_kinematic",
					GetComponent<Rigidbody>().isKinematic
				},
				{
					"rigidbody_gravity",
					GetComponent<Rigidbody>().useGravity
				},
				{
					"rigidbody_mass",
					GetComponent<Rigidbody>().mass
				},
				{
					"rigidbody_drag",
					GetComponent<Rigidbody>().drag
				},
				{
					"rigidbody_angdrag",
					GetComponent<Rigidbody>().angularDrag
				},
				{
					"rigidbody_freeze",
					GetComponent<Rigidbody>().freezeRotation
				},
				{
					"rigidbody_velocity",
					GetComponent<Rigidbody>().velocity
				}
			};
		}
		if (saveType == SaveType.Position)
		{
			return new Dictionary<string, object> { 
			{
				"position",
				base.transform.position
			} };
		}
		if (saveType == SaveType.Rotation)
		{
			return new Dictionary<string, object> { 
			{
				"angles",
				base.transform.eulerAngles
			} };
		}
		if (saveType == SaveType.RendererActive)
		{
			return new Dictionary<string, object> { 
			{
				"obj_enabled",
				GetComponent<MeshRenderer>().enabled
			} };
		}
		if (saveType == SaveType.ObjectActive)
		{
			return new Dictionary<string, object> { 
			{
				"obj_enabled",
				base.gameObject.activeSelf
			} };
		}
		return null;
	}

	public void OnLoad(JToken token)
	{
		if (token.HasValues)
		{
			if (saveType == SaveType.Transform)
			{
				DisableObject(base.gameObject, token["obj_enabled"].ToObject<bool>());
				base.transform.position = token["position"].ToObject<Vector3>();
				base.transform.eulerAngles = token["angles"].ToObject<Vector3>();
			}
			else if (saveType == SaveType.TransformRigidbody)
			{
				DisableObject(base.gameObject, token["obj_enabled"].ToObject<bool>());
				base.transform.position = token["position"].ToObject<Vector3>();
				base.transform.eulerAngles = token["angles"].ToObject<Vector3>();
				GetComponent<Rigidbody>().isKinematic = token["rigidbody_kinematic"].ToObject<bool>();
				GetComponent<Rigidbody>().useGravity = token["rigidbody_gravity"].ToObject<bool>();
				GetComponent<Rigidbody>().mass = token["rigidbody_mass"].ToObject<float>();
				GetComponent<Rigidbody>().drag = token["rigidbody_drag"].ToObject<float>();
				GetComponent<Rigidbody>().angularDrag = token["rigidbody_angdrag"].ToObject<float>();
				GetComponent<Rigidbody>().freezeRotation = token["rigidbody_freeze"].ToObject<bool>();
				GetComponent<Rigidbody>().velocity = token["rigidbody_velocity"].ToObject<Vector3>();
			}
			else if (saveType == SaveType.Position)
			{
				base.transform.position = token["position"].ToObject<Vector3>();
			}
			else if (saveType == SaveType.Rotation)
			{
				base.transform.eulerAngles = token["angles"].ToObject<Vector3>();
			}
			else if (saveType == SaveType.RendererActive)
			{
				DisableObject(base.gameObject, token["obj_enabled"].ToObject<bool>());
			}
			else if (saveType == SaveType.ObjectActive)
			{
				base.gameObject.SetActive(token["obj_enabled"].ToObject<bool>());
			}
		}
	}

	private void DisableObject(GameObject obj, bool active)
	{
		if (!active)
		{
			if ((bool)obj.GetComponent<InteractiveItem>())
			{
				obj.GetComponent<InteractiveItem>().DisableObject(active);
				return;
			}
			obj.GetComponent<MeshRenderer>().enabled = false;
			obj.GetComponent<Collider>().enabled = false;
		}
	}
}
