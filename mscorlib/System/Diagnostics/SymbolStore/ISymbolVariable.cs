using System;
using System.Runtime.InteropServices;

namespace System.Diagnostics.SymbolStore
{
	// Token: 0x020003D6 RID: 982
	[ComVisible(true)]
	public interface ISymbolVariable
	{
		// Token: 0x17000782 RID: 1922
		// (get) Token: 0x0600329B RID: 12955
		string Name { get; }

		// Token: 0x17000783 RID: 1923
		// (get) Token: 0x0600329C RID: 12956
		object Attributes { get; }

		// Token: 0x0600329D RID: 12957
		byte[] GetSignature();

		// Token: 0x17000784 RID: 1924
		// (get) Token: 0x0600329E RID: 12958
		SymAddressKind AddressKind { get; }

		// Token: 0x17000785 RID: 1925
		// (get) Token: 0x0600329F RID: 12959
		int AddressField1 { get; }

		// Token: 0x17000786 RID: 1926
		// (get) Token: 0x060032A0 RID: 12960
		int AddressField2 { get; }

		// Token: 0x17000787 RID: 1927
		// (get) Token: 0x060032A1 RID: 12961
		int AddressField3 { get; }

		// Token: 0x17000788 RID: 1928
		// (get) Token: 0x060032A2 RID: 12962
		int StartOffset { get; }

		// Token: 0x17000789 RID: 1929
		// (get) Token: 0x060032A3 RID: 12963
		int EndOffset { get; }
	}
}
