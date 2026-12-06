using System.Collections.Generic;
using UnityEngine;

namespace LunarCatsStudio.SuperCombiner
{
	public class CombineInstanceID
	{
		public List<CombineInstance> _combineInstances = new List<CombineInstance>();

		public List<int> _instancesID = new List<int>();

		public List<string> _names = new List<string>();

		public void AddCombineInstance(int subMeshIndex, Mesh mesh, Matrix4x4 matrix, int instanceID, string name)
		{
			CombineInstance item = new CombineInstance
			{
				subMeshIndex = subMeshIndex,
				mesh = mesh,
				transform = matrix
			};
			_combineInstances.Add(item);
			_instancesID.Add(instanceID);
			_names.Add(name);
		}

		public void AddRange(CombineInstanceID instances)
		{
			_combineInstances.AddRange(instances._combineInstances);
			_instancesID.AddRange(instances._instancesID);
			_names.AddRange(instances._names);
		}

		public void Clear()
		{
			_combineInstances.Clear();
			_instancesID.Clear();
			_names.Clear();
		}

		public int Count()
		{
			return _combineInstances.Count;
		}
	}
}
