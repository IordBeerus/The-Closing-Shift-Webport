using System;
using System.Collections.Generic;
using UnityEngine;

namespace LunarCatsStudio.SuperCombiner
{
	[Serializable]
	public class TextureSettings
	{
		[HideInInspector]
		public List<int> textureAtlasSizesValues = new List<int> { 32, 64, 128, 256, 512, 1024, 2048, 4096, 8192 };

		public List<string> textureAtlasSizesLabels = new List<string> { "32", "64", "128", "256", "512", "1024", "2048", "4096", "8192" };

		public const float MIN_TILING_FACTOR = 1f;

		public const float MAX_TILING_FACTOR = 2f;

		private int _atlas_size = 1024;

		[Range(1f, 2f)]
		private float _tiling_factor = 1f;

		private int _padding;

		public int atlasSize
		{
			get
			{
				return _atlas_size;
			}
			set
			{
				if (value != _atlas_size && textureAtlasSizesValues.IndexOf(value) >= 0)
				{
					_atlas_size = value;
				}
			}
		}

		public float tilingFactor
		{
			get
			{
				return _tiling_factor;
			}
			set
			{
				if (value != _tiling_factor)
				{
					_tiling_factor = value;
				}
			}
		}

		public int padding
		{
			get
			{
				return _padding;
			}
			set
			{
				if (value != _padding)
				{
					_padding = value;
				}
			}
		}
	}
}
