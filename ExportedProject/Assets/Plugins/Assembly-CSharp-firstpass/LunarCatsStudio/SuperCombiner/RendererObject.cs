namespace LunarCatsStudio.SuperCombiner
{
	public class RendererObject<T>
	{
		private T renderer;

		private bool willBeCombined = true;

		public T Renderer
		{
			get
			{
				return renderer;
			}
			set
			{
				renderer = value;
			}
		}

		public bool WillBeCombined
		{
			get
			{
				return willBeCombined;
			}
			set
			{
				willBeCombined = value;
			}
		}

		public RendererObject(T renderer, bool willBeCombined = true)
		{
			Renderer = renderer;
			WillBeCombined = willBeCombined;
		}
	}
}
