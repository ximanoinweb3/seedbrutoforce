using System;
using System.Runtime.InteropServices;

namespace System.Diagnostics.SymbolStore
{
	// Token: 0x020003D4 RID: 980
	[ComVisible(true)]
	public interface ISymbolReader
	{
		// Token: 0x0600328A RID: 12938
		ISymbolDocument GetDocument(string url, Guid language, Guid languageVendor, Guid documentType);

		// Token: 0x0600328B RID: 12939
		ISymbolDocument[] GetDocuments();

		// Token: 0x1700077D RID: 1917
		// (get) Token: 0x0600328C RID: 12940
		SymbolToken UserEntryPoint { get; }

		// Token: 0x0600328D RID: 12941
		ISymbolMethod GetMethod(SymbolToken method);

		// Token: 0x0600328E RID: 12942
		ISymbolMethod GetMethod(SymbolToken method, int version);

		// Token: 0x0600328F RID: 12943
		ISymbolVariable[] GetVariables(SymbolToken parent);

		// Token: 0x06003290 RID: 12944
		ISymbolVariable[] GetGlobalVariables();

		// Token: 0x06003291 RID: 12945
		ISymbolMethod GetMethodFromDocumentPosition(ISymbolDocument document, int line, int column);

		// Token: 0x06003292 RID: 12946
		byte[] GetSymAttribute(SymbolToken parent, string name);

		// Token: 0x06003293 RID: 12947
		ISymbolNamespace[] GetNamespaces();
	}
}
