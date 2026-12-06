using UnityEngine;

namespace LunarCatsStudio.SuperCombiner
{
	public class CombinedMeshModification : MonoBehaviour
	{
		[Tooltip("Reference to the _combinedResult file")]
		public CombinedResult _combinedResult;

		[Tooltip("Reference to the MeshFilter in which the combined mesh is attached to")]
		public MeshFilter _meshFilter;

		private CombinedResult _currentCombinedResult;

		private void Awake()
		{
			_currentCombinedResult = Object.Instantiate(_combinedResult);
		}

		public void RemoveFromCombined(GameObject gameObject)
		{
			RemoveFromCombined(gameObject.GetInstanceID());
		}

		public void RemoveFromCombined(int instanceID)
		{
			if (_meshFilter == null)
			{
				Logger.Instance.AddLog("SuperCombiner", "MeshFilter is not set, please assign MeshFilter parameter before trying to remove a part of it's mesh", Logger.LogLevel.LOG_WARNING);
				return;
			}
			bool flag = false;
			foreach (MeshCombined meshResult in _currentCombinedResult._meshResults)
			{
				if (meshResult.instanceIds.Contains(instanceID))
				{
					Logger.Instance.AddLog("SuperCombiner", "Removing object '" + instanceID + "' from combined mesh");
					_meshFilter.mesh = meshResult.RemoveMesh(instanceID, _meshFilter.mesh);
					flag = true;
				}
			}
			if (!flag)
			{
				Logger.Instance.AddLog("SuperCombiner", "Could not remove object '" + instanceID + "' because it was not found", Logger.LogLevel.LOG_WARNING);
			}
		}
	}
}
