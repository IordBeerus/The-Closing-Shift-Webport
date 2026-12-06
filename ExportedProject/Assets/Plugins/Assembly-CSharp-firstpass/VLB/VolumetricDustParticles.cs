using System;
using UnityEngine;

namespace VLB
{
	[ExecuteInEditMode]
	[DisallowMultipleComponent]
	[RequireComponent(typeof(VolumetricLightBeam))]
	[HelpURL("http://saladgamer.com/vlb-doc/comp-dustparticles/")]
	public class VolumetricDustParticles : MonoBehaviour
	{
		[Range(0f, 1f)]
		public float alpha = 0.5f;

		[Range(0.0001f, 0.1f)]
		public float size = 0.01f;

		public ParticlesDirection direction;

		public Vector3 velocity = Consts.DustParticles.VelocityDefault;

		[Obsolete("Use 'velocity' instead")]
		public float speed = 0.03f;

		public float density = 5f;

		[MinMaxRange(0f, 1f)]
		public MinMaxRangeFloat spawnDistanceRange = Consts.DustParticles.SpawnDistanceRangeDefault;

		[Obsolete("Use 'spawnDistanceRange' instead")]
		public float spawnMinDistance;

		[Obsolete("Use 'spawnDistanceRange' instead")]
		public float spawnMaxDistance = 0.7f;

		public bool cullingEnabled;

		public float cullingMaxDistance = 10f;

		[SerializeField]
		private float m_AlphaAdditionalRuntime = 1f;

		public static bool isFeatureSupported = true;

		private ParticleSystem m_Particles;

		private ParticleSystemRenderer m_Renderer;

		private Material m_Material;

		private Gradient m_GradientCached = new Gradient();

		private bool m_RuntimePropertiesDirty = true;

		private static bool ms_NoMainCameraLogged = false;

		private static Camera ms_MainCamera = null;

		private VolumetricLightBeam m_Master;

		public bool isCulled { get; private set; }

		public float alphaAdditionalRuntime
		{
			get
			{
				return m_AlphaAdditionalRuntime;
			}
			set
			{
				if (m_AlphaAdditionalRuntime != value)
				{
					m_AlphaAdditionalRuntime = value;
					m_RuntimePropertiesDirty = true;
				}
			}
		}

		public bool particlesAreInstantiated => m_Particles;

		public int particlesCurrentCount
		{
			get
			{
				if (!m_Particles)
				{
					return 0;
				}
				return m_Particles.particleCount;
			}
		}

		public int particlesMaxCount
		{
			get
			{
				if (!m_Particles)
				{
					return 0;
				}
				return m_Particles.main.maxParticles;
			}
		}

		public Camera mainCamera
		{
			get
			{
				if (!ms_MainCamera)
				{
					ms_MainCamera = Camera.main;
					if (!ms_MainCamera && !ms_NoMainCameraLogged)
					{
						Debug.LogErrorFormat(base.gameObject, "In order to use 'VolumetricDustParticles' culling, you must have a MainCamera defined in your scene.");
						ms_NoMainCameraLogged = true;
					}
				}
				return ms_MainCamera;
			}
		}

		private void Start()
		{
			isCulled = false;
			m_Master = GetComponent<VolumetricLightBeam>();
			HandleBackwardCompatibility(m_Master._INTERNAL_pluginVersion, 1940);
			InstantiateParticleSystem();
			SetActiveAndPlay();
		}

		private void InstantiateParticleSystem()
		{
			ParticleSystem[] componentsInChildren = GetComponentsInChildren<ParticleSystem>(includeInactive: true);
			for (int num = componentsInChildren.Length - 1; num >= 0; num--)
			{
				UnityEngine.Object.DestroyImmediate(componentsInChildren[num].gameObject);
			}
			m_Particles = Config.Instance.NewVolumetricDustParticles();
			if ((bool)m_Particles)
			{
				m_Particles.transform.SetParent(base.transform, worldPositionStays: false);
				m_Particles.transform.localRotation = m_Master.beamInternalLocalRotation;
				m_Renderer = m_Particles.GetComponent<ParticleSystemRenderer>();
				m_Material = new Material(m_Renderer.sharedMaterial);
				m_Renderer.material = m_Material;
			}
		}

		private void OnEnable()
		{
			SetActiveAndPlay();
		}

		private void SetActive(bool active)
		{
			if ((bool)m_Particles)
			{
				m_Particles.gameObject.SetActive(active);
			}
		}

		private void SetActiveAndPlay()
		{
			SetActive(active: true);
			Play();
		}

		private void Play()
		{
			if ((bool)m_Particles)
			{
				SetParticleProperties();
				m_Particles.Simulate(0f);
				m_Particles.Play(withChildren: true);
			}
		}

		private void OnDisable()
		{
			SetActive(active: false);
		}

		private void OnDestroy()
		{
			if ((bool)m_Particles)
			{
				UnityEngine.Object.DestroyImmediate(m_Particles.gameObject);
				m_Particles = null;
			}
			if ((bool)m_Material)
			{
				UnityEngine.Object.DestroyImmediate(m_Material);
				m_Material = null;
			}
		}

		private void Update()
		{
			UpdateCulling();
			if (m_Master.trackChangesDuringPlaytime)
			{
				SetParticleProperties();
			}
			if (m_RuntimePropertiesDirty && m_Material != null)
			{
				m_Material.SetColor(ShaderProperties.ParticlesTintColor, new Color(1f, 1f, 1f, alphaAdditionalRuntime));
				m_RuntimePropertiesDirty = false;
			}
		}

		private void SetParticleProperties()
		{
			if (!m_Particles || !m_Particles.gameObject.activeSelf)
			{
				return;
			}
			float t = Mathf.Clamp01(1f - m_Master.fresnelPow / 10f);
			float num = m_Master.fallOffEnd * (spawnDistanceRange.maxValue - spawnDistanceRange.minValue);
			float num2 = num * density;
			int maxParticles = (int)(num2 * 4f);
			ParticleSystem.MainModule main = m_Particles.main;
			ParticleSystem.MinMaxCurve startLifetime = main.startLifetime;
			startLifetime.mode = ParticleSystemCurveMode.TwoConstants;
			startLifetime.constantMin = 4f;
			startLifetime.constantMax = 6f;
			main.startLifetime = startLifetime;
			ParticleSystem.MinMaxCurve startSize = main.startSize;
			startSize.mode = ParticleSystemCurveMode.TwoConstants;
			startSize.constantMin = size * 0.9f;
			startSize.constantMax = size * 1.1f;
			main.startSize = startSize;
			ParticleSystem.MinMaxGradient startColor = main.startColor;
			if (m_Master.usedColorMode == ColorMode.Flat)
			{
				startColor.mode = ParticleSystemGradientMode.Color;
				Color color = m_Master.color;
				color.a *= alpha;
				startColor.color = color;
			}
			else
			{
				startColor.mode = ParticleSystemGradientMode.Gradient;
				Gradient colorGradient = m_Master.colorGradient;
				GradientColorKey[] colorKeys = colorGradient.colorKeys;
				GradientAlphaKey[] alphaKeys = colorGradient.alphaKeys;
				for (int i = 0; i < alphaKeys.Length; i++)
				{
					alphaKeys[i].alpha *= alpha;
				}
				m_GradientCached.SetKeys(colorKeys, alphaKeys);
				startColor.gradient = m_GradientCached;
			}
			main.startColor = startColor;
			ParticleSystem.MinMaxCurve startSpeed = main.startSpeed;
			startSpeed.constant = ((direction == ParticlesDirection.Random) ? Mathf.Abs(velocity.z) : 0f);
			main.startSpeed = startSpeed;
			ParticleSystem.VelocityOverLifetimeModule velocityOverLifetime = m_Particles.velocityOverLifetime;
			velocityOverLifetime.enabled = direction != ParticlesDirection.Random;
			velocityOverLifetime.space = ((direction != ParticlesDirection.LocalSpace) ? ParticleSystemSimulationSpace.World : ParticleSystemSimulationSpace.Local);
			velocityOverLifetime.xMultiplier = velocity.x;
			velocityOverLifetime.yMultiplier = velocity.y;
			velocityOverLifetime.zMultiplier = velocity.z;
			main.maxParticles = maxParticles;
			ParticleSystem.ShapeModule shape = m_Particles.shape;
			shape.shapeType = ParticleSystemShapeType.ConeVolume;
			float num3 = m_Master.coneAngle * Mathf.Lerp(0.7f, 1f, t);
			shape.angle = num3 * 0.5f;
			float a = m_Master.coneRadiusStart * Mathf.Lerp(0.3f, 1f, t);
			float b = Utils.ComputeConeRadiusEnd(m_Master.fallOffEnd, num3);
			shape.radius = Mathf.Lerp(a, b, spawnDistanceRange.minValue);
			shape.length = num;
			float z = m_Master.fallOffEnd * spawnDistanceRange.minValue;
			shape.position = new Vector3(0f, 0f, z);
			shape.arc = 360f;
			shape.randomDirectionAmount = ((direction == ParticlesDirection.Random) ? 1f : 0f);
			ParticleSystem.EmissionModule emission = m_Particles.emission;
			ParticleSystem.MinMaxCurve rateOverTime = emission.rateOverTime;
			rateOverTime.constant = num2;
			emission.rateOverTime = rateOverTime;
			if ((bool)m_Renderer)
			{
				m_Renderer.sortingLayerID = m_Master.sortingLayerID;
				m_Renderer.sortingOrder = m_Master.sortingOrder;
			}
		}

		private void HandleBackwardCompatibility(int serializedVersion, int newVersion)
		{
			if (serializedVersion == -1 || serializedVersion == newVersion)
			{
				return;
			}
			if (serializedVersion < 1880)
			{
				if (direction == ParticlesDirection.Random)
				{
					direction = ParticlesDirection.LocalSpace;
				}
				else
				{
					direction = ParticlesDirection.Random;
				}
				velocity = new Vector3(0f, 0f, speed);
			}
			if (serializedVersion < 1940)
			{
				spawnDistanceRange = new MinMaxRangeFloat(spawnMinDistance, spawnMaxDistance);
			}
			Utils.MarkCurrentSceneDirty();
		}

		private void UpdateCulling()
		{
			if (!m_Particles)
			{
				return;
			}
			bool flag = true;
			if ((cullingEnabled || m_Master.isFadeOutEnabled) && m_Master.hasGeometry)
			{
				if ((bool)mainCamera)
				{
					float num = cullingMaxDistance;
					if (m_Master.isFadeOutEnabled)
					{
						num = Mathf.Min(num, m_Master.fadeOutEnd);
					}
					float num2 = num * num;
					flag = m_Master.bounds.SqrDistance(mainCamera.transform.position) <= num2;
				}
				else
				{
					cullingEnabled = false;
				}
			}
			if (m_Particles.gameObject.activeSelf != flag)
			{
				SetActive(flag);
				isCulled = !flag;
			}
			if (flag && !m_Particles.isPlaying)
			{
				m_Particles.Play();
			}
		}
	}
}
