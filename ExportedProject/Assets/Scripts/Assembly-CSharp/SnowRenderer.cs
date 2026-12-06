using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

[ExecuteInEditMode]
public class SnowRenderer : MonoBehaviour
{
	private enum Pass
	{
		ALBEDO = 0,
		SPECULAR = 1,
		NORMAL = 2,
		LIGHT = 3,
		LIGHT_HDR = 4,
		COPY = 5,
		COUNT = 6
	}

	private struct snowBufferEntry
	{
		public RenderTexture m_CoverageBuffer;

		public CommandBuffer m_BeforeReflections;

		public CommandBuffer m_BeforeGBuffer;

		public CommandBuffer m_AfterForwardOpaque;
	}

	public Camera m_snowCamera;

	private static SnowRenderer m_Instance;

	private bool m_IsDirty = true;

	private Material m_OcclusionMaterial;

	private Material m_SnowMaterial;

	private Material m_ForwardMaterial;

	[SerializeField]
	private bool m_Textured = true;

	[SerializeField]
	private bool m_TilingFix;

	[SerializeField]
	private bool m_TriplanarProjection;

	[SerializeField]
	private float m_SnowTextureScale = 1f;

	[Range(0f, 1f)]
	[SerializeField]
	private float m_SnowSmoothness = 0.1f;

	[Range(0f, 1f)]
	[SerializeField]
	private float m_NormalStrength = 1f;

	[Range(0f, 180f)]
	[SerializeField]
	private float m_SnowAngle = 90f;

	[Range(0f, 1f)]
	[SerializeField]
	private float m_Gain = 0.5f;

	[SerializeField]
	private Color m_Tint = Color.white;

	[SerializeField]
	private Color m_SpecularTint = Color.white;

	[SerializeField]
	private Color m_SnowClearColor = Color.white;

	[SerializeField]
	private Texture m_SnowAlbedo;

	[SerializeField]
	private Texture m_SnowSpecular;

	[SerializeField]
	private Texture m_SnowNormals;

	private int m_TempAlbedo;

	private int m_TempSpecular;

	private int m_TempNormal;

	private int m_TempEmission;

	private int m_DepthCopy;

	private Dictionary<Camera, snowBufferEntry> m_Cameras = new Dictionary<Camera, snowBufferEntry>();

	public static SnowRenderer instance
	{
		get
		{
			if (m_Instance == null)
			{
				m_Instance = UnityEngine.Object.FindObjectOfType<SnowRenderer>();
			}
			return m_Instance;
		}
	}

	public bool useTextures
	{
		get
		{
			return m_Textured;
		}
		set
		{
			m_IsDirty = m_IsDirty || m_Textured != value;
			m_Textured = value;
		}
	}

	public bool useTilingFix
	{
		get
		{
			return m_TilingFix;
		}
		set
		{
			m_IsDirty = m_IsDirty || m_TilingFix != value;
			m_TilingFix = value;
		}
	}

	public bool useTriplanarProjectionMapping
	{
		get
		{
			return m_TriplanarProjection;
		}
		set
		{
			m_IsDirty = m_IsDirty || m_TriplanarProjection != value;
			m_TriplanarProjection = value;
		}
	}

	public float snowUVScale
	{
		get
		{
			return m_SnowTextureScale;
		}
		set
		{
			m_IsDirty = true;
			m_SnowTextureScale = value;
		}
	}

	public float snowSmoothness
	{
		get
		{
			return m_SnowSmoothness;
		}
		set
		{
			m_IsDirty = true;
			m_SnowSmoothness = value;
		}
	}

	public float normalMapIntensity
	{
		get
		{
			return m_NormalStrength;
		}
		set
		{
			m_IsDirty = true;
			m_NormalStrength = value;
		}
	}

	public float snowCoverageAngle
	{
		get
		{
			return m_SnowAngle;
		}
		set
		{
			m_IsDirty = true;
			m_SnowAngle = value;
		}
	}

	public float gain
	{
		get
		{
			return m_Gain;
		}
		set
		{
			m_IsDirty = true;
			m_Gain = value;
		}
	}

	public Color snowAlbedoColor
	{
		get
		{
			return m_Tint;
		}
		set
		{
			m_IsDirty = true;
			m_Tint = value;
		}
	}

	public Color snowSpecularColor
	{
		get
		{
			return m_SpecularTint;
		}
		set
		{
			m_IsDirty = true;
			m_SpecularTint = value;
		}
	}

	public Color snowClearColor
	{
		get
		{
			return m_SnowClearColor;
		}
		set
		{
			m_IsDirty = true;
			m_SnowClearColor = value;
		}
	}

	public Texture snowAlbedo
	{
		get
		{
			return m_SnowAlbedo;
		}
		set
		{
			m_IsDirty = true;
			m_SnowAlbedo = value;
		}
	}

	public Texture snowSpecular
	{
		get
		{
			return m_SnowSpecular;
		}
		set
		{
			m_IsDirty = true;
			m_SnowSpecular = value;
		}
	}

	public Texture snowNormalMap
	{
		get
		{
			return m_SnowNormals;
		}
		set
		{
			m_IsDirty = true;
			m_SnowNormals = value;
		}
	}

	public void MarkDirty()
	{
		m_IsDirty = true;
	}

	public bool GetCoverageBuffer(Camera cam, out RenderTexture renderTex)
	{
		if (m_Cameras.ContainsKey(cam))
		{
			renderTex = m_Cameras[cam].m_CoverageBuffer;
			return true;
		}
		renderTex = null;
		return false;
	}

	public void OnDisable()
	{
		foreach (KeyValuePair<Camera, snowBufferEntry> camera in m_Cameras)
		{
			if ((bool)camera.Key)
			{
				camera.Key.RemoveCommandBuffer(CameraEvent.BeforeReflections, camera.Value.m_BeforeReflections);
				camera.Key.RemoveCommandBuffer(CameraEvent.BeforeGBuffer, camera.Value.m_BeforeGBuffer);
				camera.Key.RemoveCommandBuffer(CameraEvent.AfterForwardOpaque, camera.Value.m_AfterForwardOpaque);
				camera.Value.m_CoverageBuffer.Release();
			}
		}
		m_Cameras.Clear();
		UnityEngine.Object.DestroyImmediate(m_OcclusionMaterial);
		UnityEngine.Object.DestroyImmediate(m_SnowMaterial);
		UnityEngine.Object.DestroyImmediate(m_ForwardMaterial);
		Shader.SetGlobalFloat("_SnowTargetLevel", 0f);
		Shader.SetGlobalFloat("_SnowCoverageDeg", 0f);
		Camera.onPreRender = (Camera.CameraCallback)Delegate.Remove(Camera.onPreRender, new Camera.CameraCallback(SetVariablesForCamera));
	}

	private void StartEnable()
	{
		if (m_Cameras == null)
		{
			m_Cameras = new Dictionary<Camera, snowBufferEntry>();
		}
		m_IsDirty = true;
		m_TempAlbedo = Shader.PropertyToID("_TempAlbedo");
		m_TempSpecular = Shader.PropertyToID("_TempSpecular");
		m_TempNormal = Shader.PropertyToID("_TempNormal");
		m_TempEmission = Shader.PropertyToID("_TempEmission");
		m_DepthCopy = Shader.PropertyToID("_DepthCopy");
	}

	private void OnEnable()
	{
		StartEnable();
		Camera.onPreRender = (Camera.CameraCallback)Delegate.Combine(Camera.onPreRender, new Camera.CameraCallback(SetVariablesForCamera));
	}

	private void Start()
	{
		StartEnable();
	}

	private void OnDrawGizmos()
	{
		Gizmos.DrawIcon(base.transform.position, "ScreenSpaceSnow/Snowflake.png", allowScaling: true);
	}

	private void DrawArrow(Vector3 pos, Vector3 direction, float arrowHeadLength = 0.25f, float arrowHeadAngle = 20f)
	{
		Gizmos.DrawRay(pos, direction);
		Vector3 vector = Quaternion.LookRotation(direction) * Quaternion.Euler(0f, 180f + arrowHeadAngle, 0f) * new Vector3(0f, 0f, 1f);
		Vector3 vector2 = Quaternion.LookRotation(direction) * Quaternion.Euler(0f, 180f - arrowHeadAngle, 0f) * new Vector3(0f, 0f, 1f);
		Gizmos.DrawRay(pos + direction, vector * arrowHeadLength);
		Gizmos.DrawRay(pos + direction, vector2 * arrowHeadLength);
	}

	private void OnDrawGizmosSelected()
	{
		Gizmos.color = Color.blue;
		Gizmos.matrix = base.transform.localToWorldMatrix;
		DrawArrow(Vector3.forward * -1.5f, Vector3.forward * 3f, 0.4f, 30f);
		DrawArrow(Vector3.forward * -1.3f + Vector3.up * 0.2f, Vector3.forward * 2.6f, 0.4f, 30f);
		DrawArrow(Vector3.forward * -1.3f - Vector3.up * 0.2f, Vector3.forward * 2.6f, 0.4f, 30f);
		DrawArrow(Vector3.forward * -1.3f + Vector3.right * 0.2f, Vector3.forward * 2.6f, 0.4f, 30f);
		DrawArrow(Vector3.forward * -1.3f - Vector3.right * 0.2f, Vector3.forward * 2.6f, 0.4f, 30f);
	}

	public void SetVariablesForCamera(Camera cam)
	{
		if (cam.stereoEnabled)
		{
			Matrix4x4 inverse = cam.GetStereoViewMatrix(Camera.StereoscopicEye.Left).inverse;
			Matrix4x4 inverse2 = cam.GetStereoViewMatrix(Camera.StereoscopicEye.Right).inverse;
			Matrix4x4 stereoProjectionMatrix = cam.GetStereoProjectionMatrix(Camera.StereoscopicEye.Left);
			Matrix4x4 stereoProjectionMatrix2 = cam.GetStereoProjectionMatrix(Camera.StereoscopicEye.Right);
			Matrix4x4 inverse3 = GL.GetGPUProjectionMatrix(stereoProjectionMatrix, renderIntoTexture: true).inverse;
			Matrix4x4 inverse4 = GL.GetGPUProjectionMatrix(stereoProjectionMatrix2, renderIntoTexture: true).inverse;
			inverse3[1, 1] *= -1f;
			inverse4[1, 1] *= -1f;
			Shader.SetGlobalMatrix("_SnowLeftWorldFromView", inverse);
			Shader.SetGlobalMatrix("_SnowRightWorldFromView", inverse2);
			Shader.SetGlobalMatrix("_SnowLeftViewFromScreen", inverse3);
			Shader.SetGlobalMatrix("_SnowRightViewFromScreen", inverse4);
		}
		else
		{
			Matrix4x4 cameraToWorldMatrix = cam.cameraToWorldMatrix;
			Matrix4x4 inverse5 = GL.GetGPUProjectionMatrix(cam.projectionMatrix, renderIntoTexture: true).inverse;
			inverse5[1, 1] *= -1f;
			Shader.SetGlobalMatrix("_SnowLeftWorldFromView", cameraToWorldMatrix);
			Shader.SetGlobalMatrix("_SnowLeftViewFromScreen", inverse5);
		}
		Shader.SetGlobalFloat("_SnowTargetLevel", m_SnowClearColor.r);
		Shader.SetGlobalFloat("_SnowCoverageDeg", Mathf.InverseLerp(0f, 180f, m_SnowAngle));
		Shader.SetGlobalVector("_SnowFallParameters", new Vector4(0f - base.transform.forward.x, 0f - base.transform.forward.y, 0f - base.transform.forward.z, Mathf.InverseLerp(180f, 0f, m_SnowAngle) * 2f - 1f));
		Shader.SetGlobalVector("_SnowColAndCutoff", new Vector4(m_Tint.r, m_Tint.g, m_Tint.b, m_Tint.a));
		Shader.SetGlobalVector("_SnowSpecAndSmoothness", new Vector4(m_SpecularTint.r, m_SpecularTint.g, m_SpecularTint.b, m_SnowSmoothness));
		Shader.SetGlobalFloat("_SnowGainPower", m_Gain);
	}

	public void RenderSnowForCamera(Camera cam, bool isSceneCam = false)
	{
		if (cam.renderingPath != RenderingPath.DeferredShading)
		{
			return;
		}
		if (!base.gameObject.activeInHierarchy || !base.enabled)
		{
			OnDisable();
			return;
		}
		if (!m_OcclusionMaterial)
		{
			m_OcclusionMaterial = new Material(Shader.Find("Hidden/ScreenSpaceSnowOccluders"));
			m_OcclusionMaterial.name = "Occlusion Material";
			m_OcclusionMaterial.hideFlags = HideFlags.HideAndDontSave;
		}
		if (!m_SnowMaterial)
		{
			m_SnowMaterial = new Material(Shader.Find("Hidden/ScreenSpaceSnow"));
			m_SnowMaterial.name = "Snow Material";
			m_SnowMaterial.hideFlags = HideFlags.HideAndDontSave;
		}
		if (!m_ForwardMaterial)
		{
			m_ForwardMaterial = new Material(Shader.Find("Hidden/ScreenSpaceSnowForward"));
			m_ForwardMaterial.name = "Forward Snow Material";
			m_ForwardMaterial.hideFlags = HideFlags.HideAndDontSave;
		}
		snowBufferEntry value = default;
		if (m_Cameras.ContainsKey(cam))
		{
			value = m_Cameras[cam];
			if (value.m_CoverageBuffer.width != cam.pixelWidth || value.m_CoverageBuffer.height != cam.pixelHeight)
			{
				value.m_CoverageBuffer = new RenderTexture(cam.pixelWidth, cam.pixelHeight, 0, RenderTextureFormat.R8);
			}
			value.m_BeforeReflections.Clear();
			value.m_BeforeGBuffer.Clear();
			value.m_AfterForwardOpaque.Clear();
			m_Cameras[cam] = value;
		}
		else
		{
			value.m_BeforeReflections = new CommandBuffer();
			value.m_BeforeReflections.name = "Screen Space Snow - Write Snow";
			value.m_BeforeGBuffer = new CommandBuffer();
			value.m_BeforeGBuffer.name = "Screen Space Snow - Clear Coverage";
			value.m_AfterForwardOpaque = new CommandBuffer();
			value.m_AfterForwardOpaque.name = "Screen Space Snow - Forward Renderers";
			value.m_CoverageBuffer = new RenderTexture(cam.pixelWidth, cam.pixelHeight, 0, RenderTextureFormat.R8);
			m_Cameras[cam] = value;
			cam.AddCommandBuffer(CameraEvent.BeforeReflections, value.m_BeforeReflections);
			cam.AddCommandBuffer(CameraEvent.BeforeGBuffer, value.m_BeforeGBuffer);
			cam.AddCommandBuffer(CameraEvent.AfterForwardOpaque, value.m_AfterForwardOpaque);
		}
		SnowRendererSystem snowRendererSystem = SnowRendererSystem.instance;
		Shader.SetGlobalTexture("_Coverage", value.m_CoverageBuffer);
		value.m_BeforeGBuffer.SetRenderTarget(value.m_CoverageBuffer);
		value.m_BeforeGBuffer.ClearRenderTarget(clearDepth: false, clearColor: true, m_SnowClearColor);
		value.m_BeforeReflections.GetTemporaryRT(m_DepthCopy, -1, -1, 0, FilterMode.Point, RenderTextureFormat.RFloat);
		value.m_BeforeReflections.SetRenderTarget(new RenderTargetIdentifier(m_DepthCopy));
		value.m_BeforeReflections.ClearRenderTarget(clearDepth: false, clearColor: true, Color.black);
		value.m_BeforeReflections.DrawMesh(ProceduralPrimitives.blitQuad, Matrix4x4.identity, m_OcclusionMaterial, 0, 3);
		if (cam.stereoEnabled)
		{
			value.m_BeforeReflections.SetRenderTarget(value.m_CoverageBuffer);
		}
		else if (!isSceneCam)
		{
			value.m_BeforeReflections.SetRenderTarget(value.m_CoverageBuffer, new RenderTargetIdentifier(BuiltinRenderTextureType.ResolvedDepth));
		}
		else
		{
			value.m_BeforeReflections.SetRenderTarget(value.m_CoverageBuffer);
		}
		foreach (SnowOccluderBase shapeOccluder in snowRendererSystem.m_ShapeOccluders)
		{
			value.m_BeforeReflections.SetGlobalFloat("_SnowAmount", shapeOccluder.m_SnowAmount);
			value.m_BeforeReflections.SetGlobalVector("_FeatherScale", new Vector4(shapeOccluder.m_FeatherScale.x, shapeOccluder.m_FeatherScale.y, shapeOccluder.m_FeatherScale.z, shapeOccluder.m_Radius));
			value.m_BeforeReflections.DrawRenderer(shapeOccluder.m_Renderer, m_OcclusionMaterial, 0, (int)shapeOccluder.m_Shape);
		}
		value.m_BeforeReflections.ReleaseTemporaryRT(m_DepthCopy);
		value.m_BeforeReflections.SetGlobalTexture("_AlbedoTex", m_SnowAlbedo);
		value.m_BeforeReflections.SetGlobalTexture("_SpecularTex", m_SnowSpecular);
		value.m_BeforeReflections.SetGlobalTexture("_NormalsTex", m_SnowNormals);
		value.m_BeforeReflections.SetGlobalTexture("_Coverage", value.m_CoverageBuffer);
		if (m_TilingFix)
		{
			value.m_BeforeReflections.EnableShaderKeyword("TILING_FIX");
		}
		else
		{
			value.m_BeforeReflections.DisableShaderKeyword("TILING_FIX");
		}
		if (m_Textured)
		{
			value.m_BeforeReflections.EnableShaderKeyword("TEXTURED");
		}
		else
		{
			value.m_BeforeReflections.DisableShaderKeyword("TEXTURED");
		}
		if (m_TriplanarProjection)
		{
			value.m_BeforeReflections.EnableShaderKeyword("TRIPLANAR_PROJ");
		}
		else
		{
			value.m_BeforeReflections.DisableShaderKeyword("TRIPLANAR_PROJ");
		}
		value.m_BeforeReflections.SetGlobalFloat("_SnowTextureScale", 1f / m_SnowTextureScale);
		value.m_BeforeReflections.SetGlobalFloat("_NormalStrength", m_NormalStrength);
		value.m_BeforeReflections.GetTemporaryRT(m_TempNormal, cam.pixelWidth, cam.pixelHeight, 0, FilterMode.Point, RenderTextureFormat.ARGB2101010);
		value.m_BeforeReflections.Blit(new RenderTargetIdentifier(BuiltinRenderTextureType.GBuffer2), m_TempNormal, m_SnowMaterial, 5);
		value.m_BeforeReflections.Blit(m_TempNormal, new RenderTargetIdentifier(BuiltinRenderTextureType.GBuffer2), m_SnowMaterial, 2);
		value.m_BeforeReflections.GetTemporaryRT(m_TempAlbedo, cam.pixelWidth, cam.pixelHeight, 0, FilterMode.Point, RenderTextureFormat.ARGB32);
		value.m_BeforeReflections.Blit(new RenderTargetIdentifier(BuiltinRenderTextureType.GBuffer0), m_TempAlbedo, m_SnowMaterial, 5);
		value.m_BeforeReflections.Blit(m_TempAlbedo, new RenderTargetIdentifier(BuiltinRenderTextureType.GBuffer0), m_SnowMaterial, 0);
		value.m_BeforeReflections.ReleaseTemporaryRT(m_TempAlbedo);
		value.m_BeforeReflections.GetTemporaryRT(m_TempSpecular, cam.pixelWidth, cam.pixelHeight, 0, FilterMode.Point, RenderTextureFormat.ARGB32);
		value.m_BeforeReflections.Blit(new RenderTargetIdentifier(BuiltinRenderTextureType.GBuffer1), m_TempSpecular, m_SnowMaterial, 5);
		value.m_BeforeReflections.Blit(m_TempSpecular, new RenderTargetIdentifier(BuiltinRenderTextureType.GBuffer1), m_SnowMaterial, 1);
		value.m_BeforeReflections.ReleaseTemporaryRT(m_TempSpecular);
		if (!cam.allowHDR)
		{
			value.m_BeforeReflections.GetTemporaryRT(m_TempEmission, cam.pixelWidth, cam.pixelHeight, 0, FilterMode.Point, RenderTextureFormat.ARGB2101010);
			value.m_BeforeReflections.Blit(new RenderTargetIdentifier(BuiltinRenderTextureType.GBuffer3), m_TempEmission, m_SnowMaterial, 5);
			value.m_BeforeReflections.Blit(m_TempEmission, new RenderTargetIdentifier(BuiltinRenderTextureType.GBuffer3), m_SnowMaterial, 3);
			value.m_BeforeReflections.ReleaseTemporaryRT(m_TempEmission);
		}
		else
		{
			Debug.LogWarningFormat("HDR Snow not fully supported. Please switch to LDR, on Camera {0}", cam.name);
			value.m_BeforeReflections.SetRenderTarget(new RenderTargetIdentifier(BuiltinRenderTextureType.CameraTarget));
			value.m_BeforeReflections.ClearRenderTarget(clearDepth: false, clearColor: true, Color.black);
		}
		value.m_BeforeReflections.ReleaseTemporaryRT(m_TempNormal);
		foreach (ForwardPassSnow item in snowRendererSystem.m_ForwardSnow)
		{
			value.m_AfterForwardOpaque.DrawRenderer(item.m_Renderer, m_ForwardMaterial, 0);
		}
	}

	public void Update()
	{
		RenderSnowForCamera(m_snowCamera);
		m_IsDirty = false;
	}
}
