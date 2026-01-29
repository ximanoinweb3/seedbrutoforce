using System;

namespace System.Collections.Generic
{
	// Token: 0x02000495 RID: 1173
	[Serializable]
	internal class NullableEqualityComparer<T> : EqualityComparer<!0?> where T : struct, IEquatable<!0>
	{
		// Token: 0x06003958 RID: 14680 RVA: 0x000DA736 File Offset: 0x000D8936
		public override bool Equals(T? x, T? y)
		{
			if (x != null)
			{
				return y != null && x.value.Equals(y.value);
			}
			return y == null;
		}

		// Token: 0x06003959 RID: 14681 RVA: 0x000DA771 File Offset: 0x000D8971
		public override int GetHashCode(T? obj)
		{
			return obj.GetHashCode();
		}

		// Token: 0x0600395A RID: 14682 RVA: 0x000DA780 File Offset: 0x000D8980
		internal override int IndexOf(T?[] array, T? value, int startIndex, int count)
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
					if (array[j] != null && array[j].value.Equals(value.value))
					{
						return j;
					}
				}
			}
			return -1;
		}

		// Token: 0x0600395B RID: 14683 RVA: 0x000DA7F8 File Offset: 0x000D89F8
		internal override int LastIndexOf(T?[] array, T? value, int startIndex, int count)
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
					if (array[j] != null && array[j].value.Equals(value.value))
					{
						return j;
					}
				}
			}
			return -1;
		}

		// Token: 0x0600395C RID: 14684 RVA: 0x000DA870 File Offset: 0x000D8A70
		public override bool Equals(object obj)
		{
			NullableEqualityComparer<T> nullableEqualityComparer = obj as NullableEqualityComparer<!0>;
			return nullableEqualityComparer != null;
		}

		// Token: 0x0600395D RID: 14685 RVA: 0x000DA888 File Offset: 0x000D8A88
		public override int GetHashCode()
		{
			return base.GetType().Name.GetHashCode();
		}
	}
}
