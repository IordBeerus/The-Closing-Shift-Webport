using System;
using UnityEngine;

public static class ProceduralPrimitives
{
	private static Mesh _occluderCube;

	private static Mesh _occluderSphere;

	private static Mesh _boundsCube;

	private static Mesh _blitQuad;

	public static Mesh occluderCube
	{
		get
		{
			if (_occluderCube == null)
			{
				_occluderCube = new Mesh();
				float num = 1f;
				float num2 = 1f;
				float num3 = 1f;
				Vector3 vector = new Vector3((0f - num) * 0.5f, (0f - num2) * 0.5f, num3 * 0.5f);
				Vector3 vector2 = new Vector3(num * 0.5f, (0f - num2) * 0.5f, num3 * 0.5f);
				Vector3 vector3 = new Vector3(num * 0.5f, (0f - num2) * 0.5f, (0f - num3) * 0.5f);
				Vector3 vector4 = new Vector3((0f - num) * 0.5f, (0f - num2) * 0.5f, (0f - num3) * 0.5f);
				Vector3 vector5 = new Vector3((0f - num) * 0.5f, num2 * 0.5f, num3 * 0.5f);
				Vector3 vector6 = new Vector3(num * 0.5f, num2 * 0.5f, num3 * 0.5f);
				Vector3 vector7 = new Vector3(num * 0.5f, num2 * 0.5f, (0f - num3) * 0.5f);
				Vector3 vector8 = new Vector3((0f - num) * 0.5f, num2 * 0.5f, (0f - num3) * 0.5f);
				Vector3[] vertices = new Vector3[24]
				{
					vector, vector2, vector3, vector4, vector8, vector5, vector, vector4, vector5, vector6,
					vector2, vector, vector7, vector8, vector4, vector3, vector6, vector7, vector3, vector2,
					vector8, vector7, vector6, vector5
				};
				int[] triangles = new int[36]
				{
					3, 1, 0, 3, 2, 1, 7, 5, 4, 7,
					6, 5, 11, 9, 8, 11, 10, 9, 15, 13,
					12, 15, 14, 13, 19, 17, 16, 19, 18, 17,
					23, 21, 20, 23, 22, 21
				};
				_occluderCube.vertices = vertices;
				_occluderCube.triangles = triangles;
				_occluderCube.name = "Snow Box Occluder";
				_occluderCube.RecalculateBounds();
			}
			return _occluderCube;
		}
	}

	public static Mesh occluderSphere
	{
		get
		{
			if (_occluderSphere == null)
			{
				_occluderSphere = new Mesh();
				float num = 1f;
				int num2 = 24;
				int num3 = 16;
				Vector3[] array = new Vector3[(num2 + 1) * num3 + 2];
				float num4 = (float)Math.PI;
				float num5 = num4 * 2f;
				array[0] = Vector3.up * num;
				for (int i = 0; i < num3; i++)
				{
					float f = num4 * (float)(i + 1) / (float)(num3 + 1);
					float num6 = Mathf.Sin(f);
					float y = Mathf.Cos(f);
					for (int j = 0; j <= num2; j++)
					{
						float f2 = num5 * (float)((j != num2) ? j : 0) / (float)num2;
						float num7 = Mathf.Sin(f2);
						float num8 = Mathf.Cos(f2);
						array[j + i * (num2 + 1) + 1] = new Vector3(num6 * num8, y, num6 * num7) * num;
					}
				}
				array[array.Length - 1] = Vector3.up * (0f - num);
				int[] array2 = new int[array.Length * 2 * 3];
				int num9 = 0;
				for (int k = 0; k < num2; k++)
				{
					array2[num9++] = k + 2;
					array2[num9++] = k + 1;
					array2[num9++] = 0;
				}
				for (int l = 0; l < num3 - 1; l++)
				{
					for (int m = 0; m < num2; m++)
					{
						int num10 = m + l * (num2 + 1) + 1;
						int num11 = num10 + num2 + 1;
						array2[num9++] = num10;
						array2[num9++] = num10 + 1;
						array2[num9++] = num11 + 1;
						array2[num9++] = num10;
						array2[num9++] = num11 + 1;
						array2[num9++] = num11;
					}
				}
				for (int n = 0; n < num2; n++)
				{
					array2[num9++] = array.Length - 1;
					array2[num9++] = array.Length - (n + 2) - 1;
					array2[num9++] = array.Length - (n + 1) - 1;
				}
				_occluderSphere.vertices = array;
				_occluderSphere.triangles = array2;
				_occluderSphere.name = "Snow Sphere Occluder";
				_occluderSphere.RecalculateBounds();
			}
			return _occluderSphere;
		}
	}

	public static Mesh boundsCube
	{
		get
		{
			if (_boundsCube == null)
			{
				_boundsCube = new Mesh();
				Vector3 vector = new Vector3(-0.5f, -0.5f, 0.5f);
				Vector3 vector2 = new Vector3(0.5f, -0.5f, 0.5f);
				Vector3 vector3 = new Vector3(0.5f, -0.5f, -0.5f);
				Vector3 vector4 = new Vector3(-0.5f, -0.5f, -0.5f);
				Vector3 vector5 = new Vector3(-0.5f, 0.5f, 0.5f);
				Vector3 vector6 = new Vector3(0.5f, 0.5f, 0.5f);
				Vector3 vector7 = new Vector3(0.5f, 0.5f, -0.5f);
				Vector3 vector8 = new Vector3(-0.5f, 0.5f, -0.5f);
				Vector3[] vertices = new Vector3[24]
				{
					vector, vector2, vector3, vector4, vector8, vector5, vector, vector4, vector5, vector6,
					vector2, vector, vector7, vector8, vector4, vector3, vector6, vector7, vector3, vector2,
					vector8, vector7, vector6, vector5
				};
				_boundsCube.name = "Infinite Bounds";
				_boundsCube.vertices = vertices;
				_boundsCube.bounds.SetMinMax(Vector3.one * float.MinValue, Vector3.one * float.MaxValue);
			}
			return _boundsCube;
		}
	}

	public static Mesh blitQuad
	{
		get
		{
			if (_blitQuad == null)
			{
				_blitQuad = new Mesh();
				Vector3[] array = new Vector3[4];
				int[] array2 = new int[6];
				Vector3[] array3 = new Vector3[4];
				Vector2[] array4 = new Vector2[4];
				array[0] = new Vector3(-1f, -1f, 0f);
				array[1] = new Vector3(1f, -1f, 0f);
				array[2] = new Vector3(-1f, 1f, 0f);
				array[3] = new Vector3(1f, 1f, 0f);
				array2[0] = 0;
				array2[1] = 2;
				array2[2] = 1;
				array2[3] = 2;
				array2[4] = 3;
				array2[5] = 1;
				array3[0] = -Vector3.forward;
				array3[1] = -Vector3.forward;
				array3[2] = -Vector3.forward;
				array3[3] = -Vector3.forward;
				array4[0] = new Vector2(0f, 1f);
				array4[1] = new Vector2(1f, 1f);
				array4[2] = new Vector2(0f, 0f);
				array4[3] = new Vector2(1f, 0f);
				_blitQuad.vertices = array;
				_blitQuad.normals = array3;
				_blitQuad.uv = array4;
				_blitQuad.triangles = array2;
				_blitQuad.name = "Blit Quad";
				_blitQuad.RecalculateBounds();
			}
			return _blitQuad;
		}
	}
}
