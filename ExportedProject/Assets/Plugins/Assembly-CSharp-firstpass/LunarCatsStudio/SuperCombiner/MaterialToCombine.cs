using UnityEngine;

namespace LunarCatsStudio.SuperCombiner
{
	public class MaterialToCombine
	{
		public Material _material;

		public Rect _uvBounds;

		public int _combinedIndex;

		public int _index;

		public Mesh _meshHavingBiggestUVBounds;

		public Rect GetScaledAndOffsetedUVBounds()
		{
			Rect uvBounds = _uvBounds;
			if (_material.HasProperty("_MainTex"))
			{
				uvBounds.size = Vector2.Scale(uvBounds.size, _material.mainTextureScale);
				uvBounds.position += _material.mainTextureOffset;
			}
			return uvBounds;
		}
	}
}
