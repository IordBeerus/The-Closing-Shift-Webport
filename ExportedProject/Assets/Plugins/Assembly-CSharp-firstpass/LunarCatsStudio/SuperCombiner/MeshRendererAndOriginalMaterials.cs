using System.Collections.Generic;
using UnityEngine;

namespace LunarCatsStudio.SuperCombiner
{
	internal class MeshRendererAndOriginalMaterials
	{
		public List<MeshRenderer> _meshRenderers = new List<MeshRenderer>();

		public List<SkinnedMeshRenderer> _skinnedMeshRenderers = new List<SkinnedMeshRenderer>();

		public List<Material[]> _originalMaterials = new List<Material[]>();

		public List<Material[]> _originalskinnedMeshMaterials = new List<Material[]>();

		public List<GameObject> _splittedGameObject = new List<GameObject>();
	}
}
