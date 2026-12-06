using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace LunarCatsStudio.SuperCombiner
{
	public class SuperCombiner : MonoBehaviour
	{
		public enum CombineStatesList
		{
			Uncombined = 0,
			Combining = 1,
			CombinedMaterials = 2,
			Combined = 3
		}

		public CombineStatesList _combiningState;

		public List<TexturePacker> _texturePackers = new List<TexturePacker>();

		public MeshCombiner _meshCombiner = new MeshCombiner();

		public string _sessionName = "combinedSession";

		public bool _combineAtRuntime;

		public int _textureAtlasSize = 2048;

		public List<string> _customTextureProperies = new List<string>();

		public float _tilingFactor = 1f;

		public int _atlasPadding;

		public bool _combineMaterials = true;

		public bool _forceUVTo0_1;

		public bool _multipleMaterialsMode;

		public bool _combineEachGroupAsSubmesh;

		public List<Material> multiMaterials0 = new List<Material>();

		public List<Material> multiMaterials1 = new List<Material>();

		public List<Material> multiMaterials2 = new List<Material>();

		public List<Material> multiMaterials3 = new List<Material>();

		public List<Material> multiMaterials4 = new List<Material>();

		public List<Material> multiMaterials5 = new List<Material>();

		public List<Material> multiMaterials6 = new List<Material>();

		public List<Material> multiMaterials7 = new List<Material>();

		public List<Material> multiMaterials8 = new List<Material>();

		public List<Material> multiMaterials9 = new List<Material>();

		public List<Material> multiMaterials10 = new List<Material>();

		public List<Material> multiMaterialsAllOthers = new List<Material>();

		public bool _combineMeshes;

		public bool _manageLodLevel;

		public int _managedLodLevel;

		public bool _generateUv2 = true;

		public int _meshOutput;

		public bool _manageColliders;

		public GameObject _targetGameObject;

		public List<List<Material>> _multiMaterialsList = new List<List<Material>>();

		public int _multiMaterialsCount;

		private List<List<MaterialToCombine>> _materialsToCombine = new List<List<MaterialToCombine>>();

		public bool _savePrefabs = true;

		public bool _saveMeshObj;

		public bool _saveMeshFbx;

		public bool _saveMaterials = true;

		public bool _saveTextures = true;

		public string _folderDestination = "Assets/SuperCombiner/Combined";

		public List<RendererObject<MeshRenderer>> _meshList = new List<RendererObject<MeshRenderer>>();

		public List<RendererObject<SkinnedMeshRenderer>> _skinnedMeshList = new List<RendererObject<SkinnedMeshRenderer>>();

		public Dictionary<int, string> _uniqueCombinedMeshId = new Dictionary<int, string>();

		public Dictionary<int, string> _copyMeshId = new Dictionary<int, string>();

		public List<GameObject> _toSavePrefabList = new List<GameObject>();

		public List<MeshRenderer> _toSaveObjectList = new List<MeshRenderer>();

		public List<Mesh> _toSaveMeshList = new List<Mesh>();

		public List<SkinnedMeshRenderer> _toSaveSkinnedObjectList = new List<SkinnedMeshRenderer>();

		public GameObject _targetParentForCombinedGameObjects;

		private DateTime _timeStart;

		public CombinedResult _combinedResult;

		public SuperCombinerSettings _scSettings;

		public string versionNumber => "1.6.6";

		private SuperCombiner()
		{
		}

		private void Start()
		{
			if (_combineAtRuntime)
			{
				CombineChildren();
			}
		}

		public void FindMeshesToCombine()
		{
			_meshList = FindEnabledMeshes(base.transform);
			_skinnedMeshList = FindEnabledSkinnedMeshes(base.transform);
		}

		public void CombineChildren()
		{
			Logger.Instance.ClearLogs();
			_timeStart = DateTime.Now;
			_combiningState = CombineStatesList.Combining;
			FindMeshesToCombine();
			Combine(_meshList, _skinnedMeshList);
		}

		public bool CombineMaterials(List<RendererObject<MeshRenderer>> meshesToCombine, List<RendererObject<SkinnedMeshRenderer>> skinnedMeshesToCombine)
		{
			InitializeMultipleMaterialElements();
			if (_combinedResult == null)
			{
				_combinedResult = (CombinedResult)ScriptableObject.CreateInstance(typeof(CombinedResult));
			}
			List<MaterialToCombine> list = FindEnabledMaterials(meshesToCombine, skinnedMeshesToCombine);
			_combinedResult._materialCombinedCount = list.Count;
			foreach (MaterialToCombine item in list)
			{
				bool flag = false;
				for (int i = 0; i < _multiMaterialsList.Count; i++)
				{
					if (_multiMaterialsList[i].Contains(item._material))
					{
						_materialsToCombine[i].Add(item);
						flag = true;
					}
				}
				if (!flag)
				{
					_materialsToCombine[_materialsToCombine.Count - 1].Add(item);
				}
			}
			int num = 0;
			for (int j = 0; j < _materialsToCombine.Count; j++)
			{
				_combinedResult._originalMaterialList.Add(new Dictionary<int, MaterialToCombine>());
				_combinedResult.AddNewCombinedMaterial();
				if ((j == _multiMaterialsList.Count && _materialsToCombine[j].Count > 0) || (j < _multiMaterialsList.Count && _multiMaterialsList[j].Count > 0))
				{
					TexturePacker texturePacker = new TexturePacker
					{
						CombinedResult = _combinedResult,
						CombinedIndex = j
					};
					texturePacker.SetCustomPropertyNames(_customTextureProperies);
					_texturePackers.Add(texturePacker);
					foreach (MaterialToCombine item2 in _materialsToCombine[j])
					{
						_combinedResult.AddMaterialToCombine(item2, j);
						texturePacker.SetTextures(item2._material, _combineMaterials, item2, _tilingFactor);
						num++;
					}
					if (_materialsToCombine[j].Count == 0)
					{
						if (_multiMaterialsList[j].Count == 0)
						{
							Logger.Instance.AddLog("SuperCombiner", "Source materials group " + j + " is empty. Skipping this combine process", Logger.LogLevel.LOG_WARNING);
						}
						else
						{
							Logger.Instance.AddLog("SuperCombiner", "Cannot combined materials for group " + j + " because none of the _material were found in the list of game objects to combine", Logger.LogLevel.LOG_WARNING);
						}
					}
					else if (_materialsToCombine[j].Count == 1)
					{
						if (_materialsToCombine.Count == 1)
						{
							Logger.Instance.AddLog("SuperCombiner", "Only one material found, skipping combine material process and keep this material (" + _materialsToCombine[j][0]._material.name + ") for the combined mesh.");
						}
						else
						{
							Logger.Instance.AddLog("SuperCombiner", "Only one material found for multi material group " + j + ", skipping combine material process and keep this material (" + _materialsToCombine[j][0]._material.name + ") for the combined mesh.");
						}
						_combinedResult.SetCombinedMaterial(_materialsToCombine[j][0]._material, j, isOriginal: true);
						_combinedResult._combinedMaterials[j].uvs = new Rect[1];
						_combinedResult._combinedMaterials[j].uvs[0] = new Rect(0f, 0f, 1f, 1f);
						texturePacker.SetCopiedMaterial(_materialsToCombine[j][0]._material);
					}
					else
					{
						texturePacker.PackTextures(_textureAtlasSize, _atlasPadding, _combineMaterials, _sessionName);
					}
				}
				else
				{
					_texturePackers.Add(null);
				}
			}
			_combiningState = CombineStatesList.CombinedMaterials;
			return false;
		}

		public void SetTargetParentForCombinedGameObject()
		{
			if (_targetGameObject == null)
			{
				_targetParentForCombinedGameObjects = new GameObject(_sessionName);
				_targetParentForCombinedGameObjects.transform.parent = base.transform;
				_targetParentForCombinedGameObjects.transform.localPosition = Vector3.zero;
			}
			else
			{
				_targetParentForCombinedGameObjects = _targetGameObject;
			}
		}

		public void CombineMeshes(List<RendererObject<MeshRenderer>> meshesToCombine, List<RendererObject<SkinnedMeshRenderer>> skinnedMeshesToCombine, Transform parent)
		{
			_meshCombiner.CombinedResult = _combinedResult;
			_combinedResult._meshesCombinedCount = meshesToCombine.Count;
			_combinedResult._skinnedMeshesCombinedCount = skinnedMeshesToCombine.Count;
			if (_combineMeshes && meshesToCombine.Count + skinnedMeshesToCombine.Count < 1)
			{
				if (meshesToCombine.Count == 0)
				{
					UnCombine();
				}
				return;
			}
			_meshCombiner.SetParameters(_sessionName, _generateUv2);
			if (_combineMeshes)
			{
				List<MeshRendererAndOriginalMaterials> meshRenderersByCombineIndex = GetMeshRenderersByCombineIndex(meshesToCombine, skinnedMeshesToCombine, _targetParentForCombinedGameObjects.transform);
				for (int i = 0; i < _combinedResult.GetCombinedIndexCount(); i++)
				{
					_combinedResult._combinedGameObjectFromMeshList.Add(new List<GameObject>());
					_combinedResult._combinedGameObjectFromSkinnedMeshList.Add(new List<GameObject>());
					if (_combinedResult._originalMaterialList[i].Count > 0)
					{
						if (_meshOutput == 0)
						{
							_combinedResult._combinedGameObjectFromMeshList[i] = _meshCombiner.CombineToMeshes(meshRenderersByCombineIndex[i]._meshRenderers, meshRenderersByCombineIndex[i]._skinnedMeshRenderers, parent, i);
							if (!_combineEachGroupAsSubmesh)
							{
								foreach (GameObject item in _combinedResult._combinedGameObjectFromMeshList[i])
								{
									_uniqueCombinedMeshId.Add(item.GetComponent<MeshFilter>().sharedMesh.GetInstanceID(), item.name);
								}
							}
						}
						else
						{
							_combinedResult._combinedGameObjectFromSkinnedMeshList[i] = _meshCombiner.CombineToSkinnedMeshes(meshRenderersByCombineIndex[i]._meshRenderers, meshRenderersByCombineIndex[i]._skinnedMeshRenderers, parent, i);
							if (!_combineEachGroupAsSubmesh)
							{
								foreach (GameObject item2 in _combinedResult._combinedGameObjectFromSkinnedMeshList[i])
								{
									_uniqueCombinedMeshId.Add(item2.GetComponent<SkinnedMeshRenderer>().sharedMesh.GetInstanceID(), item2.name);
								}
							}
						}
						if (_combinedResult._combinedGameObjectFromMeshList.Count + _combinedResult._combinedGameObjectFromSkinnedMeshList.Count == 0)
						{
							Logger.Instance.AddLog("SuperCombiner", "No mesh could be combined", Logger.LogLevel.LOG_ERROR);
						}
					}
					for (int j = 0; j < meshRenderersByCombineIndex[i]._splittedGameObject.Count; j++)
					{
						UnityEngine.Object.DestroyImmediate(meshRenderersByCombineIndex[i]._splittedGameObject[j]);
					}
				}
				if (_multipleMaterialsMode && _combineEachGroupAsSubmesh)
				{
					List<Mesh> list = new List<Mesh>();
					for (int k = 0; k < _combinedResult._combinedGameObjectFromMeshList.Count; k++)
					{
						if (_combinedResult._combinedGameObjectFromMeshList[k].Count > 0)
						{
							if (_meshOutput == 0)
							{
								MeshFilter component = _combinedResult._combinedGameObjectFromMeshList[k][0].GetComponent<MeshFilter>();
								list.Add(component.sharedMesh);
								UnityEngine.Object.DestroyImmediate(_combinedResult._combinedGameObjectFromMeshList[k][0]);
							}
							else
							{
								SkinnedMeshRenderer component2 = _combinedResult._combinedGameObjectFromSkinnedMeshList[k][0].GetComponent<SkinnedMeshRenderer>();
								list.Add(component2.sharedMesh);
								UnityEngine.Object.DestroyImmediate(_combinedResult._combinedGameObjectFromSkinnedMeshList[k][0]);
							}
						}
					}
					GameObject gameObject = _meshCombiner.CombineMeshToSubmeshes(list, (MeshOutput)_meshOutput);
					gameObject.transform.SetParent(parent);
					gameObject.transform.localPosition = Vector3.zero;
					if (_meshOutput == 0)
					{
						_combinedResult._combinedGameObjectFromMeshList[0][0] = gameObject;
						_uniqueCombinedMeshId.Add(gameObject.GetComponent<MeshFilter>().sharedMesh.GetInstanceID(), gameObject.name);
					}
					else
					{
						_combinedResult._combinedGameObjectFromSkinnedMeshList[0][0] = gameObject;
						_uniqueCombinedMeshId.Add(gameObject.GetComponent<SkinnedMeshRenderer>().sharedMesh.GetInstanceID(), gameObject.name);
					}
				}
				if (_manageColliders)
				{
					GameObject gameObject2 = new GameObject("colliders");
					gameObject2.transform.parent = parent;
					Collider[] componentsInChildren = base.transform.GetComponentsInChildren<Collider>();
					foreach (Collider collider in componentsInChildren)
					{
						if (collider != null && collider.enabled)
						{
							CollidersHandler.CreateNewCollider(gameObject2.transform, collider);
						}
					}
				}
			}
			else
			{
				CopyGameObjectsHierarchy(parent);
				List<RendererObject<MeshRenderer>> meshRenderers = FindEnabledMeshes(parent);
				List<RendererObject<SkinnedMeshRenderer>> skinnedMeshRenderers = FindEnabledSkinnedMeshes(parent);
				List<MeshRendererAndOriginalMaterials> meshRenderersByCombineIndex2 = GetMeshRenderersByCombineIndex(meshRenderers, skinnedMeshRenderers, null);
				for (int m = 0; m < _combinedResult.GetCombinedIndexCount(); m++)
				{
					_combinedResult._combinedGameObjectFromMeshList.Add(new List<GameObject>());
					_combinedResult._combinedGameObjectFromSkinnedMeshList.Add(new List<GameObject>());
					if (meshRenderersByCombineIndex2[m]._meshRenderers.Count > 0)
					{
						_combinedResult._combinedGameObjectFromMeshList[m].AddRange(GenerateTransformedGameObjects(parent, meshRenderersByCombineIndex2[m]._meshRenderers));
					}
					if (meshRenderersByCombineIndex2[m]._skinnedMeshRenderers.Count > 0)
					{
						_combinedResult._combinedGameObjectFromSkinnedMeshList[m].AddRange(GenerateTransformedGameObjects(parent, meshRenderersByCombineIndex2[m]._skinnedMeshRenderers));
					}
					if (_combinedResult._originalMaterialList[m].Count > 1)
					{
						for (int n = 0; n < meshRenderersByCombineIndex2[m]._meshRenderers.Count; n++)
						{
							GenerateUVs(meshRenderersByCombineIndex2[m]._meshRenderers[n].GetComponent<MeshFilter>().sharedMesh, meshRenderersByCombineIndex2[m]._originalMaterials[n], meshRenderersByCombineIndex2[m]._meshRenderers[n].name, m);
						}
						for (int num = 0; num < meshRenderersByCombineIndex2[m]._skinnedMeshRenderers.Count; num++)
						{
							GenerateUVs(meshRenderersByCombineIndex2[m]._skinnedMeshRenderers[num].sharedMesh, meshRenderersByCombineIndex2[m]._originalskinnedMeshMaterials[num], meshRenderersByCombineIndex2[m]._skinnedMeshRenderers[num].name, m);
						}
					}
				}
			}
			_combiningState = CombineStatesList.Combined;
			DisableRenderers(_meshList, _skinnedMeshList);
		}

		private List<MeshRendererAndOriginalMaterials> GetMeshRenderersByCombineIndex(List<RendererObject<MeshRenderer>> meshRenderers, List<RendererObject<SkinnedMeshRenderer>> skinnedMeshRenderers, Transform parent)
		{
			List<MeshRendererAndOriginalMaterials> list = new List<MeshRendererAndOriginalMaterials>();
			List<List<int>> list2 = new List<List<int>>();
			if (_combinedResult._originalMaterialList.Count == 0)
			{
				Logger.Instance.AddLog("SuperCombiner", "List of materials to combine has been lost. Try to uncombine and combine again.", Logger.LogLevel.LOG_ERROR);
				return list;
			}
			for (int i = 0; i < _combinedResult._originalMaterialList.Count; i++)
			{
				list.Add(new MeshRendererAndOriginalMaterials());
				list2.Add(new List<int>());
			}
			foreach (RendererObject<MeshRenderer> meshRenderer2 in meshRenderers)
			{
				if (!meshRenderer2.WillBeCombined)
				{
					continue;
				}
				Material[] sharedMaterials = meshRenderer2.Renderer.sharedMaterials;
				_combinedResult._subMeshCount += sharedMaterials.Length - 1;
				for (int j = 0; j < sharedMaterials.Length; j++)
				{
					if (sharedMaterials[j] != null)
					{
						int combinedIndex = _combinedResult.GetCombinedIndex(sharedMaterials[j]);
						list2[combinedIndex].Add(j);
					}
					else
					{
						Logger.Instance.AddLog("SuperCombiner", "MeshRenderer of '" + meshRenderer2.Renderer.name + "' has some missing _material references.", Logger.LogLevel.LOG_WARNING);
					}
				}
				bool flag = false;
				for (int k = 0; k < _combinedResult._originalMaterialList.Count; k++)
				{
					if (list2[k].Count > 0)
					{
						if (list2[k].Count < sharedMaterials.Length)
						{
							MeshRenderer meshRenderer = SubmeshSplitter.SplitSubmeshes(meshRenderer2.Renderer.GetComponent<MeshFilter>(), list2[k].ToArray(), k);
							list[k]._meshRenderers.Add(meshRenderer);
							list[k]._originalMaterials.Add(meshRenderer.sharedMaterials);
							list[k]._splittedGameObject.Add(meshRenderer.gameObject);
							Logger.Instance.AddLog("SuperCombiner", "Splitting submeshes for " + meshRenderer2, Logger.LogLevel.LOG_DEBUG, display: false);
							flag = true;
						}
						else
						{
							list[k]._meshRenderers.Add(meshRenderer2.Renderer);
							list[k]._originalMaterials.Add(meshRenderer2.Renderer.sharedMaterials);
						}
					}
				}
				if (flag && parent == null)
				{
					UnityEngine.Object.DestroyImmediate(meshRenderer2.Renderer.GetComponent<MeshFilter>());
					UnityEngine.Object.DestroyImmediate(meshRenderer2.Renderer);
				}
				for (int l = 0; l < _combinedResult._originalMaterialList.Count; l++)
				{
					list2[l].Clear();
				}
			}
			foreach (RendererObject<SkinnedMeshRenderer> skinnedMeshRenderer2 in skinnedMeshRenderers)
			{
				if (!skinnedMeshRenderer2.WillBeCombined)
				{
					continue;
				}
				Material[] sharedMaterials2 = skinnedMeshRenderer2.Renderer.sharedMaterials;
				_combinedResult._subMeshCount += sharedMaterials2.Length - 1;
				for (int m = 0; m < sharedMaterials2.Length; m++)
				{
					if (sharedMaterials2[m] != null)
					{
						int combinedIndex2 = _combinedResult.GetCombinedIndex(sharedMaterials2[m]);
						list2[combinedIndex2].Add(m);
					}
					else
					{
						Logger.Instance.AddLog("SuperCombiner", "SkinnedMeshRenderer of '" + skinnedMeshRenderer2.Renderer.name + "' has some missing _material references.", Logger.LogLevel.LOG_WARNING);
					}
				}
				bool flag2 = false;
				for (int n = 0; n < _combinedResult._originalMaterialList.Count; n++)
				{
					if (list2[n].Count > 0)
					{
						if (list2[n].Count < sharedMaterials2.Length)
						{
							SkinnedMeshRenderer skinnedMeshRenderer = SubmeshSplitter.SplitSubmeshes(skinnedMeshRenderer2.Renderer, list2[n].ToArray(), n);
							list[n]._skinnedMeshRenderers.Add(skinnedMeshRenderer);
							list[n]._originalskinnedMeshMaterials.Add(skinnedMeshRenderer.sharedMaterials);
							list[n]._splittedGameObject.Add(skinnedMeshRenderer.gameObject);
							Logger.Instance.AddLog("SuperCombiner", "Splitting submeshes for " + skinnedMeshRenderer2, Logger.LogLevel.LOG_DEBUG, display: false);
							flag2 = true;
						}
						else
						{
							list[n]._skinnedMeshRenderers.Add(skinnedMeshRenderer2.Renderer);
							list[n]._originalskinnedMeshMaterials.Add(skinnedMeshRenderer2.Renderer.sharedMaterials);
						}
					}
				}
				if (flag2 && parent == null)
				{
					UnityEngine.Object.DestroyImmediate(skinnedMeshRenderer2.Renderer.GetComponent<MeshFilter>());
					UnityEngine.Object.DestroyImmediate(skinnedMeshRenderer2.Renderer);
				}
				for (int num = 0; num < _combinedResult._originalMaterialList.Count; num++)
				{
					list2[num].Clear();
				}
			}
			return list;
		}

		public void Combine(List<MeshRenderer> meshesToCombine, List<SkinnedMeshRenderer> skinnedMeshesToCombine)
		{
			List<RendererObject<MeshRenderer>> list = new List<RendererObject<MeshRenderer>>();
			List<RendererObject<SkinnedMeshRenderer>> list2 = new List<RendererObject<SkinnedMeshRenderer>>();
			foreach (MeshRenderer item in meshesToCombine)
			{
				list.Add(new RendererObject<MeshRenderer>(item));
			}
			foreach (SkinnedMeshRenderer item2 in skinnedMeshesToCombine)
			{
				list2.Add(new RendererObject<SkinnedMeshRenderer>(item2));
			}
			Combine(list, list2);
		}

		public void Combine(List<RendererObject<MeshRenderer>> meshesToCombine, List<RendererObject<SkinnedMeshRenderer>> skinnedMeshesToCombine)
		{
			if (_combiningState == CombineStatesList.Uncombined)
			{
				_timeStart = DateTime.Now;
				_combiningState = CombineStatesList.Combining;
			}
			Logger.Instance.AddLog("SuperCombiner", "Start processing...");
			if (!CombineMaterials(meshesToCombine, skinnedMeshesToCombine))
			{
				SetTargetParentForCombinedGameObject();
				CombineMeshes(meshesToCombine, skinnedMeshesToCombine, _targetParentForCombinedGameObjects.transform);
				_combiningState = CombineStatesList.Combined;
				_combinedResult._duration = DateTime.Now - _timeStart;
				Logger instance = Logger.Instance;
				TimeSpan duration = _combinedResult._duration;
				instance.AddLog("SuperCombiner", "Successfully combined game objects!\nExecution time is " + duration.ToString());
			}
		}

		public void InitializeMultipleMaterialElements()
		{
			if (_multipleMaterialsMode)
			{
				_multiMaterialsList.Add(multiMaterials0);
				_multiMaterialsList.Add(multiMaterials1);
				_multiMaterialsList.Add(multiMaterials2);
				_multiMaterialsList.Add(multiMaterials3);
				_multiMaterialsList.Add(multiMaterials4);
				_multiMaterialsList.Add(multiMaterials5);
				_multiMaterialsList.Add(multiMaterials6);
				_multiMaterialsList.Add(multiMaterials7);
				_multiMaterialsList.Add(multiMaterials8);
				_multiMaterialsList.Add(multiMaterials9);
				_multiMaterialsList.Add(multiMaterials10);
			}
			for (int i = 0; i < _multiMaterialsList.Count + 1; i++)
			{
				_materialsToCombine.Add(new List<MaterialToCombine>());
			}
		}

		private void CopyGameObjectsHierarchy(Transform parent)
		{
			Transform[] componentsInChildren = base.transform.GetComponentsInChildren<Transform>();
			foreach (Transform transform in componentsInChildren)
			{
				if (transform.parent == base.transform && transform != parent)
				{
					InstantiateCopy(transform.gameObject, deleteChidren: false).transform.SetParent(parent);
				}
			}
		}

		private void GenerateUVs(Mesh mesh, Material[] originalMaterials, string objectName, int combinedIndex)
		{
			int[] array = new int[originalMaterials.Length];
			for (int i = 0; i < originalMaterials.Length; i++)
			{
				Material matToFind = originalMaterials[i];
				array[i] = _combinedResult.FindCorrespondingMaterialIndex(matToFind, combinedIndex);
			}
			if (!_meshCombiner.GenerateUV(mesh, array, _combinedResult._combinedMaterials[combinedIndex].scaleFactors.ToArray(), objectName, combinedIndex))
			{
				UnCombine();
			}
		}

		private void EnableRenderers(List<RendererObject<MeshRenderer>> meshes, List<RendererObject<SkinnedMeshRenderer>> skinnedMeshes)
		{
			foreach (RendererObject<MeshRenderer> mesh in meshes)
			{
				mesh?.Renderer.gameObject.SetActive(value: true);
			}
			foreach (RendererObject<SkinnedMeshRenderer> skinnedMesh in skinnedMeshes)
			{
				skinnedMesh?.Renderer.gameObject.SetActive(value: true);
			}
		}

		private void DisableRenderers(List<RendererObject<MeshRenderer>> meshes, List<RendererObject<SkinnedMeshRenderer>> skinnedMeshes)
		{
			foreach (RendererObject<MeshRenderer> mesh in meshes)
			{
				if (mesh != null && mesh.Renderer.gameObject != _targetGameObject)
				{
					mesh.Renderer.gameObject.SetActive(value: false);
				}
			}
			foreach (RendererObject<SkinnedMeshRenderer> skinnedMesh in skinnedMeshes)
			{
				if (skinnedMesh != null && skinnedMesh.Renderer.gameObject != _targetGameObject)
				{
					skinnedMesh.Renderer.gameObject.SetActive(value: false);
				}
			}
		}

		private List<GameObject> GenerateTransformedGameObjects(Transform parent, List<MeshRenderer> originalMeshRenderer)
		{
			List<GameObject> list = new List<GameObject>();
			for (int i = 0; i < originalMeshRenderer.Count; i++)
			{
				Mesh mesh = _meshCombiner.copyMesh(originalMeshRenderer[i].GetComponent<MeshFilter>().sharedMesh);
				if (originalMeshRenderer[i].GetComponent<Renderer>().sharedMaterial != null)
				{
					_uniqueCombinedMeshId.Add(mesh.GetInstanceID(), originalMeshRenderer[i].GetComponent<MeshFilter>().sharedMesh.GetInstanceID().ToString() + originalMeshRenderer[i].GetComponent<Renderer>().sharedMaterial.GetInstanceID() + mesh.name);
				}
				else
				{
					_uniqueCombinedMeshId.Add(mesh.GetInstanceID(), originalMeshRenderer[i].GetComponent<MeshFilter>().sharedMesh.GetInstanceID() + mesh.name);
				}
				_copyMeshId[originalMeshRenderer[i].GetComponent<MeshFilter>().sharedMesh.GetInstanceID()] = _uniqueCombinedMeshId[mesh.GetInstanceID()];
				originalMeshRenderer[i].GetComponent<MeshFilter>().sharedMesh = mesh;
				if (_combineMaterials)
				{
					Material[] sharedMaterials = originalMeshRenderer[i].GetComponent<Renderer>().sharedMaterials;
					Material[] array = new Material[sharedMaterials.Length];
					for (int j = 0; j < array.Length; j++)
					{
						array[j] = _combinedResult.GetCombinedMaterial(sharedMaterials[j]);
					}
					originalMeshRenderer[i].GetComponent<Renderer>().sharedMaterials = array;
				}
				list.Add(originalMeshRenderer[i].gameObject);
			}
			return list;
		}

		private List<GameObject> GenerateTransformedGameObjects(Transform parent, List<SkinnedMeshRenderer> originalSkinnedMeshRenderer)
		{
			List<GameObject> list = new List<GameObject>();
			for (int i = 0; i < originalSkinnedMeshRenderer.Count; i++)
			{
				Mesh mesh = _meshCombiner.copyMesh(originalSkinnedMeshRenderer[i].GetComponent<SkinnedMeshRenderer>().sharedMesh);
				if (originalSkinnedMeshRenderer[i].GetComponent<Renderer>().sharedMaterial != null)
				{
					_uniqueCombinedMeshId.Add(mesh.GetInstanceID(), originalSkinnedMeshRenderer[i].GetComponent<SkinnedMeshRenderer>().sharedMesh.GetInstanceID().ToString() + originalSkinnedMeshRenderer[i].GetComponent<Renderer>().sharedMaterial.GetInstanceID() + mesh.name);
				}
				else
				{
					_uniqueCombinedMeshId.Add(mesh.GetInstanceID(), originalSkinnedMeshRenderer[i].GetComponent<SkinnedMeshRenderer>().sharedMesh.GetInstanceID() + mesh.name);
				}
				_copyMeshId[originalSkinnedMeshRenderer[i].GetComponent<SkinnedMeshRenderer>().sharedMesh.GetInstanceID()] = _uniqueCombinedMeshId[mesh.GetInstanceID()];
				originalSkinnedMeshRenderer[i].GetComponent<SkinnedMeshRenderer>().sharedMesh = mesh;
				if (_combineMaterials)
				{
					Material[] sharedMaterials = originalSkinnedMeshRenderer[i].GetComponent<Renderer>().sharedMaterials;
					Material[] array = new Material[sharedMaterials.Length];
					for (int j = 0; j < array.Length; j++)
					{
						array[j] = _combinedResult.GetCombinedMaterial(sharedMaterials[j]);
					}
					originalSkinnedMeshRenderer[i].GetComponent<SkinnedMeshRenderer>().sharedMaterials = array;
				}
				list.Add(originalSkinnedMeshRenderer[i].gameObject);
			}
			return list;
		}

		private GameObject InstantiateCopy(GameObject original, bool deleteChidren = true)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(original);
			gameObject.transform.parent = original.transform.parent;
			gameObject.transform.localPosition = original.transform.localPosition;
			gameObject.transform.localRotation = original.transform.localRotation;
			gameObject.transform.localScale = original.transform.localScale;
			gameObject.name = original.name;
			if (deleteChidren)
			{
				foreach (Transform item in gameObject.transform)
				{
					UnityEngine.Object.DestroyImmediate(item.gameObject);
				}
			}
			return gameObject;
		}

		private List<MeshCollider> FindEnabledMeshColliders(Transform parent)
		{
			MeshCollider[] componentsInChildren = parent.GetComponentsInChildren<MeshCollider>();
			List<MeshCollider> list = new List<MeshCollider>();
			MeshCollider[] array = componentsInChildren;
			foreach (MeshCollider meshCollider in array)
			{
				if (meshCollider.sharedMesh != null)
				{
					list.Add(meshCollider);
				}
			}
			return list;
		}

		private List<RendererObject<MeshRenderer>> FindEnabledMeshes(Transform parent)
		{
			Dictionary<MeshRenderer, RendererObject<MeshRenderer>> dictionary = new Dictionary<MeshRenderer, RendererObject<MeshRenderer>>();
			MeshFilter[] componentsInChildren = parent.GetComponentsInChildren<MeshFilter>();
			List<RendererObject<MeshRenderer>> list = new List<RendererObject<MeshRenderer>>();
			MeshFilter[] array = componentsInChildren;
			foreach (MeshFilter meshFilter in array)
			{
				if (meshFilter.sharedMesh != null)
				{
					MeshRenderer component = meshFilter.GetComponent<MeshRenderer>();
					if (component != null && component.enabled && component.sharedMaterials.Length != 0)
					{
						RendererObject<MeshRenderer> rendererObject = new RendererObject<MeshRenderer>(component);
						dictionary.Add(component, rendererObject);
						list.Add(rendererObject);
					}
				}
			}
			if (_manageLodLevel)
			{
				LODGroup[] componentsInChildren2 = parent.GetComponentsInChildren<LODGroup>();
				foreach (LODGroup lODGroup in componentsInChildren2)
				{
					LOD[] lODs = lODGroup.GetLODs();
					for (int j = 0; j < lODs.Length; j++)
					{
						if (j == _managedLodLevel)
						{
							continue;
						}
						Renderer[] renderers = lODs[j].renderers;
						for (int k = 0; k < renderers.Length; k++)
						{
							MeshRenderer component2 = renderers[k].GetComponent<MeshRenderer>();
							if (component2 != null)
							{
								dictionary[component2].WillBeCombined = false;
							}
						}
					}
					if (_managedLodLevel > lODs.Length)
					{
						Logger.Instance.AddLog("SuperCombiner", "Selected lod level " + _managedLodLevel + " is higher than LODs available in " + lODGroup.name, Logger.LogLevel.LOG_WARNING);
					}
				}
			}
			return list;
		}

		private List<RendererObject<SkinnedMeshRenderer>> FindEnabledSkinnedMeshes(Transform parent)
		{
			SkinnedMeshRenderer[] componentsInChildren = parent.GetComponentsInChildren<SkinnedMeshRenderer>();
			List<RendererObject<SkinnedMeshRenderer>> list = new List<RendererObject<SkinnedMeshRenderer>>();
			SkinnedMeshRenderer[] array = componentsInChildren;
			foreach (SkinnedMeshRenderer skinnedMeshRenderer in array)
			{
				if (skinnedMeshRenderer.sharedMesh != null && skinnedMeshRenderer.enabled && skinnedMeshRenderer.sharedMaterials.Length != 0)
				{
					RendererObject<SkinnedMeshRenderer> item = new RendererObject<SkinnedMeshRenderer>(skinnedMeshRenderer);
					list.Add(item);
				}
			}
			return list;
		}

		private List<MaterialToCombine> FindEnabledMaterials(List<RendererObject<MeshRenderer>> meshes, List<RendererObject<SkinnedMeshRenderer>> skinnedMeshes)
		{
			Dictionary<int, MaterialToCombine> dictionary = new Dictionary<int, MaterialToCombine>();
			foreach (RendererObject<MeshRenderer> mesh in meshes)
			{
				Mesh sharedMesh = mesh.Renderer.GetComponent<MeshFilter>().sharedMesh;
				Rect uVBounds = getUVBounds(sharedMesh.uv);
				Material[] sharedMaterials = mesh.Renderer.sharedMaterials;
				foreach (Material material in sharedMaterials)
				{
					if (material != null)
					{
						int instanceID = material.GetInstanceID();
						if (!dictionary.ContainsKey(instanceID))
						{
							MaterialToCombine materialToCombine = new MaterialToCombine();
							materialToCombine._material = material;
							materialToCombine._uvBounds = uVBounds;
							materialToCombine._meshHavingBiggestUVBounds = sharedMesh;
							dictionary.Add(instanceID, materialToCombine);
						}
						else
						{
							Rect maxRect = getMaxRect(dictionary[instanceID]._uvBounds, uVBounds);
							MaterialToCombine materialToCombine2 = dictionary[instanceID];
							materialToCombine2._uvBounds = maxRect;
							materialToCombine2._meshHavingBiggestUVBounds = sharedMesh;
							dictionary[instanceID] = materialToCombine2;
						}
					}
				}
			}
			foreach (RendererObject<SkinnedMeshRenderer> skinnedMesh in skinnedMeshes)
			{
				Rect uVBounds2 = getUVBounds(skinnedMesh.Renderer.sharedMesh.uv);
				Material[] sharedMaterials = skinnedMesh.Renderer.sharedMaterials;
				foreach (Material material2 in sharedMaterials)
				{
					if (material2 != null)
					{
						int instanceID2 = material2.GetInstanceID();
						if (!dictionary.ContainsKey(instanceID2))
						{
							MaterialToCombine materialToCombine3 = new MaterialToCombine();
							materialToCombine3._material = material2;
							materialToCombine3._uvBounds = uVBounds2;
							dictionary.Add(instanceID2, materialToCombine3);
						}
						else
						{
							Rect maxRect2 = getMaxRect(dictionary[instanceID2]._uvBounds, uVBounds2);
							MaterialToCombine materialToCombine4 = dictionary[instanceID2];
							materialToCombine4._uvBounds = maxRect2;
							dictionary[instanceID2] = materialToCombine4;
						}
					}
				}
			}
			return new List<MaterialToCombine>(dictionary.Values);
		}

		private Rect getUVBounds(Vector2[] uvs)
		{
			if (uvs.Length != 0)
			{
				float[] array = new float[uvs.Length];
				float[] array2 = new float[uvs.Length];
				for (int i = 0; i < uvs.Length; i++)
				{
					array[i] = uvs[i].x;
					array2[i] = uvs[i].y;
				}
				return new Rect(array.Min(), array2.Min(), array.Max() - array.Min(), array2.Max() - array2.Min());
			}
			return new Rect(0f, 0f, 1f, 1f);
		}

		private Rect getMaxRect(Rect uv1, Rect uv2)
		{
			return new Rect
			{
				xMin = Math.Min(uv1.xMin, uv2.xMin),
				yMin = Math.Min(uv1.yMin, uv2.yMin),
				xMax = Math.Max(uv1.xMax, uv2.xMax),
				yMax = Math.Max(uv1.yMax, uv2.yMax)
			};
		}

		public void UnCombine()
		{
			EnableRenderers(_meshList, _skinnedMeshList);
			if (_targetParentForCombinedGameObjects == _targetGameObject && _combinedResult != null)
			{
				for (int i = 0; i < _combinedResult.GetCombinedIndexCount(); i++)
				{
					if (_combinedResult._combinedGameObjectFromMeshList.Count <= i)
					{
						continue;
					}
					foreach (GameObject item in _combinedResult._combinedGameObjectFromMeshList[i])
					{
						UnityEngine.Object.DestroyImmediate(item);
					}
					foreach (GameObject item2 in _combinedResult._combinedGameObjectFromSkinnedMeshList[i])
					{
						UnityEngine.Object.DestroyImmediate(item2);
					}
				}
			}
			else
			{
				UnityEngine.Object.DestroyImmediate(_targetParentForCombinedGameObjects);
			}
			_texturePackers.Clear();
			_materialsToCombine.Clear();
			_multiMaterialsList.Clear();
			_meshCombiner.Clear();
			_meshList.Clear();
			_skinnedMeshList.Clear();
			_uniqueCombinedMeshId.Clear();
			_copyMeshId.Clear();
			_toSavePrefabList.Clear();
			_toSaveObjectList.Clear();
			_toSaveMeshList.Clear();
			_toSaveSkinnedObjectList.Clear();
			if (_combinedResult != null)
			{
				_combinedResult.Clear();
			}
			_combiningState = CombineStatesList.Uncombined;
			Logger.Instance.AddLog("SuperCombiner", "Successfully uncombined game objects.");
		}

		private List<Transform> GetFirstLevelChildren(Transform parent)
		{
			List<Transform> list = new List<Transform>();
			for (int i = 0; i < parent.transform.childCount; i++)
			{
				list.Add(parent.transform.GetChild(i));
			}
			return list;
		}

		public void Save()
		{
		}

		private void createSuperCombinerSettings()
		{
			if (_scSettings == null)
			{
				_scSettings = (SuperCombinerSettings)ScriptableObject.CreateInstance(typeof(SuperCombinerSettings));
			}
			_scSettings.generalSettings.versionNumber = versionNumber;
			_scSettings.generalSettings.combineAtRuntime = _combineAtRuntime;
			_scSettings.generalSettings.sessionName = _sessionName;
			_scSettings.generalSettings.targetGameObject = _targetGameObject;
			_scSettings.textureSettings.atlasSize = _textureAtlasSize;
			_scSettings.textureSettings.padding = _atlasPadding;
			_scSettings.textureSettings.tilingFactor = _tilingFactor;
			_scSettings.materialSettings.multipleMaterialsCount = _multiMaterialsCount;
			_scSettings.materialSettings.multipleMaterialsMode = _multipleMaterialsMode;
			_scSettings.materialSettings.multiMaterials0 = multiMaterials0;
			_scSettings.materialSettings.multiMaterials1 = multiMaterials1;
			_scSettings.materialSettings.multiMaterials2 = multiMaterials2;
			_scSettings.materialSettings.multiMaterials3 = multiMaterials3;
			_scSettings.materialSettings.multiMaterials4 = multiMaterials4;
			_scSettings.materialSettings.multiMaterials5 = multiMaterials5;
			_scSettings.materialSettings.multiMaterials6 = multiMaterials6;
			_scSettings.materialSettings.multiMaterials7 = multiMaterials7;
			_scSettings.materialSettings.multiMaterials8 = multiMaterials8;
			_scSettings.materialSettings.multiMaterials9 = multiMaterials9;
			_scSettings.materialSettings.multiMaterials10 = multiMaterials10;
			_scSettings.materialSettings.customShaderProperties = _customTextureProperies;
			_scSettings.meshSettings.manageLODs = _manageLodLevel;
			_scSettings.meshSettings.managedLODLevel = _managedLodLevel;
			_scSettings.meshSettings.manageColliders = _manageColliders;
			_scSettings.meshSettings.targetGameObject = _targetGameObject;
			_scSettings.meshSettings.combineMeshs = _combineMeshes;
			_scSettings.meshSettings.generateUv2 = _generateUv2;
			_scSettings.meshSettings.meshOutputType = (MeshSettings.MeshOutputType)_meshOutput;
		}
	}
}
