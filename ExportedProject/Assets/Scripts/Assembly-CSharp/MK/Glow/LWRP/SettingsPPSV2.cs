namespace MK.Glow.LWRP
{
	internal sealed class SettingsPPSV2 : Settings
	{
		public static implicit operator SettingsPPSV2(MKGlow input)
		{
			SettingsPPSV2 settingsPPSV = new SettingsPPSV2();
			settingsPPSV.allowComputeShaders = false;
			settingsPPSV.allowGeometryShaders = false;
			settingsPPSV.renderPriority = input.renderPriority;
			settingsPPSV.debugView = input.debugView;
			settingsPPSV.quality = input.quality;
			settingsPPSV.antiFlickerMode = input.antiFlickerMode;
			settingsPPSV.workflow = input.workflow;
			settingsPPSV.selectiveRenderLayerMask = input.selectiveRenderLayerMask;
			settingsPPSV.anamorphicRatio = input.anamorphicRatio;
			settingsPPSV.lumaScale = input.lumaScale;
			settingsPPSV.bloomThreshold = input.bloomThreshold;
			settingsPPSV.bloomScattering = input.bloomScattering;
			settingsPPSV.bloomIntensity = input.bloomIntensity;
			settingsPPSV.blooming = input.blooming;
			settingsPPSV.allowLensSurface = input.allowLensSurface;
			settingsPPSV.lensSurfaceDirtTexture = input.lensSurfaceDirtTexture;
			settingsPPSV.lensSurfaceDirtIntensity = input.lensSurfaceDirtIntensity;
			settingsPPSV.lensSurfaceDiffractionTexture = input.lensSurfaceDiffractionTexture;
			settingsPPSV.lensSurfaceDiffractionIntensity = input.lensSurfaceDiffractionIntensity;
			settingsPPSV.allowLensFlare = input.allowLensFlare;
			settingsPPSV.lensFlareStyle = input.lensFlareStyle;
			settingsPPSV.lensFlareGhostFade = input.lensFlareGhostFade;
			settingsPPSV.lensFlareGhostIntensity = input.lensFlareGhostIntensity;
			settingsPPSV.lensFlareThreshold = input.lensFlareThreshold;
			settingsPPSV.lensFlareScattering = input.lensFlareScattering;
			settingsPPSV.lensFlareColorRamp = input.lensFlareColorRamp;
			settingsPPSV.lensFlareChromaticAberration = input.lensFlareChromaticAberration;
			settingsPPSV.lensFlareGhostCount = input.lensFlareGhostCount;
			settingsPPSV.lensFlareGhostDispersal = input.lensFlareGhostDispersal;
			settingsPPSV.lensFlareHaloFade = input.lensFlareHaloFade;
			settingsPPSV.lensFlareHaloIntensity = input.lensFlareHaloIntensity;
			settingsPPSV.lensFlareHaloSize = input.lensFlareHaloSize;
			settingsPPSV.SetLensFlarePreset(input.lensFlareStyle);
			settingsPPSV.allowGlare = input.allowGlare;
			settingsPPSV.glareBlend = input.glareBlend;
			settingsPPSV.glareIntensity = input.glareIntensity;
			settingsPPSV.glareThreshold = input.glareThreshold;
			settingsPPSV.glareStreaks = input.glareStreaks;
			settingsPPSV.glareScattering = input.glareScattering;
			settingsPPSV.glareStyle = input.glareStyle;
			settingsPPSV.glareAngle = input.glareAngle;
			settingsPPSV.glareSample0Scattering = input.glareSample0Scattering;
			settingsPPSV.glareSample0Angle = input.glareSample0Angle;
			settingsPPSV.glareSample0Intensity = input.glareSample0Intensity;
			settingsPPSV.glareSample0Offset = input.glareSample0Offset;
			settingsPPSV.glareSample1Scattering = input.glareSample1Scattering;
			settingsPPSV.glareSample1Angle = input.glareSample1Angle;
			settingsPPSV.glareSample1Intensity = input.glareSample1Intensity;
			settingsPPSV.glareSample1Offset = input.glareSample1Offset;
			settingsPPSV.glareSample2Scattering = input.glareSample2Scattering;
			settingsPPSV.glareSample2Angle = input.glareSample2Angle;
			settingsPPSV.glareSample2Intensity = input.glareSample2Intensity;
			settingsPPSV.glareSample2Offset = input.glareSample2Offset;
			settingsPPSV.glareSample3Scattering = input.glareSample3Scattering;
			settingsPPSV.glareSample3Angle = input.glareSample3Angle;
			settingsPPSV.glareSample3Intensity = input.glareSample3Intensity;
			settingsPPSV.glareSample3Offset = input.glareSample3Offset;
			settingsPPSV.SetGlarePreset(input.glareStyle);
			return settingsPPSV;
		}
	}
}
