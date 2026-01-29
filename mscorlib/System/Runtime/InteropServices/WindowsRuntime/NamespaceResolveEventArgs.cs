using System;
using System.Collections.ObjectModel;
using System.Reflection;

namespace System.Runtime.InteropServices.WindowsRuntime
{
	// Token: 0x020009CB RID: 2507
	[ComVisible(false)]
	public class NamespaceResolveEventArgs : EventArgs
	{
		// Token: 0x17001142 RID: 4418
		// (get) Token: 0x060063BC RID: 25532 RVA: 0x00153188 File Offset: 0x00151388
		public string NamespaceName
		{
			get
			{
				return this._NamespaceName;
			}
		}

		// Token: 0x17001143 RID: 4419
		// (get) Token: 0x060063BD RID: 25533 RVA: 0x00153190 File Offset: 0x00151390
		public Assembly RequestingAssembly
		{
			get
			{
				return this._RequestingAssembly;
			}
		}

		// Token: 0x17001144 RID: 4420
		// (get) Token: 0x060063BE RID: 25534 RVA: 0x00153198 File Offset: 0x00151398
		public Collection<Assembly> ResolvedAssemblies
		{
			get
			{
				return this._ResolvedAssemblies;
			}
		}

		// Token: 0x060063BF RID: 25535 RVA: 0x001531A0 File Offset: 0x001513A0
		public NamespaceResolveEventArgs(string namespaceName, Assembly requestingAssembly)
		{
			this._NamespaceName = namespaceName;
			this._RequestingAssembly = requestingAssembly;
			this._ResolvedAssemblies = new Collection<Assembly>();
		}

		// Token: 0x04002C71 RID: 11377
		private string _NamespaceName;

		// Token: 0x04002C72 RID: 11378
		private Assembly _RequestingAssembly;

		// Token: 0x04002C73 RID: 11379
		private Collection<Assembly> _ResolvedAssemblies;
	}
}
