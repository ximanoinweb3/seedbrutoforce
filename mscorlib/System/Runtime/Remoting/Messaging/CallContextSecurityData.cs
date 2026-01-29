using System;
using System.Security.Principal;

namespace System.Runtime.Remoting.Messaging
{
	// Token: 0x02000862 RID: 2146
	[Serializable]
	internal class CallContextSecurityData : ICloneable
	{
		// Token: 0x17000FE0 RID: 4064
		// (get) Token: 0x06005BB3 RID: 23475 RVA: 0x00140E67 File Offset: 0x0013F067
		// (set) Token: 0x06005BB4 RID: 23476 RVA: 0x00140E6F File Offset: 0x0013F06F
		internal IPrincipal Principal
		{
			get
			{
				return this._principal;
			}
			set
			{
				this._principal = value;
			}
		}

		// Token: 0x17000FE1 RID: 4065
		// (get) Token: 0x06005BB5 RID: 23477 RVA: 0x00140E78 File Offset: 0x0013F078
		internal bool HasInfo
		{
			get
			{
				return this._principal != null;
			}
		}

		// Token: 0x06005BB6 RID: 23478 RVA: 0x00140E84 File Offset: 0x0013F084
		public object Clone()
		{
			return new CallContextSecurityData
			{
				_principal = this._principal
			};
		}

		// Token: 0x04002927 RID: 10535
		private IPrincipal _principal;
	}
}
