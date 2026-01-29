using System;

namespace System.Runtime.InteropServices.ComTypes
{
	// Token: 0x02000A17 RID: 2583
	[__DynamicallyInvokable]
	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	public struct ELEMDESC
	{
		// Token: 0x04002CFA RID: 11514
		[__DynamicallyInvokable]
		public TYPEDESC tdesc;

		// Token: 0x04002CFB RID: 11515
		[__DynamicallyInvokable]
		public ELEMDESC.DESCUNION desc;

		// Token: 0x02000C72 RID: 3186
		[__DynamicallyInvokable]
		[StructLayout(LayoutKind.Explicit, CharSet = CharSet.Unicode)]
		public struct DESCUNION
		{
			// Token: 0x04003796 RID: 14230
			[__DynamicallyInvokable]
			[FieldOffset(0)]
			public IDLDESC idldesc;

			// Token: 0x04003797 RID: 14231
			[__DynamicallyInvokable]
			[FieldOffset(0)]
			public PARAMDESC paramdesc;
		}
	}
}
