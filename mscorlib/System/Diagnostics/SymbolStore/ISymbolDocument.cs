using System;
using System.Runtime.InteropServices;

namespace System.Diagnostics.SymbolStore
{
	// Token: 0x020003D0 RID: 976
	[ComVisible(true)]
	public interface ISymbolDocument
	{
		// Token: 0x17000772 RID: 1906
		// (get) Token: 0x06003271 RID: 12913
		string URL { get; }

		// Token: 0x17000773 RID: 1907
		// (get) Token: 0x06003272 RID: 12914
		Guid DocumentType { get; }

		// Token: 0x17000774 RID: 1908
		// (get) Token: 0x06003273 RID: 12915
		Guid Language { get; }

		// Token: 0x17000775 RID: 1909
		// (get) Token: 0x06003274 RID: 12916
		Guid LanguageVendor { get; }

		// Token: 0x17000776 RID: 1910
		// (get) Token: 0x06003275 RID: 12917
		Guid CheckSumAlgorithmId { get; }

		// Token: 0x06003276 RID: 12918
		byte[] GetCheckSum();

		// Token: 0x06003277 RID: 12919
		int FindClosestLine(int line);

		// Token: 0x17000777 RID: 1911
		// (get) Token: 0x06003278 RID: 12920
		bool HasEmbeddedSource { get; }

		// Token: 0x17000778 RID: 1912
		// (get) Token: 0x06003279 RID: 12921
		int SourceLength { get; }

		// Token: 0x0600327A RID: 12922
		byte[] GetSourceRange(int startLine, int startColumn, int endLine, int endColumn);
	}
}
