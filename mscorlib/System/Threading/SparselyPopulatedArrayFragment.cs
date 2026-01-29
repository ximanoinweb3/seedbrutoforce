using System;

namespace System.Threading
{
	// Token: 0x0200051D RID: 1309
	internal class SparselyPopulatedArrayFragment<T> where T : class
	{
		// Token: 0x06003E4A RID: 15946 RVA: 0x000E78AA File Offset: 0x000E5AAA
		internal SparselyPopulatedArrayFragment(int size) : this(size, null)
		{
		}

		// Token: 0x06003E4B RID: 15947 RVA: 0x000E78B4 File Offset: 0x000E5AB4
		internal SparselyPopulatedArrayFragment(int size, SparselyPopulatedArrayFragment<T> prev)
		{
			this.m_elements = new !0[size];
			this.m_freeCount = size;
			this.m_prev = prev;
		}

		// Token: 0x1700094D RID: 2381
		internal T this[int index]
		{
			get
			{
				return Volatile.Read<T>(ref this.m_elements[index]);
			}
		}

		// Token: 0x1700094E RID: 2382
		// (get) Token: 0x06003E4D RID: 15949 RVA: 0x000E78ED File Offset: 0x000E5AED
		internal int Length
		{
			get
			{
				return this.m_elements.Length;
			}
		}

		// Token: 0x1700094F RID: 2383
		// (get) Token: 0x06003E4E RID: 15950 RVA: 0x000E78F7 File Offset: 0x000E5AF7
		internal SparselyPopulatedArrayFragment<T> Prev
		{
			get
			{
				return this.m_prev;
			}
		}

		// Token: 0x06003E4F RID: 15951 RVA: 0x000E7904 File Offset: 0x000E5B04
		internal T SafeAtomicRemove(int index, T expectedElement)
		{
			T t = Interlocked.CompareExchange<T>(ref this.m_elements[index], default(!0), expectedElement);
			if (t != null)
			{
				this.m_freeCount++;
			}
			return t;
		}

		// Token: 0x040019FD RID: 6653
		internal readonly T[] m_elements;

		// Token: 0x040019FE RID: 6654
		internal volatile int m_freeCount;

		// Token: 0x040019FF RID: 6655
		internal volatile SparselyPopulatedArrayFragment<T> m_next;

		// Token: 0x04001A00 RID: 6656
		internal volatile SparselyPopulatedArrayFragment<T> m_prev;
	}
}
