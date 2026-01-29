using System;
using System.Diagnostics;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x02000752 RID: 1874
	internal static class BinaryUtil
	{
		// Token: 0x06005296 RID: 21142 RVA: 0x00122359 File Offset: 0x00120559
		[Conditional("_LOGGING")]
		public static void NVTraceI(string name, string value)
		{
			BCLDebug.CheckEnabled("BINARY");
		}

		// Token: 0x06005297 RID: 21143 RVA: 0x00122366 File Offset: 0x00120566
		[Conditional("_LOGGING")]
		public static void NVTraceI(string name, object value)
		{
			BCLDebug.CheckEnabled("BINARY");
		}
	}
}
