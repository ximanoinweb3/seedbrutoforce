using System;

namespace System
{
	// Token: 0x02000105 RID: 261
	internal sealed class LocalDataStoreHolder
	{
		// Token: 0x06000FCF RID: 4047 RVA: 0x000302D2 File Offset: 0x0002E4D2
		public LocalDataStoreHolder(LocalDataStore store)
		{
			this.m_Store = store;
		}

		// Token: 0x06000FD0 RID: 4048 RVA: 0x000302E4 File Offset: 0x0002E4E4
		protected override void Finalize()
		{
			try
			{
				LocalDataStore store = this.m_Store;
				if (store != null)
				{
					store.Dispose();
				}
			}
			finally
			{
				base.Finalize();
			}
		}

		// Token: 0x170001B3 RID: 435
		// (get) Token: 0x06000FD1 RID: 4049 RVA: 0x0003031C File Offset: 0x0002E51C
		public LocalDataStore Store
		{
			get
			{
				return this.m_Store;
			}
		}

		// Token: 0x040005AA RID: 1450
		private LocalDataStore m_Store;
	}
}
