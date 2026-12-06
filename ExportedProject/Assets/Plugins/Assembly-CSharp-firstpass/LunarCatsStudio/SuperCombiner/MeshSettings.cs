using System;
using UnityEngine;

namespace LunarCatsStudio.SuperCombiner
{
	[Serializable]
	public class MeshSettings
	{
		public enum MeshOutputType
		{
			Mesh = 0,
			SkinnedMesh = 1
		}

		public const int MIN_MESHS = 0;

		public const int MAX_MESHS = 65534;

		private bool _manage_lods;

		private int _managed_lod_level;

		private bool _combine_meshs;

		private bool _generate_uv2 = true;

		private bool _manageColliders;

		private GameObject _targetGameObject;

		private MeshOutputType _mesh_output;

		public int managedLODLevel
		{
			get
			{
				return _managed_lod_level;
			}
			set
			{
				if (value != _managed_lod_level)
				{
					_managed_lod_level = value;
				}
			}
		}

		public bool manageLODs
		{
			get
			{
				return _manage_lods;
			}
			set
			{
				if (value != _manage_lods)
				{
					_manage_lods = value;
				}
			}
		}

		public bool manageColliders
		{
			get
			{
				return _manageColliders;
			}
			set
			{
				if (value != _manageColliders)
				{
					_manageColliders = value;
				}
			}
		}

		public GameObject targetGameObject
		{
			get
			{
				return _targetGameObject;
			}
			set
			{
				if (value != _targetGameObject)
				{
					_targetGameObject = value;
				}
			}
		}

		public bool combineMeshs
		{
			get
			{
				return _combine_meshs;
			}
			set
			{
				if (value != _combine_meshs)
				{
					_combine_meshs = value;
				}
			}
		}

		public bool generateUv2
		{
			get
			{
				return _generate_uv2;
			}
			set
			{
				if (value != _generate_uv2)
				{
					_generate_uv2 = value;
				}
			}
		}

		public MeshOutputType meshOutputType
		{
			get
			{
				return _mesh_output;
			}
			set
			{
				if (value != _mesh_output)
				{
					_mesh_output = value;
				}
			}
		}
	}
}
