using System;
using System.Collections.ObjectModel;

namespace System.Runtime.InteropServices.WindowsRuntime
{
	// Token: 0x020009CC RID: 2508
	[ComVisible(false)]
	public class DesignerNamespaceResolveEventArgs : EventArgs
	{
		// Token: 0x17001145 RID: 4421
		// (get) Token: 0x060063C0 RID: 25536 RVA: 0x001531C1 File Offset: 0x001513C1
		public string NamespaceName
		{
			get
			{
				return this._NamespaceName;
			}
		}

		// Token: 0x17001146 RID: 4422
		// (get) Token: 0x060063C1 RID: 25537 RVA: 0x001531C9 File Offset: 0x001513C9
		public Collection<string> ResolvedAssemblyFiles
		{
			get
			{
				return this._ResolvedAssemblyFiles;
			}
		}

		// Token: 0x060063C2 RID: 25538 RVA: 0x001531D1 File Offset: 0x001513D1
		public DesignerNamespaceResolveEventArgs(string namespaceName)
		{
			this._NamespaceName = namespaceName;
			this._ResolvedAssemblyFiles = new Collection<string>();
		}

		// Token: 0x04002C74 RID: 11380
		private string _NamespaceName;

		// Token: 0x04002C75 RID: 11381
		private Collection<string> _ResolvedAssemblyFiles;
	}
}
