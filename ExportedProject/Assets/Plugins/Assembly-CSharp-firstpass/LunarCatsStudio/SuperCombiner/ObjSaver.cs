using System;
using System.IO;
using System.Text;
using UnityEngine;

namespace LunarCatsStudio.SuperCombiner
{
	public class ObjSaver
	{
		public static int _StartIndex;

		public static void SaveObjFile(GameObject obj, bool makeSubmeshes, string floderPath)
		{
			string name = obj.name;
			string filename = floderPath + "/" + name + ".obj";
			_StartIndex = 0;
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("#" + name + ".obj\n#" + DateTime.Now.ToLongDateString() + "\n#" + DateTime.Now.ToLongTimeString() + "\n#-------\n\n");
			Transform transform = obj.transform;
			Vector3 position = transform.position;
			transform.position = Vector3.zero;
			if (!makeSubmeshes)
			{
				stringBuilder.Append("g ").Append(transform.name).Append("\n");
			}
			stringBuilder.Append(processTransform(transform, makeSubmeshes));
			WriteToFile(stringBuilder.ToString(), filename);
			transform.position = position;
			_StartIndex = 0;
		}

		private static void WriteToFile(string s, string filename)
		{
			using StreamWriter streamWriter = new StreamWriter(filename);
			streamWriter.Write(s);
		}

		private static string processTransform(Transform t, bool makeSubmeshes)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("#" + t.name + "\n#-------\n");
			if (makeSubmeshes)
			{
				stringBuilder.Append("g ").Append(t.name).Append("\n");
			}
			MeshFilter component = t.GetComponent<MeshFilter>();
			SkinnedMeshRenderer component2 = t.GetComponent<SkinnedMeshRenderer>();
			if ((bool)component)
			{
				stringBuilder.Append(MeshToString(component.sharedMesh, component.GetComponent<Renderer>().sharedMaterials, t));
			}
			if ((bool)component2)
			{
				stringBuilder.Append(MeshToString(component2.sharedMesh, component2.sharedMaterials, t));
			}
			for (int i = 0; i < t.childCount; i++)
			{
				stringBuilder.Append(processTransform(t.GetChild(i), makeSubmeshes));
			}
			return stringBuilder.ToString();
		}

		public static string MeshToString(Mesh m, Material[] mats, Transform t)
		{
			Quaternion localRotation = t.localRotation;
			int num = 0;
			if (!m)
			{
				return "####Error####";
			}
			StringBuilder stringBuilder = new StringBuilder();
			Vector3[] vertices = m.vertices;
			foreach (Vector3 position in vertices)
			{
				Vector3 vector = t.TransformPoint(position);
				num++;
				stringBuilder.Append($"v {vector.x} {vector.y} {0f - vector.z}\n");
			}
			stringBuilder.Append("\n");
			vertices = m.normals;
			foreach (Vector3 vector2 in vertices)
			{
				Vector3 vector3 = localRotation * vector2;
				stringBuilder.Append($"vn {0f - vector3.x} {0f - vector3.y} {vector3.z}\n");
			}
			stringBuilder.Append("\n");
			Vector2[] uv = m.uv;
			for (int i = 0; i < uv.Length; i++)
			{
				Vector3 vector4 = uv[i];
				stringBuilder.Append($"vt {vector4.x} {vector4.y}\n");
			}
			for (int j = 0; j < m.subMeshCount; j++)
			{
				stringBuilder.Append("\n");
				stringBuilder.Append("usemtl ").Append(mats[j].name).Append("\n");
				stringBuilder.Append("usemap ").Append(mats[j].name).Append("\n");
				int[] triangles = m.GetTriangles(j);
				for (int k = 0; k < triangles.Length; k += 3)
				{
					stringBuilder.Append(string.Format("f {1}/{1}/{1} {0}/{0}/{0} {2}/{2}/{2}\n", triangles[k] + 1 + _StartIndex, triangles[k + 1] + 1 + _StartIndex, triangles[k + 2] + 1 + _StartIndex));
				}
			}
			_StartIndex += num;
			return stringBuilder.ToString();
		}
	}
}
