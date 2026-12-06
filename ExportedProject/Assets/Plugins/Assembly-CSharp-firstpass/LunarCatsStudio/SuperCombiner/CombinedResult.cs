using System;
using System.Collections.Generic;
using UnityEngine;

namespace LunarCatsStudio.SuperCombiner
{
	public class CombinedResult : ScriptableObject
	{
		public bool _showCombinedMaterials;

		public bool _showCombinedMeshes;

		public bool _showLogs;

		public string _logs;

		public List<string> _warningMessages = new List<string>();

		public List<CombinedMaterial> _combinedMaterials = new List<CombinedMaterial>();

		public List<Dictionary<int, MaterialToCombine>> _originalMaterialList = new List<Dictionary<int, MaterialToCombine>>();

		public Dictionary<int, int> _originalReferenceMaterial = new Dictionary<int, int>();

		public List<List<GameObject>> _combinedGameObjectFromMeshList = new List<List<GameObject>>();

		public List<List<GameObject>> _combinedGameObjectFromSkinnedMeshList = new List<List<GameObject>>();

		public List<MeshCombined> _meshResults = new List<MeshCombined>();

		public int _materialCombinedCount;

		public int _combinedMaterialCount;

		public int _meshesCombinedCount;

		public int _skinnedMeshesCombinedCount;

		public int _totalVertexCount;

		public int _subMeshCount;

		public TimeSpan _duration;

		public void Clear()
		{
			if (_originalMaterialList != null)
			{
				for (int i = 0; i < _originalMaterialList.Count; i++)
				{
					_originalMaterialList[i].Clear();
				}
				_originalMaterialList.Clear();
			}
			_originalReferenceMaterial.Clear();
			_materialCombinedCount = 0;
			_combinedMaterials.Clear();
			_combinedMaterialCount = 0;
			_meshesCombinedCount = 0;
			_skinnedMeshesCombinedCount = 0;
			_totalVertexCount = 0;
			_subMeshCount = 0;
			_meshResults.Clear();
			_combinedGameObjectFromMeshList.Clear();
			_combinedGameObjectFromSkinnedMeshList.Clear();
			_logs = " ";
			_warningMessages.Clear();
		}

		public void AddWarningMessage(string message)
		{
			_warningMessages.Add(message);
		}

		public void SetCombinedMaterial(Material mat, int combinedIndex, bool isOriginal)
		{
			if (combinedIndex < _combinedMaterials.Count)
			{
				_combinedMaterials[combinedIndex].material = mat;
				if (!isOriginal)
				{
					Material material = _combinedMaterials[combinedIndex].material;
					material.name = material.name + "_" + _combinedMaterialCount;
				}
				_combinedMaterials[combinedIndex].displayedIndex = _combinedMaterialCount;
				_combinedMaterials[combinedIndex].isOriginalMaterial = isOriginal;
			}
			_combinedMaterialCount++;
		}

		public void AddNewCombinedMaterial()
		{
			_combinedMaterials.Add(new CombinedMaterial());
		}

		public void AddMaterialToCombine(MaterialToCombine mat, int combinedIndex)
		{
			if (!_originalReferenceMaterial.ContainsKey(combinedIndex))
			{
				_originalReferenceMaterial.Add(combinedIndex, mat._material.GetInstanceID());
			}
			mat._index = _originalMaterialList[combinedIndex].Count;
			_originalMaterialList[combinedIndex].Add(mat._material.GetInstanceID(), mat);
		}

		public void AddCombinedMesh(Mesh combinedMesh, CombineInstanceID combineInstanceID, int combinedIndex)
		{
			MeshCombined meshCombined = new MeshCombined();
			int num = 0;
			int num2 = 0;
			for (int i = 0; i < combineInstanceID._combineInstances.Count; i++)
			{
				if (!meshCombined.instanceIds.Contains(combineInstanceID._instancesID[i]))
				{
					num += combineInstanceID._combineInstances[i].mesh.vertexCount;
					num2 += combineInstanceID._combineInstances[i].mesh.triangles.Length;
					meshCombined.names.Add(combineInstanceID._names[i]);
					meshCombined.instanceIds.Add(combineInstanceID._instancesID[i]);
					meshCombined.indexes.Add(new CombineInstanceIndexes(combineInstanceID._combineInstances[i].mesh, num, num2));
				}
			}
			_meshResults.Add(meshCombined);
		}

		public int FindCorrespondingMaterialIndex(Material matToFind, int combinedIndex)
		{
			if (combinedIndex < _originalMaterialList.Count && _originalMaterialList[combinedIndex].ContainsKey(matToFind.GetInstanceID()))
			{
				return _originalMaterialList[combinedIndex][matToFind.GetInstanceID()]._index;
			}
			Logger.Instance.AddLog("SuperCombiner", "Material " + matToFind?.ToString() + " was not found in list " + combinedIndex, Logger.LogLevel.LOG_WARNING);
			return 0;
		}

		public Material GetCombinedMaterial(Material sourceMaterial)
		{
			for (int i = 0; i < _originalMaterialList.Count; i++)
			{
				if (_originalMaterialList[i].ContainsKey(sourceMaterial.GetInstanceID()))
				{
					return _combinedMaterials[i].material;
				}
			}
			Logger.Instance.AddLog("SuperCombiner", "Could not find combined _material associated with " + sourceMaterial.name, Logger.LogLevel.LOG_WARNING);
			return null;
		}

		public List<Material> GetCombinedMaterials()
		{
			List<Material> list = new List<Material>();
			for (int i = 0; i < _combinedMaterials.Count; i++)
			{
				if (_combinedMaterials[i].material != null)
				{
					list.Add(_combinedMaterials[i].material);
				}
			}
			return list;
		}

		public int GetCombinedIndex(Material sourceMaterial)
		{
			for (int i = 0; i < _originalMaterialList.Count; i++)
			{
				if (_originalMaterialList[i].ContainsKey(sourceMaterial.GetInstanceID()))
				{
					return i;
				}
			}
			Logger.Instance.AddLog("SuperCombiner", "Could not find combined _material associated with " + sourceMaterial.name, Logger.LogLevel.LOG_WARNING);
			return 0;
		}

		public int GetCombinedIndexCount()
		{
			return _originalMaterialList.Count;
		}

		public int GetMaterialGroupCount()
		{
			int num = 0;
			foreach (Dictionary<int, MaterialToCombine> originalMaterial in _originalMaterialList)
			{
				if (originalMaterial.Count > 0)
				{
					num++;
				}
			}
			return num;
		}
	}
}
