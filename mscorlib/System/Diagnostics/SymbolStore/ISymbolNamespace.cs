using System;
using System.Runtime.InteropServices;

namespace System.Diagnostics.SymbolStore
{
	// Token: 0x020003D3 RID: 979
	[ComVisible(true)]
	public interface ISymbolNamespace
	{
		// Token: 0x1700077C RID: 1916
		// (get) Token: 0x06003287 RID: 12935
		string Name { get; }

		// Token: 0x06003288 RID: 12936
		ISymbolNamespace[] GetNamespaces();

		// Token: 0x06003289 RID: 12937
		ISymbolVariable[] GetVariables();
	}
}
