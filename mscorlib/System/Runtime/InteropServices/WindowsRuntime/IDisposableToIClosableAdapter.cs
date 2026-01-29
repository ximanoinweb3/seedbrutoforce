using System;
using System.Runtime.CompilerServices;
using System.Security;

namespace System.Runtime.InteropServices.WindowsRuntime
{
	// Token: 0x020009CE RID: 2510
	internal sealed class IDisposableToIClosableAdapter
	{
		// Token: 0x060063C4 RID: 25540 RVA: 0x001531EB File Offset: 0x001513EB
		private IDisposableToIClosableAdapter()
		{
		}

		// Token: 0x060063C5 RID: 25541 RVA: 0x001531F4 File Offset: 0x001513F4
		[SecurityCritical]
		public void Close()
		{
			IDisposable disposable = JitHelpers.UnsafeCast<IDisposable>(this);
			disposable.Dispose();
		}
	}
}
