using System;
using System.Security;

namespace System.Threading
{
	// Token: 0x020004F4 RID: 1268
	internal static class _ThreadPoolWaitCallback
	{
		// Token: 0x06003CBA RID: 15546 RVA: 0x000E2A65 File Offset: 0x000E0C65
		[SecurityCritical]
		internal static bool PerformWaitCallback()
		{
			return ThreadPoolWorkQueue.Dispatch();
		}
	}
}
