using System;

namespace System.Threading
{
	// Token: 0x0200051C RID: 1308
	internal struct SparselyPopulatedArrayAddInfo<T> where T : class
	{
		// Token: 0x06003E47 RID: 15943 RVA: 0x000E788A File Offset: 0x000E5A8A
		internal SparselyPopulatedArrayAddInfo(SparselyPopulatedArrayFragment<T> source, int index)
		{
			this.m_source = source;
			this.m_index = index;
		}

		// Token: 0x1700094B RID: 2379
		// (get) Token: 0x06003E48 RID: 15944 RVA: 0x000E789A File Offset: 0x000E5A9A
		internal SparselyPopulatedArrayFragment<T> Source
		{
			get
			{
				return this.m_source;
			}
		}

		// Token: 0x1700094C RID: 2380
		// (get) Token: 0x06003E49 RID: 15945 RVA: 0x000E78A2 File Offset: 0x000E5AA2
		internal int Index
		{
			get
			{
				return this.m_index;
			}
		}

		// Token: 0x040019FB RID: 6651
		private SparselyPopulatedArrayFragment<T> m_source;

		// Token: 0x040019FC RID: 6652
		private int m_index;
	}
}
