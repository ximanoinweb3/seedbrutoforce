using System;
using System.Runtime.InteropServices;

namespace System.Diagnostics.SymbolStore
{
	// Token: 0x020003D5 RID: 981
	[ComVisible(true)]
	public interface ISymbolScope
	{
		// Token: 0x1700077E RID: 1918
		// (get) Token: 0x06003294 RID: 12948
		ISymbolMethod Method { get; }

		// Token: 0x1700077F RID: 1919
		// (get) Token: 0x06003295 RID: 12949
		ISymbolScope Parent { get; }

		// Token: 0x06003296 RID: 12950
		ISymbolScope[] GetChildren();

		// Token: 0x17000780 RID: 1920
		// (get) Token: 0x06003297 RID: 12951
		int StartOffset { get; }

		// Token: 0x17000781 RID: 1921
		// (get) Token: 0x06003298 RID: 12952
		int EndOffset { get; }

		// Token: 0x06003299 RID: 12953
		ISymbolVariable[] GetLocals();

		// Token: 0x0600329A RID: 12954
		ISymbolNamespace[] GetNamespaces();
	}
}
