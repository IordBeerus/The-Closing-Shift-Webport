using System;
using System.Collections.Generic;
using UnityEngine;

public class GraphicScriptable : ScriptableObject
{
	public enum AntialiasingEnum
	{
		Disabled = 0,
		m_2x = 1,
		m_4x = 2,
		m_8x = 3
	}

	public enum AnisotropicFilteringEnum
	{
		Disable = 0,
		Enable = 1,
		ForceEnable = 2
	}

	public enum TextureQualityEnum
	{
		EightRes = 0,
		QuarterRes = 1,
		HalfRes = 2,
		FullRes = 3
	}

	public enum BlendWeightsEnum
	{
		OneBone = 0,
		TwoBones = 1,
		FourBones = 2
	}

	public enum vSyncEnum
	{
		DontSync = 0,
		EveryVBank = 1,
		EverySecondVBank = 2
	}

	public enum ShadowResolutionEnum
	{
		Low = 0,
		Medium = 1,
		High = 2,
		VeryHigh = 3
	}

	public enum ShadowQualityEnum
	{
		Disable = 0,
		HardOnly = 1,
		All = 2
	}

	public enum ShadowProjectionEnum
	{
		CloseFit = 0,
		StableFit = 1
	}

	public enum ShadowCascadesEnum
	{
		NoCascades = 0,
		TwoCascades = 1,
		FourCascades = 2
	}

	[Serializable]
	public class QualityLevels
	{
		public string QualityName;

		public AntialiasingEnum m_Antialiasing = AntialiasingEnum.m_8x;

		public AnisotropicFilteringEnum m_AnisotropicFiltering = AnisotropicFilteringEnum.ForceEnable;

		public TextureQualityEnum m_TextureQuality = TextureQualityEnum.FullRes;

		public BlendWeightsEnum m_BlendWeights = BlendWeightsEnum.FourBones;

		public vSyncEnum m_VSync;

		public ShadowResolutionEnum m_ShadowResolution = ShadowResolutionEnum.VeryHigh;

		public ShadowQualityEnum m_ShadowQuality = ShadowQualityEnum.All;

		public ShadowProjectionEnum m_ShadowProjection = ShadowProjectionEnum.StableFit;

		public ShadowCascadesEnum m_ShadowCascades;

		[Range(0f, 150f)]
		public int m_ShadowDistance;
	}

	public List<QualityLevels> qualityLevels = new List<QualityLevels>();
}
