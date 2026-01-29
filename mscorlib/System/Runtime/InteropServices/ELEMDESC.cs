using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x0200096E RID: 2414
	[Obsolete("Use System.Runtime.InteropServices.ComTypes.ELEMDESC instead. http://go.microsoft.com/fwlink/?linkid=14202", false)]
	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	public struct ELEMDESC
	{
		// Token: 0x04002B96 RID: 11158
		public TYPEDESC tdesc;

		// Token: 0x04002B97 RID: 11159
		public ELEMDESC.DESCUNION desc;

		// Token: 0x02000C62 RID: 3170
		[ComVisible(false)]
		[StructLayout(LayoutKind.Explicit, CharSet = CharSet.Unicode)]
		public struct DESCUNION
		{
			// Token: 0x04003763 RID: 14179
			[FieldOffset(0)]
			public IDLDESC idldesc;

			// Token: 0x04003764 RID: 14180
			[FieldOffset(0)]
			public PARAMDESC paramdesc;
		}
	}
}
