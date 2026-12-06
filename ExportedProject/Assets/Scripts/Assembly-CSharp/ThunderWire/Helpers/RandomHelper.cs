using System;
using System.Collections.Generic;
using System.Linq;

namespace ThunderWire.Helpers
{
	public class RandomHelper
	{
		private int _old;

		public static List<int> RandomList(int min, int max, int count)
		{
			return (from x in Enumerable.Range(min, max)
				orderby Guid.NewGuid()
				select x).Take(count).ToList();
		}

		public int Range(int min, int max)
		{
			Random rnd = new Random();
			return _old = (from x in Enumerable.Range(min, max)
				orderby rnd.Next()
				where x != _old
				select x).Take(1).Single();
		}
	}
}
