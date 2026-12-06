using System.Collections.Generic;
using UnityEngine;

namespace LunarCatsStudio.SuperCombiner
{
	public class TexturePacker
	{
		public Material _copyedMaterials;

		public Material _copyedToSaveMaterials;

		private Dictionary<string, List<Texture2D>> _texturesForAtlas = new Dictionary<string, List<Texture2D>>();

		public Dictionary<string, Texture2D> _packedTextures = new Dictionary<string, Texture2D>();

		private int _combinedIndex;

		public Dictionary<string, string> TexturePropertyNames = new Dictionary<string, string>
		{
			{ "_MainTex", "Diffuse" },
			{ "_BumpMap", "Normal" },
			{ "_SpecGlossMap", "Specular" },
			{ "_ParallaxMap", "Height" },
			{ "_OcclusionMap", "Occlusion" },
			{ "_EmissionMap", "Emission" },
			{ "_DetailMask", "Detail Mask" },
			{ "_DetailAlbedoMap", "Detail Diffuse" },
			{ "_DetailNormalMap", "Detail Normal" },
			{ "_MetallicGlossMap", "Metallic" },
			{ "_LightMap", "Light Map" }
		};

		private bool hasEmission;

		private Color emissionColor = Color.black;

		private List<string> customProperties = new List<string>();

		private Dictionary<int, TextureImportSettings> importedTextures = new Dictionary<int, TextureImportSettings>();

		private List<int> uvOutOfBoundWarnMesh = new List<int>();

		private bool differentMaterialWarning;

		private const int NO_TEXTURE_COLOR_SIZE = 256;

		private const int MAX_TEXTURE_SIZE = 16384;

		private CombinedResult combinedResult;

		public int CombinedIndex
		{
			get
			{
				return _combinedIndex;
			}
			set
			{
				_combinedIndex = value;
			}
		}

		public CombinedResult CombinedResult
		{
			set
			{
				combinedResult = value;
			}
		}

		public TexturePacker()
		{
			foreach (KeyValuePair<string, string> texturePropertyName in TexturePropertyNames)
			{
				_texturesForAtlas.Add(texturePropertyName.Key, new List<Texture2D>());
			}
		}

		public void SetCustomPropertyNames(List<string> list)
		{
			foreach (string item in list)
			{
				if (!TexturePropertyNames.ContainsKey(item))
				{
					TexturePropertyNames.Add(item, item);
					customProperties.Add(item);
					_texturesForAtlas.Add(item, new List<Texture2D>());
				}
			}
		}

		public Material GetCombinedMaterialToSave()
		{
			return _copyedToSaveMaterials;
		}

		public void GenerateCopyedMaterialToSave()
		{
			Material copyedToSaveMaterials = new Material(_copyedMaterials);
			_copyedToSaveMaterials = copyedToSaveMaterials;
		}

		public void SetCopiedMaterial(Material mat)
		{
			_copyedMaterials = mat;
		}

		public void ClearTextures()
		{
			_packedTextures.Clear();
			_texturesForAtlas.Clear();
			foreach (string customProperty in customProperties)
			{
				TexturePropertyNames.Remove(customProperty);
			}
			customProperties.Clear();
			foreach (KeyValuePair<string, string> texturePropertyName in TexturePropertyNames)
			{
				_texturesForAtlas.Add(texturePropertyName.Key, new List<Texture2D>());
			}
			importedTextures.Clear();
			uvOutOfBoundWarnMesh.Clear();
			differentMaterialWarning = false;
			hasEmission = false;
			emissionColor = Color.black;
		}

		private Vector3 GetTextureSizeInAtlas(Vector2 inputTextureSize, MaterialToCombine materialToCombine)
		{
			Rect scaledAndOffsetedUVBounds = materialToCombine.GetScaledAndOffsetedUVBounds();
			float num = Mathf.Abs(scaledAndOffsetedUVBounds.width);
			float num2 = Mathf.Abs(scaledAndOffsetedUVBounds.height);
			Vector3 result = new Vector3(inputTextureSize.x * num, inputTextureSize.y * num2, 1f);
			if (result.x >= 16384f || result.y >= 16384f)
			{
				int num3 = (int)Mathf.Max(Mathf.Ceil(result.x / (float)SystemInfo.maxTextureSize), Mathf.Ceil(result.y / (float)SystemInfo.maxTextureSize));
				Logger.Instance.AddLog("SuperCombiner", "Textures in material '" + materialToCombine._material.name + "' are being tiled and the total tiled size exceeds the maximum texture size for the current plateform (" + SystemInfo.maxTextureSize + "). All textures in this _material will be shrunk by " + num3 + " to fit in the atlas. This could leads to a quality loss. Whenever possible, avoid combining tiled texture.", Logger.LogLevel.LOG_WARNING);
				if (!uvOutOfBoundWarnMesh.Contains(materialToCombine._meshHavingBiggestUVBounds.GetInstanceID()))
				{
					Debug.Log(materialToCombine._meshHavingBiggestUVBounds.GetInstanceID());
					CombinedResult obj = combinedResult;
					string[] obj2 = new string[23]
					{
						"The mesh '",
						materialToCombine._meshHavingBiggestUVBounds.name,
						"' has UVs way out of [0, 1] bounds, actual bounds are [",
						scaledAndOffsetedUVBounds.width.ToString(),
						", ",
						scaledAndOffsetedUVBounds.height.ToString(),
						"]\nTextures associated to this mesh are therefore being tiled by ",
						scaledAndOffsetedUVBounds.width.ToString(),
						" in width and ",
						scaledAndOffsetedUVBounds.height.ToString(),
						" in height. Given a texture of size ",
						null,
						null,
						null,
						null,
						null,
						null,
						null,
						null,
						null,
						null,
						null,
						null
					};
					Vector2 vector = inputTextureSize;
					obj2[11] = vector.ToString();
					obj2[12] = ", it's tiled size will be (";
					obj2[13] = result.x.ToString();
					obj2[14] = ", ";
					obj2[15] = result.y.ToString();
					obj2[16] = "), which is too big (the max. texture size is (";
					obj2[17] = 16384.ToString();
					obj2[18] = ", ";
					obj2[19] = 16384.ToString();
					obj2[20] = "))\nThis leads to quality loss in the atlas texture. You should consider editing the UV of mesh '";
					obj2[21] = materialToCombine._meshHavingBiggestUVBounds.name;
					obj2[22] = "' with a 3D modeler tool to avoid this problem.";
					obj.AddWarningMessage(string.Concat(obj2));
					uvOutOfBoundWarnMesh.Add(materialToCombine._meshHavingBiggestUVBounds.GetInstanceID());
				}
				result.Set(result.x / (float)num3, result.y / (float)num3, num3);
			}
			return result;
		}

		private Texture2D CopyTexture(Texture2D texture, Rect materialUVBounds, Rect meshUVBounds, Material mat, Vector3 textureInAtlasSize, Vector2 targetTextureSize, bool isMainTexture)
		{
			int num = (int)Mathf.Sign(materialUVBounds.width);
			int num2 = (int)Mathf.Sign(materialUVBounds.height);
			float num3 = Mathf.Abs(materialUVBounds.width);
			float num4 = Mathf.Abs(materialUVBounds.height);
			Color color = Color.white;
			if (mat.HasProperty("_Color"))
			{
				color = mat.color;
			}
			bool flag = false;
			if (num3 != 1f || num4 != 1f || materialUVBounds.position != Vector2.zero)
			{
				flag = true;
			}
			if (!CheckTextureImportSettings(texture).isReadable)
			{
				Logger.Instance.AddLog("SuperCombiner", "The format of texture '" + texture.name + "' is not handled by Unity. Try manually setting 'Read/Write Enabled' parameter to true or converting this texture into a known format.", Logger.LogLevel.LOG_ERROR);
				return CreateColoredTexture2D((int)textureInAtlasSize.x, (int)textureInAtlasSize.y, Color.white);
			}
			Texture2D texture2D = new Texture2D(texture.width, texture.height, TextureFormat.RGBA32, mipChain: false);
			texture2D.name = texture.name;
			texture2D.SetPixels(texture.GetPixels());
			if (texture.width != (int)targetTextureSize.x || texture.height != (int)targetTextureSize.y)
			{
				TextureScale.Bilinear(texture2D, (int)targetTextureSize.x, (int)targetTextureSize.y);
				Logger.Instance.AddLog("SuperCombiner", "Texture '" + texture.name + "' will be scaled from " + GetStringTextureSize(texture.width, texture.height) + " to " + GetStringTextureSize(targetTextureSize.x, targetTextureSize.y) + " to match the size of the other textures in _material '" + mat.name + "'", Logger.LogLevel.LOG_WARNING);
			}
			Texture2D texture2D2 = new Texture2D((int)textureInAtlasSize.x, (int)textureInAtlasSize.y, texture2D.format, mipChain: false);
			texture2D2.name = texture.name;
			if (textureInAtlasSize.z != 1f && textureInAtlasSize.z > 0f)
			{
				TextureScale.Bilinear(texture2D, texture2D.width / (int)textureInAtlasSize.z, texture2D.height / (int)textureInAtlasSize.z);
			}
			if (flag)
			{
				if (Mathf.Abs(textureInAtlasSize.x - (float)texture2D.width) > 1f || Mathf.Abs(textureInAtlasSize.y - (float)texture2D.height) > 1f)
				{
					Logger.Instance.AddLog("SuperCombiner", "Texture '" + texture.name + "' is being tiled in the atlas because mesh using it has UVs out of [0, 1] bound. The tiled size is " + GetStringTextureSize(textureInAtlasSize.x, textureInAtlasSize.y) + ".");
				}
				int num5 = (int)(meshUVBounds.xMin * (float)texture2D.width * mat.mainTextureScale.x + mat.mainTextureOffset.x * (float)texture2D.width);
				int num6 = (int)(meshUVBounds.yMin * (float)texture2D.height * mat.mainTextureScale.y + mat.mainTextureOffset.y * (float)texture2D.height);
				int i = 0;
				int j = 0;
				if (num < 0 || num2 < 0 || (!color.Equals(Color.white) & isMainTexture))
				{
					for (i = 0; i < texture2D2.width; i++)
					{
						for (j = 0; j < texture2D2.height; j++)
						{
							texture2D2.SetPixel(i, j, texture2D.GetPixel(num * (i + num5) % texture2D.width, num2 * (j + num6) % texture2D.height) * color);
						}
					}
				}
				else
				{
					int num7 = 0;
					int num8 = 0;
					for (; i < texture2D2.width; i += num7)
					{
						int num9 = (num * (i + num5) % texture2D.width + texture2D.width) % texture2D.width;
						num7 = ((i + texture2D.width <= texture2D2.width) ? texture2D.width : (texture2D2.width - i));
						if (num9 + num7 > texture2D.width)
						{
							num7 = texture2D.width - num9;
						}
						for (; j < texture2D2.height; j += num8)
						{
							int num10 = (num2 * (j + num6) % texture2D.height + texture2D.height) % texture2D.height;
							num8 = ((j + texture2D.height <= texture2D2.height) ? texture2D.height : (texture2D2.height - j));
							if (num10 + num8 > texture2D.height)
							{
								num8 = texture2D.height - num10;
							}
							texture2D2.SetPixels(i, j, num7, num8, texture2D.GetPixels(num9, num10, num7, num8));
						}
						j = 0;
					}
				}
			}
			else if (color.Equals(Color.white) || !isMainTexture)
			{
				texture2D2.LoadRawTextureData(texture2D.GetRawTextureData());
			}
			else
			{
				for (int k = 0; k < texture2D2.width; k++)
				{
					for (int l = 0; l < texture2D2.height; l++)
					{
						texture2D2.SetPixel(k, l, texture2D.GetPixel(k, l) * color);
					}
				}
			}
			return texture2D2;
		}

		private Vector2 checkTexturesSize(Material mat, bool alignToSmallest)
		{
			Vector2 vector = Vector2.zero;
			foreach (string key in TexturePropertyNames.Keys)
			{
				if (!mat.HasProperty(key))
				{
					continue;
				}
				Texture texture = mat.GetTexture(key);
				if (!(texture != null) || ((float)texture.width == vector.x && (float)texture.height == vector.y))
				{
					continue;
				}
				if (alignToSmallest)
				{
					if (vector != Vector2.zero)
					{
						Logger.Instance.AddLog("SuperCombiner", "Material '" + mat.name + "' has various textures with different size! Textures in this _material will be scaled to match the smallest one.\nTo avoid this, ensure to have all textures in a _material of the same size. Try adjusting 'Max Size' in import settings.", Logger.LogLevel.LOG_WARNING);
					}
					if (vector == Vector2.zero || (float)(texture.width * texture.height) < vector.x * vector.y)
					{
						vector = new Vector2(texture.width, texture.height);
					}
				}
				else
				{
					if (vector != Vector2.zero)
					{
						Logger.Instance.AddLog("SuperCombiner", "Material '" + mat.name + "' has various textures with different size! Textures in this _material will be scaled to match the biggest one.\nTo avoid this, ensure to have all textures in a _material of the same size. Try adjusting 'Max Size' in import settings.", Logger.LogLevel.LOG_WARNING);
					}
					if (vector == Vector2.zero || (float)(texture.width * texture.height) > vector.x * vector.y)
					{
						vector = new Vector2(texture.width, texture.height);
					}
				}
			}
			if (vector == Vector2.zero)
			{
				vector = new Vector2(256f, 256f);
			}
			return vector;
		}

		public void SetTextures(Material mat, bool combineMaterials, MaterialToCombine materialToCombine, float tilingFactor)
		{
			Vector2 vector = checkTexturesSize(mat, alignToSmallest: false);
			Rect scaledAndOffsetedUVBounds = materialToCombine.GetScaledAndOffsetedUVBounds();
			Rect uvBounds = materialToCombine._uvBounds;
			if (tilingFactor > 1f)
			{
				combinedResult._combinedMaterials[_combinedIndex].scaleFactors.Add(tilingFactor);
				scaledAndOffsetedUVBounds.size = Vector2.Scale(scaledAndOffsetedUVBounds.size, Vector2.one * tilingFactor);
				uvBounds.position -= new Vector2(uvBounds.width * (tilingFactor - 1f) / 2f, uvBounds.height * (tilingFactor - 1f) / 2f);
			}
			else
			{
				combinedResult._combinedMaterials[_combinedIndex].scaleFactors.Add(1f);
			}
			combinedResult._combinedMaterials[_combinedIndex].meshUVBounds.Add(uvBounds);
			Vector3 textureInAtlasSize = GetTextureSizeInAtlas(vector, materialToCombine);
			foreach (KeyValuePair<string, List<Texture2D>> texturesForAtla in _texturesForAtlas)
			{
				if (mat.HasProperty(texturesForAtla.Key))
				{
					Texture texture = mat.GetTexture(texturesForAtla.Key);
					if (texture != null)
					{
						Texture2D texture2D = CopyTexture((Texture2D)texture, scaledAndOffsetedUVBounds, uvBounds, mat, textureInAtlasSize, vector, texturesForAtla.Key.Equals("_MainTex"));
						textureInAtlasSize = new Vector2(texture2D.width, texture2D.height);
						texturesForAtla.Value.Add(texture2D);
						if (importedTextures.ContainsKey(texture.GetInstanceID()) && !importedTextures[texture.GetInstanceID()].isNormal)
						{
						}
					}
					else if (texturesForAtla.Key.Equals("_MainTex"))
					{
						texturesForAtla.Value.Add(CreateColoredTexture2D((int)textureInAtlasSize.x, (int)textureInAtlasSize.y, mat.HasProperty("_Color") ? mat.color : Color.white));
						Logger.Instance.AddLog("SuperCombiner", "Creating a colored texture " + (mat.HasProperty("_Color") ? mat.color : Color.white).ToString() + " of size " + GetStringTextureSize(textureInAtlasSize.x, textureInAtlasSize.y) + " for " + TexturePropertyNames[texturesForAtla.Key] + " in _material '" + mat.name + "' because texture is missing.");
					}
					else if (texturesForAtla.Key.Equals("_EmissionMap") && mat.IsKeywordEnabled("_EMISSION") && mat.GetColor("_EmissionColor") != Color.black)
					{
						texturesForAtla.Value.Add(CreateColoredTexture2D((int)textureInAtlasSize.x, (int)textureInAtlasSize.y, Color.white));
						hasEmission = true;
						emissionColor = mat.GetColor("_EmissionColor");
						Logger.Instance.AddLog("SuperCombiner", "Creating a white texture of size " + GetStringTextureSize(textureInAtlasSize.x, textureInAtlasSize.y) + " for " + TexturePropertyNames[texturesForAtla.Key] + " in material '" + mat.name + "' because texture is missing.");
					}
					else if (texturesForAtla.Value.Count > 0)
					{
						texturesForAtla.Value.Add(CreateColoredTexture2D((int)textureInAtlasSize.x, (int)textureInAtlasSize.y, DefaultColoredTexture.GetDefaultTextureColor(texturesForAtla.Key)));
						Logger.Instance.AddLog("SuperCombiner", "Creating a colored texture " + DefaultColoredTexture.GetDefaultTextureColor(texturesForAtla.Key).ToString() + " of size " + GetStringTextureSize(textureInAtlasSize.x, textureInAtlasSize.y) + " for " + TexturePropertyNames[texturesForAtla.Key] + " in _material '" + mat.name + "' because texture is missing.");
					}
				}
				else if (texturesForAtla.Key.Equals("_MainTex"))
				{
					texturesForAtla.Value.Add(CreateColoredTexture2D((int)vector.x, (int)vector.y, mat.HasProperty("_Color") ? mat.color : Color.white));
					Logger.Instance.AddLog("SuperCombiner", "Creating a colored texture " + DefaultColoredTexture.GetDefaultTextureColor(texturesForAtla.Key).ToString() + " of size " + GetStringTextureSize(textureInAtlasSize.x, textureInAtlasSize.y) + " for " + TexturePropertyNames[texturesForAtla.Key] + " in _material '" + mat.name + "' because texture is missing.");
				}
				else if (texturesForAtla.Value.Count > 0)
				{
					Logger.Instance.AddLog("SuperCombiner", "Found materials with properties that don't match. Material '" + mat.name + "' do not have the property " + texturesForAtla.Key + " whereas others material don't, combining materials with differents properties together may lead to inconsistent results.", Logger.LogLevel.LOG_WARNING);
					if (!differentMaterialWarning)
					{
						combinedResult.AddWarningMessage("Several materials where found that don't share the same property, this can lead to inconsistent results. You should always combine materials of the same type or which share the same properties, consider splitting your GameObjects to combine by types of materials or use multi material feature to group them.");
						differentMaterialWarning = true;
					}
				}
			}
		}

		private string GetStringTextureSize(float width, float height)
		{
			return (int)width + "x" + (int)height + " pixels";
		}

		private Texture2D CreateColoredTexture2D(int width, int height, Color color)
		{
			Texture2D texture2D = new Texture2D(width, height, TextureFormat.RGBA32, mipChain: false);
			for (int i = 0; i < width; i++)
			{
				for (int j = 0; j < height; j++)
				{
					texture2D.SetPixel(i, j, color);
				}
			}
			texture2D.Apply();
			return texture2D;
		}

		private TextureImportSettings CheckTextureImportSettings(Texture2D texture)
		{
			TextureImportSettings textureImportSettings = new TextureImportSettings
			{
				isReadable = true
			};
			if (!importedTextures.ContainsKey(texture.GetInstanceID()))
			{
				importedTextures.Add(texture.GetInstanceID(), textureImportSettings);
			}
			return textureImportSettings;
		}

		private void CheckTexturesConformity()
		{
			int num = 0;
			foreach (KeyValuePair<string, List<Texture2D>> texturesForAtla in _texturesForAtlas)
			{
				if (texturesForAtla.Value.Count > 0)
				{
					num = Mathf.Max(num, texturesForAtla.Value.Count);
				}
			}
			if (num <= 0)
			{
				return;
			}
			foreach (KeyValuePair<string, List<Texture2D>> texturesForAtla2 in _texturesForAtlas)
			{
				if (texturesForAtla2.Value.Count > 0 && texturesForAtla2.Value.Count < num)
				{
					int num2 = num - texturesForAtla2.Value.Count;
					for (int i = 0; i < num2; i++)
					{
						int width = _texturesForAtlas["_MainTex"][i].width;
						int height = _texturesForAtlas["_MainTex"][i].height;
						texturesForAtla2.Value.Insert(0, CreateColoredTexture2D(width, height, DefaultColoredTexture.GetDefaultTextureColor(texturesForAtla2.Key)));
						Logger.Instance.AddLog("SuperCombiner", "Creating a colored texture " + DefaultColoredTexture.GetDefaultTextureColor(texturesForAtla2.Key).ToString() + " of size " + GetStringTextureSize(width, height) + " for " + TexturePropertyNames[texturesForAtla2.Key] + " because texture is missing.");
					}
				}
			}
		}

		public void PackTextures(int textureAtlasSize, int atlasPadding, bool combineMaterials, string name)
		{
			CheckTexturesConformity();
			int num = 0;
			foreach (KeyValuePair<string, List<Texture2D>> texturesForAtla in _texturesForAtlas)
			{
				if (texturesForAtla.Value.Count > 0)
				{
					Texture2D texture2D = new Texture2D(textureAtlasSize, textureAtlasSize, TextureFormat.RGBA32, mipChain: false);
					texture2D.Resize(textureAtlasSize, textureAtlasSize);
					Rect[] uvs = texture2D.PackTextures(texturesForAtla.Value.ToArray(), atlasPadding, textureAtlasSize);
					_packedTextures.Add(texturesForAtla.Key, texture2D);
					if (texturesForAtla.Key.Equals("_MainTex"))
					{
						combinedResult._combinedMaterials[_combinedIndex].uvs = uvs;
					}
				}
				num++;
			}
			if (!combineMaterials)
			{
				return;
			}
			Material material;
			if (combinedResult._originalMaterialList[_combinedIndex].Count > 0)
			{
				material = new Material(combinedResult._originalMaterialList[_combinedIndex][combinedResult._originalReferenceMaterial[_combinedIndex]]._material.shader);
				material.CopyPropertiesFromMaterial(combinedResult._originalMaterialList[_combinedIndex][combinedResult._originalReferenceMaterial[_combinedIndex]]._material);
			}
			else
			{
				Logger.Instance.AddLog("SuperCombiner", "No reference _material to create the combined _material. A default standard shader _material will be created", Logger.LogLevel.LOG_ERROR);
				material = new Material(Shader.Find("Standard"));
			}
			material.mainTextureOffset = Vector2.zero;
			material.mainTextureScale = Vector2.one;
			material.color = Color.white;
			material.name = name + "_material";
			foreach (KeyValuePair<string, Texture2D> packedTexture in _packedTextures)
			{
				material.SetTexture(packedTexture.Key, packedTexture.Value);
			}
			if (hasEmission)
			{
				material.SetColor("_EmissionColor", emissionColor);
				material.EnableKeyword("_EMISSION");
			}
			_copyedMaterials = material;
			combinedResult.SetCombinedMaterial(material, _combinedIndex, isOriginal: false);
		}

		public void SaveTextures(string folder, string name)
		{
		}

		public string GetTextureFilePathName(string folder, string sessionName, string textureName, int displayedIndex)
		{
			return folder + "/Textures/" + sessionName + "_" + textureName + "_" + displayedIndex + ".png";
		}
	}
}
