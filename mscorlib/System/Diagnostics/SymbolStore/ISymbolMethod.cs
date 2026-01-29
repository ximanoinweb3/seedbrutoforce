using System;
using System.Runtime.InteropServices;

namespace System.Diagnostics.SymbolStore
{
	// Token: 0x020003D2 RID: 978
	[ComVisible(true)]
	public interface ISymbolMethod
	{
		// Token: 0x17000779 RID: 1913
		// (get) Token: 0x0600327D RID: 12925
		SymbolToken Token { get; }

		// Token: 0x1700077A RID: 1914
		// (get) Token: 0x0600327E RID: 12926
		int SequencePointCount { get; }

		// Token: 0x0600327F RID: 12927
		void GetSequencePoints(int[] offsets, ISymbolDocument[] documents, int[] lines, int[] columns, int[] endLines, int[] endColumns);

		// Token: 0x1700077B RID: 1915
		// (get) Token: 0x06003280 RID: 12928
		ISymbolScope RootScope { get; }

		// Token: 0x06003281 RID: 12929
		ISymbolScope GetScope(int offset);

		// Token: 0x06003282 RID: 12930
		int GetOffset(ISymbolDocument document, int line, int column);

		// Token: 0x06003283 RID: 12931
		int[] GetRanges(ISymbolDocument document, int line, int column);

		// Token: 0x06003284 RID: 12932
		ISymbolVariable[] GetParameters();

		// Token: 0x06003285 RID: 12933
		ISymbolNamespace GetNamespace();

		// Token: 0x06003286 RID: 12934
		bool GetSourceStartEnd(ISymbolDocument[] docs, int[] lines, int[] columns);
	}
}
