using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace LunarCatsStudio.SuperCombiner
{
	public class MeshCombiner
	{
		private string _sessionName = "";

		private Dictionary<string, BlendShapeFrame> blendShapes = new Dictionary<string, BlendShapeFrame>();

		private int _vertexOffset;

		private bool _generateUv2 = true;

		private CombinedResult _combinedResult;

		public CombinedResult CombinedResult
		{
			set
			{
				_combinedResult = value;
			}
		}

		public void SetParameters(string sessionName_p, bool generateUv2_p)
		{
			_sessionName = sessionName_p;
			_generateUv2 = generateUv2_p;
		}

		public void Clear()
		{
			blendShapes.Clear();
			_vertexOffset = 0;
		}

		public List<GameObject> CombineToMeshes(List<MeshRenderer> meshRenderers, List<SkinnedMeshRenderer> skinnedMeshRenderers, Transform parent, int combinedIndex)
		{
			List<GameObject> list = new List<GameObject>();
			CombineInstanceID combineInstanceID = new CombineInstanceID();
			int num = 0;
			int number = 0;
			for (int i = 0; i < meshRenderers.Count; i++)
			{
				for (int j = 0; j < meshRenderers[i].GetComponent<MeshFilter>().sharedMesh.subMeshCount; j++)
				{
					Mesh mesh = SubmeshSplitter.ExtractSubmesh(meshRenderers[i].GetComponent<MeshFilter>().sharedMesh, j);
					num += mesh.vertexCount;
					Matrix4x4 matrix = parent.transform.worldToLocalMatrix * meshRenderers[i].transform.localToWorldMatrix;
					combineInstanceID.AddRange(CreateCombinedInstances(mesh, new Material[1] { meshRenderers[i].sharedMaterials[j] }, meshRenderers[i].gameObject.GetInstanceID(), meshRenderers[i].gameObject.name, matrix, combinedIndex));
				}
			}
			for (int k = 0; k < skinnedMeshRenderers.Count; k++)
			{
				for (int l = 0; l < meshRenderers[k].GetComponent<MeshFilter>().sharedMesh.subMeshCount; l++)
				{
					Mesh mesh2 = SubmeshSplitter.ExtractSubmesh(skinnedMeshRenderers[k].sharedMesh, l);
					_vertexOffset += mesh2.vertexCount;
					num += mesh2.vertexCount;
					Matrix4x4 matrix2 = parent.transform.worldToLocalMatrix * skinnedMeshRenderers[k].transform.localToWorldMatrix;
					combineInstanceID.AddRange(CreateCombinedInstances(mesh2, new Material[1] { skinnedMeshRenderers[k].sharedMaterials[l] }, skinnedMeshRenderers[k].GetInstanceID(), skinnedMeshRenderers[k].gameObject.name, matrix2, combinedIndex));
				}
			}
			if (combineInstanceID.Count() > 0)
			{
				list.Add(CreateCombinedMeshGameObject(combineInstanceID, parent, number, combinedIndex));
			}
			return list;
		}

		public List<GameObject> CombineToSkinnedMeshes(List<MeshRenderer> meshRenderers, List<SkinnedMeshRenderer> skinnedMeshRenderers, Transform parent, int combinedIndex)
		{
			List<GameObject> list = new List<GameObject>();
			CombineInstanceID combineInstanceID = new CombineInstanceID();
			int num = 0;
			int number = 0;
			List<BoneWeight> list2 = new List<BoneWeight>();
			List<Transform> list3 = new List<Transform>();
			List<Matrix4x4> list4 = new List<Matrix4x4>();
			Dictionary<int, Transform> dictionary = new Dictionary<int, Transform>();
			Dictionary<int, Transform> dictionary2 = new Dictionary<int, Transform>();
			int num2 = 0;
			for (int i = 0; i < skinnedMeshRenderers.Count; i++)
			{
				Transform[] bones = skinnedMeshRenderers[i].bones;
				foreach (Transform transform in bones)
				{
					if (!dictionary.ContainsKey(transform.GetInstanceID()))
					{
						dictionary.Add(transform.GetInstanceID(), transform);
					}
				}
			}
			Transform[] array = FindRootBone(dictionary);
			for (int k = 0; k < array.Length; k++)
			{
				GameObject gameObject = new GameObject("rootBone" + k);
				gameObject.transform.position = array[k].position;
				gameObject.transform.parent = parent;
				gameObject.transform.localPosition -= array[k].localPosition;
				gameObject.transform.localRotation = Quaternion.identity;
				GameObject gameObject2 = InstantiateCopy(array[k].gameObject);
				gameObject2.transform.position = array[k].position;
				gameObject2.transform.rotation = array[k].rotation;
				gameObject2.transform.parent = gameObject.transform;
				gameObject2.AddComponent<MeshRenderer>();
				GetOrignialToNewBonesCorrespondancy(array[k], gameObject2.transform, dictionary2);
			}
			Animator[] componentsInChildren = parent.parent.GetComponentsInChildren<Animator>();
			foreach (Animator animator in componentsInChildren)
			{
				Transform[] componentsInChildren2 = animator.GetComponentsInChildren<Transform>();
				Transform transform2 = FindTransformForAnimator(componentsInChildren2, array, animator);
				if (transform2 != null)
				{
					CopyAnimator(animator, dictionary2[transform2.GetInstanceID()].parent.gameObject);
				}
			}
			for (int l = 0; l < skinnedMeshRenderers.Count; l++)
			{
				Mesh mesh = copyMesh(skinnedMeshRenderers[l].sharedMesh, skinnedMeshRenderers[l].GetInstanceID().ToString());
				_vertexOffset += mesh.vertexCount;
				num += skinnedMeshRenderers[l].sharedMesh.vertexCount;
				BoneWeight[] boneWeights = skinnedMeshRenderers[l].sharedMesh.boneWeights;
				for (int j = 0; j < boneWeights.Length; j++)
				{
					BoneWeight item = boneWeights[j];
					item.boneIndex0 += num2;
					item.boneIndex1 += num2;
					item.boneIndex2 += num2;
					item.boneIndex3 += num2;
					list2.Add(item);
				}
				num2 += skinnedMeshRenderers[l].bones.Length;
				Transform[] bones = skinnedMeshRenderers[l].bones;
				foreach (Transform transform3 in bones)
				{
					list3.Add(dictionary2[transform3.GetInstanceID()]);
					list4.Add(transform3.worldToLocalMatrix * parent.transform.localToWorldMatrix);
				}
				Matrix4x4 matrix = parent.transform.worldToLocalMatrix * skinnedMeshRenderers[l].transform.localToWorldMatrix;
				combineInstanceID.AddRange(CreateCombinedInstances(mesh, skinnedMeshRenderers[l].sharedMaterials, skinnedMeshRenderers[l].GetInstanceID(), skinnedMeshRenderers[l].gameObject.name, matrix, combinedIndex));
			}
			if (combineInstanceID.Count() > 0)
			{
				GameObject gameObject3 = CreateCombinedSkinnedMeshGameObject(combineInstanceID, parent, number, combinedIndex);
				SkinnedMeshRenderer component = gameObject3.GetComponent<SkinnedMeshRenderer>();
				AssignParametersToSkinnedMesh(component, list3, list2, list4);
				list.Add(gameObject3);
			}
			return list;
		}

		private void AssignParametersToSkinnedMesh(SkinnedMeshRenderer skin, List<Transform> bones, List<BoneWeight> boneWeights, List<Matrix4x4> bindposes)
		{
			if (boneWeights.Count > 0)
			{
				for (int i = boneWeights.Count; i < skin.sharedMesh.vertexCount; i++)
				{
					boneWeights.Add(boneWeights[0]);
				}
			}
			skin.bones = bones.ToArray();
			skin.sharedMesh.boneWeights = boneWeights.ToArray();
			skin.sharedMesh.bindposes = bindposes.ToArray();
			skin.sharedMesh.RecalculateBounds();
			skin.sharedMesh.RecalculateNormals();
			bones.Clear();
			boneWeights.Clear();
			bindposes.Clear();
			_vertexOffset = 0;
		}

		private void CopyAnimator(Animator anim, GameObject target)
		{
			if (target.GetComponentsInChildren<Animator>().Length == 0)
			{
				Animator animator = target.AddComponent(typeof(Animator)) as Animator;
				if (animator != null)
				{
					animator.applyRootMotion = anim.applyRootMotion;
					animator.avatar = anim.avatar;
					animator.updateMode = anim.updateMode;
					animator.cullingMode = anim.cullingMode;
					animator.runtimeAnimatorController = anim.runtimeAnimatorController;
				}
			}
		}

		private Transform FindTransformForAnimator(Transform[] children, Transform[] rootBones, Animator anim)
		{
			foreach (Transform transform in children)
			{
				for (int j = 0; j < rootBones.Length; j++)
				{
					if (transform.Equals(rootBones[j]))
					{
						return rootBones[j];
					}
				}
			}
			return null;
		}

		private void GetOrignialToNewBonesCorrespondancy(Transform rootBone, Transform newRootBone, Dictionary<int, Transform> originToNewBoneMap)
		{
			Transform[] componentsInChildren = rootBone.GetComponentsInChildren<Transform>();
			Transform[] componentsInChildren2 = newRootBone.GetComponentsInChildren<Transform>();
			for (int i = 0; i < componentsInChildren2.Length; i++)
			{
				if (!originToNewBoneMap.ContainsKey(componentsInChildren[i].GetInstanceID()))
				{
					originToNewBoneMap.Add(componentsInChildren[i].GetInstanceID(), componentsInChildren2[i]);
				}
				else
				{
					Logger.Instance.AddLog("SuperCombiner", " Found duplicated root bone: " + componentsInChildren[i], Logger.LogLevel.LOG_WARNING);
				}
			}
		}

		private Transform[] FindRootBone(Dictionary<int, Transform> bones)
		{
			List<Transform> list = new List<Transform>();
			List<Transform> list2 = new List<Transform>(bones.Values);
			if (list2.Count == 0)
			{
				return list.ToArray();
			}
			Transform transform = list2.ToArray()[0];
			while (transform.parent != null)
			{
				if (bones.ContainsKey(transform.parent.GetInstanceID()))
				{
					transform = transform.parent;
					continue;
				}
				list.Add(transform.parent);
				Transform[] componentsInChildren = transform.parent.GetComponentsInChildren<Transform>();
				foreach (Transform transform2 in componentsInChildren)
				{
					bones.Remove(transform2.GetInstanceID());
					if (transform2 != transform.parent && list.Contains(transform2))
					{
						list.Remove(transform2);
					}
				}
				Transform[] array = new List<Transform>(bones.Values).ToArray();
				if (array.Length == 0)
				{
					break;
				}
				transform = array[0];
			}
			return list.ToArray();
		}

		private GameObject InstantiateCopy(GameObject original)
		{
			GameObject gameObject = Object.Instantiate(original);
			gameObject.transform.parent = original.transform.parent;
			gameObject.transform.localPosition = original.transform.localPosition;
			gameObject.transform.localRotation = original.transform.localRotation;
			gameObject.transform.localScale = original.transform.localScale;
			gameObject.name = original.name;
			SkinnedMeshRenderer[] componentsInChildren = gameObject.GetComponentsInChildren<SkinnedMeshRenderer>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				Object.DestroyImmediate(componentsInChildren[i]);
			}
			return gameObject;
		}

		private CombineInstanceID CreateCombinedInstances(Mesh mesh, Material[] sharedMaterials, int instanceID, string name, Matrix4x4 matrix, int combinedIndex)
		{
			CombineInstanceID combineInstanceID = new CombineInstanceID();
			int[] array = new int[mesh.subMeshCount];
			for (int i = 0; i < mesh.subMeshCount; i++)
			{
				if (i < sharedMaterials.Length)
				{
					Material matToFind = sharedMaterials[i];
					array[i] = _combinedResult.FindCorrespondingMaterialIndex(matToFind, combinedIndex);
					continue;
				}
				Logger.Instance.AddLog("SuperCombiner", " Mesh '" + mesh.name + "' has " + mesh.subMeshCount + " submeshes but only " + sharedMaterials.Length + " _material(s) assigned", Logger.LogLevel.LOG_WARNING);
				break;
			}
			_combinedResult._subMeshCount += mesh.subMeshCount - 1;
			if (_combinedResult._originalMaterialList[combinedIndex].Count > 1)
			{
				GenerateUV(mesh, array, _combinedResult._combinedMaterials[combinedIndex].scaleFactors.ToArray(), name, combinedIndex);
			}
			for (int j = 0; j < mesh.subMeshCount; j++)
			{
				combineInstanceID.AddCombineInstance(j, mesh, matrix, instanceID, name);
			}
			return combineInstanceID;
		}

		private GameObject CreateCombinedSkinnedMeshGameObject(CombineInstanceID instances, Transform parent, int number, int combinedIndex)
		{
			GameObject gameObject = new GameObject(_sessionName + number);
			SkinnedMeshRenderer skinnedMeshRenderer = gameObject.AddComponent<SkinnedMeshRenderer>();
			skinnedMeshRenderer.sharedMaterial = _combinedResult._combinedMaterials[combinedIndex].material;
			skinnedMeshRenderer.sharedMesh = new Mesh();
			skinnedMeshRenderer.sharedMesh.indexFormat = IndexFormat.UInt32;
			skinnedMeshRenderer.sharedMesh.name = _sessionName + "_" + _combinedResult._combinedMaterials[combinedIndex].displayedIndex + "_mesh" + number;
			skinnedMeshRenderer.sharedMesh.CombineMeshes(instances._combineInstances.ToArray(), mergeSubMeshes: true, useMatrices: true);
			foreach (BlendShapeFrame value in blendShapes.Values)
			{
				Vector3[] array = new Vector3[skinnedMeshRenderer.sharedMesh.vertexCount];
				Vector3[] array2 = new Vector3[skinnedMeshRenderer.sharedMesh.vertexCount];
				Vector3[] array3 = new Vector3[skinnedMeshRenderer.sharedMesh.vertexCount];
				for (int i = 0; i < value._deltaVertices.Length; i++)
				{
					array.SetValue(value._deltaVertices[i], i + value._vertexOffset);
					array2.SetValue(value._deltaNormals[i], i + value._vertexOffset);
					array3.SetValue(value._deltaTangents[i], i + value._vertexOffset);
				}
				skinnedMeshRenderer.sharedMesh.AddBlendShapeFrame(value._shapeName, value._frameWeight, array, array2, array3);
			}
			gameObject.transform.SetParent(parent);
			gameObject.transform.localPosition = Vector3.zero;
			_combinedResult._totalVertexCount += skinnedMeshRenderer.sharedMesh.vertexCount;
			_combinedResult.AddCombinedMesh(skinnedMeshRenderer.sharedMesh, instances, combinedIndex);
			return gameObject;
		}

		public GameObject CreateCombinedMeshGameObject(CombineInstanceID instances, Transform parent, int number, int combinedIndex)
		{
			GameObject gameObject;
			MeshFilter meshFilter;
			MeshRenderer meshRenderer;
			if (number == 0 && parent.GetComponent<MeshFilter>() != null && parent.GetComponent<MeshRenderer>() != null)
			{
				gameObject = parent.gameObject;
				meshFilter = parent.GetComponent<MeshFilter>();
				meshRenderer = parent.GetComponent<MeshRenderer>();
			}
			else
			{
				gameObject = new GameObject(_sessionName + "_" + _combinedResult._combinedMaterials[combinedIndex].displayedIndex + "_" + number);
				meshFilter = gameObject.AddComponent<MeshFilter>();
				meshRenderer = gameObject.AddComponent<MeshRenderer>();
				gameObject.transform.SetParent(parent);
				gameObject.transform.localPosition = Vector3.zero;
			}
			meshRenderer.sharedMaterial = _combinedResult._combinedMaterials[combinedIndex].material;
			meshFilter.mesh = new Mesh();
			meshFilter.sharedMesh.indexFormat = IndexFormat.UInt32;
			meshFilter.sharedMesh.name = _sessionName + "_" + _combinedResult._combinedMaterials[combinedIndex].displayedIndex + "_mesh" + number;
			meshFilter.sharedMesh.CombineMeshes(instances._combineInstances.ToArray());
			_combinedResult._totalVertexCount += meshFilter.sharedMesh.vertexCount;
			_combinedResult.AddCombinedMesh(meshFilter.sharedMesh, instances, combinedIndex);
			return gameObject;
		}

		public bool GenerateUV(Mesh targetMesh, int[] textureIndex, float[] scaleFactors, string objectName, int combinedIndex)
		{
			int num = targetMesh.subMeshCount;
			if (num > textureIndex.Length)
			{
				Logger.Instance.AddLog("SuperCombiner", "GameObject '" + objectName + "' has submeshes with no _material assigned", Logger.LogLevel.LOG_WARNING);
				num = textureIndex.Length;
			}
			Logger.Instance.AddLog("SuperCombiner", "Processing '" + objectName + "'...", Logger.LogLevel.LOG_DEBUG, display: false);
			Vector2[] uv = targetMesh.uv;
			_ = uv.LongLength;
			Vector2[] uv2 = targetMesh.uv2;
			Vector2[] array = new Vector2[uv.Length];
			Vector2[] array2 = new Vector2[uv2.Length];
			Rect[] array3 = new Rect[num];
			if (array.Length != 0)
			{
				for (int i = 0; i < num; i++)
				{
					int[] triangles = targetMesh.GetTriangles(i);
					if (textureIndex[i] < _combinedResult._combinedMaterials[combinedIndex].uvs.Length)
					{
						array3[i] = _combinedResult._combinedMaterials[combinedIndex].uvs[textureIndex[i]];
						Rect rect = new Rect(array3[i].position, array3[i].size);
						float num2 = scaleFactors[textureIndex[i]];
						if (num2 > 1f)
						{
							rect.size = Vector2.Scale(rect.size, Vector2.one / num2);
							rect.position += new Vector2(array3[i].width * (1f - 1f / num2) / 2f, array3[i].height * (1f - 1f / num2) / 2f);
						}
						float xMin = _combinedResult._combinedMaterials[combinedIndex].meshUVBounds[textureIndex[i]].xMin;
						float yMin = _combinedResult._combinedMaterials[combinedIndex].meshUVBounds[textureIndex[i]].yMin;
						float width = _combinedResult._combinedMaterials[combinedIndex].meshUVBounds[textureIndex[i]].width;
						float height = _combinedResult._combinedMaterials[combinedIndex].meshUVBounds[textureIndex[i]].height;
						foreach (int num3 in triangles)
						{
							array[num3] = uv[num3];
							array[num3].x -= xMin;
							array[num3].y -= yMin;
							if (width != 0f && width != 1f)
							{
								array[num3].Scale(new Vector2(1f / width, 1f));
							}
							if (height != 0f && height != 1f)
							{
								array[num3].Scale(new Vector2(1f, 1f / height));
							}
							array[num3].Scale(rect.size);
							array[num3] += rect.position;
						}
					}
					else
					{
						Logger.Instance.AddLog("SuperCombiner", "Texture _index exceed packed texture size", Logger.LogLevel.LOG_ERROR);
					}
				}
			}
			else
			{
				Logger.Instance.AddLog("SuperCombiner", "Object " + objectName + " doesn't have uv, combine process may be incorrect. Add uv map with a 3d modeler tool.", Logger.LogLevel.LOG_WARNING);
			}
			targetMesh.uv = array;
			if (_generateUv2 && uv2 != null && uv2.Length != 0 && _combinedResult._combinedMaterials[combinedIndex].uvs2 != null && _combinedResult._combinedMaterials[combinedIndex].uvs2.Length != 0)
			{
				for (int k = 0; k < uv2.Length; k++)
				{
					array2[uv2.Length + k] = new Vector2(uv2[k].x * _combinedResult._combinedMaterials[combinedIndex].uvs2[textureIndex[0]].width + _combinedResult._combinedMaterials[combinedIndex].uvs2[textureIndex[0]].x, uv2[k].y * _combinedResult._combinedMaterials[combinedIndex].uvs2[textureIndex[0]].height + _combinedResult._combinedMaterials[combinedIndex].uvs2[textureIndex[0]].y);
				}
				targetMesh.uv2 = array2;
			}
			return true;
		}

		public Mesh copyMesh(Mesh mesh, string id = "")
		{
			Mesh mesh2 = new Mesh();
			mesh2.indexFormat = mesh.indexFormat;
			mesh2.subMeshCount = mesh.subMeshCount;
			mesh2.vertices = mesh.vertices;
			mesh2.normals = mesh.normals;
			mesh2.uv = mesh.uv;
			mesh2.uv2 = mesh.uv2;
			mesh2.uv3 = mesh.uv3;
			mesh2.uv4 = mesh.uv4;
			mesh2.tangents = mesh.tangents;
			mesh2.bindposes = mesh.bindposes;
			mesh2.boneWeights = mesh.boneWeights;
			mesh2.bounds = mesh.bounds;
			mesh2.colors32 = mesh.colors32;
			mesh2.name = mesh.name;
			mesh2.subMeshCount = mesh.subMeshCount;
			for (int i = 0; i < mesh.subMeshCount; i++)
			{
				mesh2.SetIndices(mesh.GetIndices(i), mesh.GetTopology(i), i);
				mesh2.SetTriangles(mesh.GetTriangles(i), i);
			}
			if (mesh.blendShapeCount > 0)
			{
				Vector3[] array = new Vector3[mesh.vertexCount];
				Vector3[] array2 = new Vector3[mesh.vertexCount];
				Vector3[] array3 = new Vector3[mesh.vertexCount];
				for (int j = 0; j < mesh.blendShapeCount; j++)
				{
					for (int k = 0; k < mesh.GetBlendShapeFrameCount(j); k++)
					{
						if (!blendShapes.ContainsKey(mesh.GetBlendShapeName(j) + id))
						{
							mesh.GetBlendShapeFrameVertices(j, k, array, array2, array3);
							mesh2.AddBlendShapeFrame(mesh.GetBlendShapeName(j), mesh.GetBlendShapeFrameWeight(j, k), array, array2, array3);
							blendShapes.Add(mesh.GetBlendShapeName(j) + id, new BlendShapeFrame(mesh.GetBlendShapeName(j) + id, mesh.GetBlendShapeFrameWeight(j, k), array, array2, array3, _vertexOffset));
						}
					}
				}
			}
			return mesh2;
		}

		private void CopyNewMeshesByCombine(Mesh original, Mesh destination)
		{
			int subMeshCount = original.subMeshCount;
			CombineInstance[] array = new CombineInstance[subMeshCount];
			for (int i = 0; i < subMeshCount; i++)
			{
				array[i] = default;
				array[i].subMeshIndex = i;
				array[i].mesh = original;
				array[i].transform = Matrix4x4.identity;
			}
			destination.CombineMeshes(array, mergeSubMeshes: false);
		}

		public GameObject CombineMeshToSubmeshes(List<Mesh> meshes, MeshOutput output)
		{
			int num = 0;
			List<int[]> list = new List<int[]>();
			List<int[]> list2 = new List<int[]>();
			List<Vector3> list3 = new List<Vector3>();
			new List<Vector3[]>();
			List<Vector3> list4 = new List<Vector3>();
			List<Vector4> list5 = new List<Vector4>();
			List<Color32> list6 = new List<Color32>();
			List<Vector2> list7 = new List<Vector2>();
			List<Vector2> list8 = new List<Vector2>();
			for (int i = 0; i < meshes.Count; i++)
			{
				list.Add(meshes[i].GetIndices(0));
				int[] triangles = meshes[i].GetTriangles(0);
				for (int j = 0; j < triangles.Length; j++)
				{
					triangles[j] += num;
				}
				list2.Add(triangles);
				List<Vector3> list9 = new List<Vector3>();
				meshes[i].GetVertices(list9);
				list3.AddRange(list9);
				num += list9.Count;
				List<Vector3> list10 = new List<Vector3>();
				meshes[i].GetNormals(list10);
				list4.AddRange(list10);
				List<Vector4> list11 = new List<Vector4>();
				meshes[i].GetTangents(list11);
				list5.AddRange(list11);
				List<Color32> list12 = new List<Color32>();
				meshes[i].GetColors(list12);
				list6.AddRange(list12);
				List<Vector2> list13 = new List<Vector2>();
				meshes[i].GetUVs(0, list13);
				list7.AddRange(list13);
				meshes[i].GetUVs(1, list13);
				list8.AddRange(list13);
			}
			GameObject gameObject = new GameObject(_sessionName);
			Mesh mesh = new Mesh();
			if (output == MeshOutput.Mesh)
			{
				gameObject.AddComponent<MeshFilter>().sharedMesh = mesh;
			}
			else
			{
				gameObject.AddComponent<SkinnedMeshRenderer>().sharedMesh = mesh;
			}
			mesh.indexFormat = IndexFormat.UInt32;
			mesh.name = _sessionName + "_mesh";
			mesh.subMeshCount = _combinedResult.GetMaterialGroupCount();
			mesh.SetVertices(list3);
			mesh.SetNormals(list4);
			mesh.SetTangents(list5);
			mesh.SetColors(list6);
			mesh.SetUVs(0, list7);
			mesh.SetUVs(1, list8);
			for (int k = 0; k < list.Count; k++)
			{
				mesh.SetIndices(list[k], mesh.GetTopology(0), k);
				mesh.SetTriangles(list2[k], k);
			}
			mesh.RecalculateBounds();
			if (output == MeshOutput.Mesh)
			{
				gameObject.AddComponent<MeshRenderer>().sharedMaterials = _combinedResult.GetCombinedMaterials().ToArray();
			}
			else
			{
				gameObject.GetComponent<SkinnedMeshRenderer>().sharedMaterials = _combinedResult.GetCombinedMaterials().ToArray();
			}
			return gameObject;
		}
	}
}
