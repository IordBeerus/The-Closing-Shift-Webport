using System.Collections.Generic;

namespace MK.Glow
{
	internal sealed class ComputeShaderVariants
	{
		internal static class KeywordValues
		{
			internal const int BLOOM = 1;

			internal const int LENS_SURFACE = 1;

			internal const int LENS_FLARE = 1;

			internal const int GLARE = 4;

			internal const int MK_NATURAL = 1;

			internal const int RENDER_PRIORITY = 2;
		}

		internal struct KeywordState
		{
			public int bloom;

			public int lensSurface;

			public int lensFlare;

			public int glare;

			public int natural;

			public int renderPriority;

			public KeywordState(int bloom, int lensSurface, int lensFlare, int glare, int natural, int renderPriority)
			{
				this.bloom = bloom;
				this.lensSurface = lensSurface;
				this.lensFlare = lensFlare;
				this.glare = glare;
				this.natural = natural;
				this.renderPriority = renderPriority;
			}
		}

		private Dictionary<KeywordState, int> variants = new Dictionary<KeywordState, int>();

		internal void GetVariantNumber(KeywordState features, out int index)
		{
			variants.TryGetValue(features, out index);
		}

		public ComputeShaderVariants(int offset)
		{
			int num = 0;
			for (int i = 0; i <= 2; i++)
			{
				for (int j = 0; j <= 1; j++)
				{
					for (int k = 0; k <= 4; k++)
					{
						for (int l = 0; l <= 1; l++)
						{
							for (int m = 0; m <= 1; m++)
							{
								for (int n = 0; n <= 1; n++)
								{
									variants.Add(new KeywordState(n, m, l, k, j, i), num + offset);
									num++;
								}
							}
						}
					}
				}
			}
		}
	}
}
