using System;
using System.Runtime.InteropServices;

namespace System.Runtime.Remoting
{
	// Token: 0x02000793 RID: 1939
	[ComVisible(true)]
	public class TypeEntry
	{
		// Token: 0x060054C5 RID: 21701 RVA: 0x0012C4EC File Offset: 0x0012A6EC
		protected TypeEntry()
		{
		}

		// Token: 0x17000E12 RID: 3602
		// (get) Token: 0x060054C6 RID: 21702 RVA: 0x0012C4F4 File Offset: 0x0012A6F4
		// (set) Token: 0x060054C7 RID: 21703 RVA: 0x0012C4FC File Offset: 0x0012A6FC
		public string TypeName
		{
			get
			{
				return this._typeName;
			}
			set
			{
				this._typeName = value;
			}
		}

		// Token: 0x17000E13 RID: 3603
		// (get) Token: 0x060054C8 RID: 21704 RVA: 0x0012C505 File Offset: 0x0012A705
		// (set) Token: 0x060054C9 RID: 21705 RVA: 0x0012C50D File Offset: 0x0012A70D
		public string AssemblyName
		{
			get
			{
				return this._assemblyName;
			}
			set
			{
				this._assemblyName = value;
			}
		}

		// Token: 0x060054CA RID: 21706 RVA: 0x0012C516 File Offset: 0x0012A716
		internal void CacheRemoteAppEntry(RemoteAppEntry entry)
		{
			this._cachedRemoteAppEntry = entry;
		}

		// Token: 0x060054CB RID: 21707 RVA: 0x0012C51F File Offset: 0x0012A71F
		internal RemoteAppEntry GetRemoteAppEntry()
		{
			return this._cachedRemoteAppEntry;
		}

		// Token: 0x040026C2 RID: 9922
		private string _typeName;

		// Token: 0x040026C3 RID: 9923
		private string _assemblyName;

		// Token: 0x040026C4 RID: 9924
		private RemoteAppEntry _cachedRemoteAppEntry;
	}
}
