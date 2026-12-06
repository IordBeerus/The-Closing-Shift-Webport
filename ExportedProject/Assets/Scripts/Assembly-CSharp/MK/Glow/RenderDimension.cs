namespace MK.Glow
{
	internal struct RenderDimension : IDimension
	{
		public int width { get; set; }

		public int height { get; set; }

		public RenderDimension renderDimension => this;

		public RenderDimension(int width, int height)
		{
			this = default;
			this.width = width;
			this.height = height;
		}
	}
}
