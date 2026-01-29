using System;
using System.Collections;
using System.Security;

namespace System.Runtime.Remoting.Messaging
{
	// Token: 0x02000860 RID: 2144
	internal class IllogicalCallContext
	{
		// Token: 0x17000FD6 RID: 4054
		// (get) Token: 0x06005B91 RID: 23441 RVA: 0x00140780 File Offset: 0x0013E980
		private Hashtable Datastore
		{
			get
			{
				if (this.m_Datastore == null)
				{
					this.m_Datastore = new Hashtable();
				}
				return this.m_Datastore;
			}
		}

		// Token: 0x17000FD7 RID: 4055
		// (get) Token: 0x06005B92 RID: 23442 RVA: 0x0014079B File Offset: 0x0013E99B
		// (set) Token: 0x06005B93 RID: 23443 RVA: 0x001407A3 File Offset: 0x0013E9A3
		internal object HostContext
		{
			get
			{
				return this.m_HostContext;
			}
			set
			{
				this.m_HostContext = value;
			}
		}

		// Token: 0x17000FD8 RID: 4056
		// (get) Token: 0x06005B94 RID: 23444 RVA: 0x001407AC File Offset: 0x0013E9AC
		internal bool HasUserData
		{
			get
			{
				return this.m_Datastore != null && this.m_Datastore.Count > 0;
			}
		}

		// Token: 0x06005B95 RID: 23445 RVA: 0x001407C6 File Offset: 0x0013E9C6
		public void FreeNamedDataSlot(string name)
		{
			this.Datastore.Remove(name);
		}

		// Token: 0x06005B96 RID: 23446 RVA: 0x001407D4 File Offset: 0x0013E9D4
		public object GetData(string name)
		{
			return this.Datastore[name];
		}

		// Token: 0x06005B97 RID: 23447 RVA: 0x001407E2 File Offset: 0x0013E9E2
		public void SetData(string name, object data)
		{
			this.Datastore[name] = data;
		}

		// Token: 0x06005B98 RID: 23448 RVA: 0x001407F4 File Offset: 0x0013E9F4
		public IllogicalCallContext CreateCopy()
		{
			IllogicalCallContext illogicalCallContext = new IllogicalCallContext();
			illogicalCallContext.HostContext = this.HostContext;
			if (this.HasUserData)
			{
				IDictionaryEnumerator enumerator = this.m_Datastore.GetEnumerator();
				while (enumerator.MoveNext())
				{
					illogicalCallContext.Datastore[(string)enumerator.Key] = enumerator.Value;
				}
			}
			return illogicalCallContext;
		}

		// Token: 0x0400291C RID: 10524
		private Hashtable m_Datastore;

		// Token: 0x0400291D RID: 10525
		private object m_HostContext;

		// Token: 0x02000C44 RID: 3140
		internal struct Reader
		{
			// Token: 0x06006F86 RID: 28550 RVA: 0x0017FF98 File Offset: 0x0017E198
			public Reader(IllogicalCallContext ctx)
			{
				this.m_ctx = ctx;
			}

			// Token: 0x1700133B RID: 4923
			// (get) Token: 0x06006F87 RID: 28551 RVA: 0x0017FFA1 File Offset: 0x0017E1A1
			public bool IsNull
			{
				get
				{
					return this.m_ctx == null;
				}
			}

			// Token: 0x06006F88 RID: 28552 RVA: 0x0017FFAC File Offset: 0x0017E1AC
			[SecurityCritical]
			public object GetData(string name)
			{
				if (!this.IsNull)
				{
					return this.m_ctx.GetData(name);
				}
				return null;
			}

			// Token: 0x1700133C RID: 4924
			// (get) Token: 0x06006F89 RID: 28553 RVA: 0x0017FFC4 File Offset: 0x0017E1C4
			public object HostContext
			{
				get
				{
					if (!this.IsNull)
					{
						return this.m_ctx.HostContext;
					}
					return null;
				}
			}

			// Token: 0x04003717 RID: 14103
			private IllogicalCallContext m_ctx;
		}
	}
}
