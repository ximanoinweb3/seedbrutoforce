using System;
using System.Runtime.InteropServices;

namespace System.Collections
{
	// Token: 0x02000461 RID: 1121
	[ComVisible(true)]
	[Serializable]
	public abstract class ReadOnlyCollectionBase : ICollection, IEnumerable
	{
		// Token: 0x1700081F RID: 2079
		// (get) Token: 0x0600368B RID: 13963 RVA: 0x000D11FF File Offset: 0x000CF3FF
		protected ArrayList InnerList
		{
			get
			{
				if (this.list == null)
				{
					this.list = new ArrayList();
				}
				return this.list;
			}
		}

		// Token: 0x17000820 RID: 2080
		// (get) Token: 0x0600368C RID: 13964 RVA: 0x000D121A File Offset: 0x000CF41A
		public virtual int Count
		{
			get
			{
				return this.InnerList.Count;
			}
		}

		// Token: 0x17000821 RID: 2081
		// (get) Token: 0x0600368D RID: 13965 RVA: 0x000D1227 File Offset: 0x000CF427
		bool ICollection.IsSynchronized
		{
			get
			{
				return this.InnerList.IsSynchronized;
			}
		}

		// Token: 0x17000822 RID: 2082
		// (get) Token: 0x0600368E RID: 13966 RVA: 0x000D1234 File Offset: 0x000CF434
		object ICollection.SyncRoot
		{
			get
			{
				return this.InnerList.SyncRoot;
			}
		}

		// Token: 0x0600368F RID: 13967 RVA: 0x000D1241 File Offset: 0x000CF441
		void ICollection.CopyTo(Array array, int index)
		{
			this.InnerList.CopyTo(array, index);
		}

		// Token: 0x06003690 RID: 13968 RVA: 0x000D1250 File Offset: 0x000CF450
		public virtual IEnumerator GetEnumerator()
		{
			return this.InnerList.GetEnumerator();
		}

		// Token: 0x040017FF RID: 6143
		private ArrayList list;
	}
}
