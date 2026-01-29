using System;
using System.Runtime.CompilerServices;
using System.Security;

namespace System.Runtime.InteropServices.WindowsRuntime
{
	// Token: 0x020009CF RID: 2511
	[SecurityCritical]
	internal sealed class IClosableToIDisposableAdapter
	{
		// Token: 0x060063C6 RID: 25542 RVA: 0x0015320E File Offset: 0x0015140E
		private IClosableToIDisposableAdapter()
		{
		}

		// Token: 0x060063C7 RID: 25543 RVA: 0x00153218 File Offset: 0x00151418
		[SecurityCritical]
		private void Dispose()
		{
			IClosable closable = JitHelpers.UnsafeCast<IClosable>(this);
			closable.Close();
		}
	}
}
