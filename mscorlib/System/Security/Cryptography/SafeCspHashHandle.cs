using System;
using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;

namespace System.Security.Cryptography
{
	// Token: 0x0200023E RID: 574
	[SecurityCritical]
	internal sealed class SafeCspHashHandle : SafeHandleZeroOrMinusOneIsInvalid
	{
		// Token: 0x0600209F RID: 8351 RVA: 0x000727FF File Offset: 0x000709FF
		private SafeCspHashHandle() : base(true)
		{
		}

		// Token: 0x060020A0 RID: 8352
		[DllImport("advapi32")]
		[return: MarshalAs(UnmanagedType.Bool)]
		private static extern bool CryptDestroyHash(IntPtr hKey);

		// Token: 0x060020A1 RID: 8353 RVA: 0x00072808 File Offset: 0x00070A08
		[SecurityCritical]
		protected override bool ReleaseHandle()
		{
			return SafeCspHashHandle.CryptDestroyHash(this.handle);
		}
	}
}
