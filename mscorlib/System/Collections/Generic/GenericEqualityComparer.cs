using System;

namespace System.Collections.Generic
{
	// Token: 0x02000494 RID: 1172
	[Serializable]
	internal class GenericEqualityComparer<T> : EqualityComparer<!0> where T : IEquatable<!0>
	{
		// Token: 0x06003951 RID: 14673 RVA: 0x000DA5E0 File Offset: 0x000D87E0
		public override bool Equals(T x, T y)
		{
			if (x != null)
			{
				return y != null && x.Equals(y);
			}
			return y == null;
		}

		// Token: 0x06003952 RID: 14674 RVA: 0x000DA60E File Offset: 0x000D880E
		public override int GetHashCode(T obj)
		{
			if (obj == null)
			{
				return 0;
			}
			return obj.GetHashCode();
		}

		// Token: 0x06003953 RID: 14675 RVA: 0x000DA628 File Offset: 0x000D8828
		internal override int IndexOf(T[] array, T value, int startIndex, int count)
		{
			int num = startIndex + count;
			if (value == null)
			{
				for (int i = startIndex; i < num; i++)
				{
					if (array[i] == null)
					{
						return i;
					}
				}
			}
			else
			{
				for (int j = startIndex; j < num; j++)
				{
					if (array[j] != null && array[j].Equals(value))
					{
						return j;
					}
				}
			}
			return -1;
		}

		// Token: 0x06003954 RID: 14676 RVA: 0x000DA694 File Offset: 0x000D8894
		internal override int LastIndexOf(T[] array, T value, int startIndex, int count)
		{
			int num = startIndex - count + 1;
			if (value == null)
			{
				for (int i = startIndex; i >= num; i--)
				{
					if (array[i] == null)
					{
						return i;
					}
				}
			}
			else
			{
				for (int j = startIndex; j >= num; j--)
				{
					if (array[j] != null && array[j].Equals(value))
					{
						return j;
					}
				}
			}
			return -1;
		}

		// Token: 0x06003955 RID: 14677 RVA: 0x000DA704 File Offset: 0x000D8904
		public override bool Equals(object obj)
		{
			GenericEqualityComparer<T> genericEqualityComparer = obj as GenericEqualityComparer<!0>;
			return genericEqualityComparer != null;
		}

		// Token: 0x06003956 RID: 14678 RVA: 0x000DA71C File Offset: 0x000D891C
		public override int GetHashCode()
		{
			return base.GetType().Name.GetHashCode();
		}
	}
}
