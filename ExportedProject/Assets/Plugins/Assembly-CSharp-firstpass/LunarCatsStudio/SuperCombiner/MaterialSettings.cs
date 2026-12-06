using System;
using System.Collections.Generic;
using UnityEngine;

namespace LunarCatsStudio.SuperCombiner
{
	[Serializable]
	public class MaterialSettings
	{
		private bool _multipleMaterialsMode;

		private bool _combineEachGroupAsSubmesh;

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

		private int _multiple_materials_count;

		public List<string> _customShaderProperties;

		public bool combineEachGroupAsSubmesh
		{
			get
			{
				return _combineEachGroupAsSubmesh;
			}
			set
			{
				_combineEachGroupAsSubmesh = value;
			}
		}

		public int multipleMaterialsCount
		{
			get
			{
				return _multiple_materials_count;
			}
			set
			{
				if (value != _multiple_materials_count)
				{
					_multiple_materials_count = value;
				}
			}
		}

		public List<string> customShaderProperties
		{
			get
			{
				return _customShaderProperties;
			}
			set
			{
				if (value != _customShaderProperties)
				{
					_customShaderProperties = value;
				}
			}
		}

		public bool multipleMaterialsMode
		{
			get
			{
				return _multipleMaterialsMode;
			}
			set
			{
				if (value != _multipleMaterialsMode)
				{
					_multipleMaterialsMode = value;
				}
			}
		}
	}
}
