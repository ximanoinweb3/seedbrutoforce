using System;
using System.Runtime.ConstrainedExecution;

namespace System.StubHelpers
{
	// Token: 0x02000566 RID: 1382
	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.MayFail)]
	internal static class WSTRBufferMarshaler
	{
		// Token: 0x060041AD RID: 16813 RVA: 0x000F4C44 File Offset: 0x000F2E44
		internal static IntPtr ConvertToNative(string strManaged)
		{
			return IntPtr.Zero;
		}

		// Token: 0x060041AE RID: 16814 RVA: 0x000F4C4B File Offset: 0x000F2E4B
		internal static string ConvertToManaged(IntPtr bstr)
		{
			return null;
		}

		// Token: 0x060041AF RID: 16815 RVA: 0x000F4C4E File Offset: 0x000F2E4E
		internal static void ClearNative(IntPtr pNative)
		{
		}
	}
}
