using UnityEngine;

namespace ThunderWire.Helpers
{
	public static class InputHelper
	{
		public static float GetKeyAxis(Axis axis, float from, bool lerpIn, float speed)
		{
			switch (axis)
			{
			case Axis.Forward:
				if (lerpIn)
				{
					if (from < 0.9f)
					{
						return from += Time.deltaTime * speed;
					}
					return 1f;
				}
				if (from > 0.1f)
				{
					return from -= Time.deltaTime * speed;
				}
				return 0f;
			case Axis.Backward:
				if (lerpIn)
				{
					if (from > -0.9f)
					{
						return from -= Time.deltaTime * speed;
					}
					return -1f;
				}
				if (from < -0.1f)
				{
					return from += Time.deltaTime * speed;
				}
				return 0f;
			case Axis.Left:
				if (lerpIn)
				{
					if (from > -0.9f)
					{
						return from -= Time.deltaTime * speed;
					}
					return -1f;
				}
				if (from < -0.1f)
				{
					return from += Time.deltaTime * speed;
				}
				return 0f;
			case Axis.Right:
				if (lerpIn)
				{
					if (from < 0.9f)
					{
						return from += Time.deltaTime * speed;
					}
					return 1f;
				}
				if (from > 0.1f)
				{
					return from -= Time.deltaTime * speed;
				}
				return 0f;
			default:
				return 0f;
			}
		}
	}
}
