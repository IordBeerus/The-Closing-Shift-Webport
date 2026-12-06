using UnityEngine.Rendering.PostProcessing;

namespace MK.Glow.LWRP
{
	public sealed class MKGlowRenderer : PostProcessEffectRenderer<MKGlow>
	{
		private Effect effect = new Effect();

		private RenderTarget _source;

		private RenderTarget _destination;

		public override void Init()
		{
			effect.Enable(RenderPipeline.SRP);
		}

		public override void Release()
		{
			effect.Disable();
		}

		public override void Render(PostProcessRenderContext context)
		{
			context.command.BeginSample(PipelineProperties.CommandBufferProperties.commandBufferName);
			_source.renderTargetIdentifier = context.source;
			_destination.renderTargetIdentifier = context.destination;
			SettingsPPSV2 settingsPPSV = base.settings;
			CameraDataPPSv2 cameraData = context.camera;
			effect.Build(_source, _destination, settingsPPSV, context.command, cameraData, context.camera);
			context.command.EndSample(PipelineProperties.CommandBufferProperties.commandBufferName);
		}
	}
}
