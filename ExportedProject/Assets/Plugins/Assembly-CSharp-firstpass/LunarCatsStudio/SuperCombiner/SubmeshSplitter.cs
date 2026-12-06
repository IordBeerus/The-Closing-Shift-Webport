using UnityEngine;

namespace LunarCatsStudio.SuperCombiner
{
	public class SubmeshSplitter
	{
		public static Mesh ExtractSubmesh(Mesh mesh, int index)
		{
			return CreateMeshFromSubmesh(mesh, new int[1] { index }, index);
		}

		public static MeshRenderer SplitSubmeshes(MeshFilter meshFilter, int[] subMeshesIndex, int index)
		{
			if (subMeshesIndex.Length == 0)
			{
				Logger.Instance.AddLog("SuperCombiner", "Could not split submeshes of mesh " + meshFilter?.ToString() + " because indexes is null", Logger.LogLevel.LOG_ERROR);
				return null;
			}
			if (meshFilter.sharedMesh == null)
			{
				Logger.Instance.AddLog("SuperCombiner", "Could not split submeshes of mesh " + meshFilter?.ToString() + " because it has no mesh", Logger.LogLevel.LOG_ERROR);
				return null;
			}
			Mesh sharedMesh = meshFilter.sharedMesh;
			Material[] sharedMaterials = meshFilter.GetComponent<MeshRenderer>().sharedMaterials;
			Material[] array = new Material[subMeshesIndex.Length];
			for (int i = 0; i < subMeshesIndex.Length; i++)
			{
				array[i] = sharedMaterials[subMeshesIndex[0]];
			}
			Mesh newMesh_p = CreateMeshFromSubmesh(sharedMesh, subMeshesIndex, index);
			return GenerateGameObject(meshFilter.transform, skinnedMesh: false, meshFilter.gameObject.name, newMesh_p, array).GetComponent<MeshRenderer>();
		}

		public static SkinnedMeshRenderer SplitSubmeshes(SkinnedMeshRenderer skinnedMesh, int[] subMeshesIndex, int index)
		{
			if (subMeshesIndex.Length == 0)
			{
				Logger.Instance.AddLog("SuperCombiner", "Could not split submeshes of mesh " + skinnedMesh?.ToString() + " because indexes is null", Logger.LogLevel.LOG_ERROR);
				return null;
			}
			if (skinnedMesh.sharedMesh == null)
			{
				Logger.Instance.AddLog("SuperCombiner", "Could not split submeshes of mesh " + skinnedMesh?.ToString() + " because it has no mesh", Logger.LogLevel.LOG_ERROR);
				return null;
			}
			Mesh sharedMesh = skinnedMesh.sharedMesh;
			Material[] sharedMaterials = skinnedMesh.sharedMaterials;
			Material[] array = new Material[subMeshesIndex.Length];
			for (int i = 0; i < subMeshesIndex.Length; i++)
			{
				array[i] = sharedMaterials[subMeshesIndex[0]];
			}
			Mesh newMesh_p = CreateMeshFromSubmesh(sharedMesh, subMeshesIndex, index);
			return GenerateGameObject(skinnedMesh.transform, skinnedMesh: true, skinnedMesh.gameObject.name, newMesh_p, array).GetComponent<SkinnedMeshRenderer>();
		}

		private static Mesh CreateMeshFromSubmesh(Mesh mesh, int[] subMeshesIndex, int index)
		{
			Vector3[] vertices = mesh.vertices;
			Vector3[] normals = mesh.normals;
			Vector4[] tangents = mesh.tangents;
			Color[] colors = mesh.colors;
			Vector2[] uv = mesh.uv;
			Vector2[] uv2 = mesh.uv2;
			Mesh mesh2 = new Mesh();
			mesh2.name = mesh.name + "_" + index;
			mesh2.vertices = vertices;
			mesh2.normals = normals;
			mesh2.tangents = tangents;
			mesh2.colors = colors;
			mesh2.uv = uv;
			mesh2.uv2 = uv2;
			mesh2.subMeshCount = subMeshesIndex.Length;
			for (int i = 0; i < subMeshesIndex.Length; i++)
			{
				int[] triangles = mesh.GetTriangles(subMeshesIndex[i]);
				int[] indices = mesh.GetIndices(subMeshesIndex[i]);
				MeshTopology topology = mesh.GetTopology(subMeshesIndex[i]);
				mesh2.SetIndices(indices, topology, i);
				mesh2.SetTriangles(triangles, i);
			}
			return mesh2;
		}

		private static GameObject GenerateGameObject(Transform parent, bool skinnedMesh, string name_p, Mesh newMesh_p, Material[] mat)
		{
			GameObject gameObject = new GameObject(name_p);
			gameObject.transform.SetParent(parent);
			gameObject.transform.localPosition = Vector3.zero;
			gameObject.transform.localRotation = Quaternion.identity;
			gameObject.transform.localScale = Vector3.one;
			gameObject.AddComponent<MeshFilter>().mesh = newMesh_p;
			if (skinnedMesh)
			{
				gameObject.AddComponent<SkinnedMeshRenderer>().materials = mat;
			}
			else
			{
				gameObject.AddComponent<MeshRenderer>().materials = mat;
			}
			return gameObject;
		}
	}
}
