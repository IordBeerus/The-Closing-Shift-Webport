using UnityEngine;

namespace LunarCatsStudio.SuperCombiner
{
	public class SuperCombinerSettings : ScriptableObject
	{
		private GeneralSettings _general_settings;

		private TextureSettings _texture_settings;

		public MaterialSettings _material_settings;

		private MeshSettings _mesh_settings;

		public GeneralSettings generalSettings
		{
			get
			{
				return _general_settings;
			}
			set
			{
				if (value != _general_settings)
				{
					_general_settings = value;
				}
			}
		}

		public TextureSettings textureSettings
		{
			get
			{
				return _texture_settings;
			}
			set
			{
				if (value != _texture_settings)
				{
					_texture_settings = value;
				}
			}
		}

		public MaterialSettings materialSettings
		{
			get
			{
				return _material_settings;
			}
			set
			{
				if (value != _material_settings)
				{
					_material_settings = value;
				}
			}
		}

		public MeshSettings meshSettings
		{
			get
			{
				return _mesh_settings;
			}
			set
			{
				if (value != _mesh_settings)
				{
					_mesh_settings = value;
				}
			}
		}

		public SuperCombinerSettings()
		{
			_general_settings = new GeneralSettings();
			_texture_settings = new TextureSettings();
			_material_settings = new MaterialSettings();
			_mesh_settings = new MeshSettings();
		}
	}
}
