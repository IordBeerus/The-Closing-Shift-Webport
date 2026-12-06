using System;
using System.Reflection;
using UnityEngine;

namespace LunarCatsStudio.SuperCombiner
{
	public class CollidersHandler : MonoBehaviour
	{
		public static GameObject CreateNewCollider(Transform parent, Collider originalCollider)
		{
			GameObject gameObject = new GameObject(originalCollider.name);
			gameObject.transform.parent = parent.transform;
			gameObject.transform.position = originalCollider.transform.position;
			gameObject.transform.rotation = originalCollider.transform.rotation;
			gameObject.transform.localScale = originalCollider.transform.localScale;
			Type type = originalCollider.GetType();
			if (type == typeof(BoxCollider))
			{
				gameObject.AddComponent<BoxCollider>();
			}
			else if (type == typeof(SphereCollider))
			{
				gameObject.AddComponent<SphereCollider>();
			}
			else if (type == typeof(CapsuleCollider))
			{
				gameObject.AddComponent<CapsuleCollider>();
			}
			else if (type == typeof(MeshCollider))
			{
				gameObject.AddComponent<MeshCollider>();
			}
			else if (type == typeof(TerrainCollider))
			{
				gameObject.AddComponent<TerrainCollider>();
			}
			Collider component = gameObject.GetComponent<Collider>();
			FieldInfo[] fields = type.GetFields();
			foreach (FieldInfo fieldInfo in fields)
			{
				fieldInfo.SetValue(component, fieldInfo.GetValue(originalCollider));
			}
			PropertyInfo[] properties = type.GetProperties();
			foreach (PropertyInfo propertyInfo in properties)
			{
				if (propertyInfo.CanWrite && !propertyInfo.Name.Equals("name"))
				{
					propertyInfo.SetValue(component, propertyInfo.GetValue(originalCollider, null), null);
				}
			}
			return gameObject;
		}
	}
}
