using System;
using System.Collections.Generic;

namespace WaterBuoyancy.Collections
{
	public class MinHeap<T>
	{
		private const int INITIAL_CAPACITY = 4;

		private T[] arr;

		private int lastItemIndex;

		private IComparer<T> comparer;

		public int Count => lastItemIndex + 1;

		public MinHeap()
			: this(4, (IComparer<T>)Comparer<T>.Default)
		{
		}

		public MinHeap(int capacity)
			: this(capacity, (IComparer<T>)Comparer<T>.Default)
		{
		}

		public MinHeap(IComparer<T> comparer)
			: this(4, comparer)
		{
		}

		public MinHeap(int capacity, IComparer<T> comparer)
		{
			arr = new T[capacity];
			lastItemIndex = -1;
			this.comparer = comparer;
		}

		public void Add(T item)
		{
			if (lastItemIndex == arr.Length - 1)
			{
				Resize();
			}
			lastItemIndex++;
			arr[lastItemIndex] = item;
			MinHeapifyUp(lastItemIndex);
		}

		public T Remove()
		{
			if (lastItemIndex == -1)
			{
				throw new InvalidOperationException("The heap is empty");
			}
			T result = arr[0];
			arr[0] = arr[lastItemIndex];
			lastItemIndex--;
			MinHeapifyDown(0);
			return result;
		}

		public T Peek()
		{
			if (lastItemIndex == -1)
			{
				throw new InvalidOperationException("The heap is empty");
			}
			return arr[0];
		}

		public void Clear()
		{
			lastItemIndex = -1;
			arr = new T[4];
		}

		private void MinHeapifyUp(int index)
		{
			if (index != 0)
			{
				int num = (index - 1) / 2;
				if (comparer.Compare(arr[index], arr[num]) < 0)
				{
					T val = arr[index];
					arr[index] = arr[num];
					arr[num] = val;
					MinHeapifyUp(num);
				}
			}
		}

		private void MinHeapifyDown(int index)
		{
			int num = index * 2 + 1;
			int num2 = index * 2 + 2;
			int num3 = index;
			if (num <= lastItemIndex && comparer.Compare(arr[num], arr[num3]) < 0)
			{
				num3 = num;
			}
			if (num2 <= lastItemIndex && comparer.Compare(arr[num2], arr[num3]) < 0)
			{
				num3 = num2;
			}
			if (num3 != index)
			{
				T val = arr[index];
				arr[index] = arr[num3];
				arr[num3] = val;
				MinHeapifyDown(num3);
			}
		}

		private void Resize()
		{
			T[] array = new T[arr.Length * 2];
			for (int i = 0; i < arr.Length; i++)
			{
				array[i] = arr[i];
			}
			arr = array;
		}
	}
}
