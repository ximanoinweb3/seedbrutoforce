using System;
using System.Runtime.InteropServices;

namespace System.Diagnostics.SymbolStore
{
	// Token: 0x020003D1 RID: 977
	[ComVisible(true)]
	public interface ISymbolDocumentWriter
	{
		// Token: 0x0600327B RID: 12923
		void SetSource(byte[] source);

		// Token: 0x0600327C RID: 12924
		void SetCheckSum(Guid algorithmId, byte[] checkSum);
	}
}
