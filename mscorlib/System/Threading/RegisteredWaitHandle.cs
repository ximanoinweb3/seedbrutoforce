using System;
using System.Runtime.InteropServices;
using System.Security;

namespace System.Threading
{
	// Token: 0x020004F1 RID: 1265
	[ComVisible(true)]
	public sealed class RegisteredWaitHandle : MarshalByRefObject
	{
		// Token: 0x06003CAE RID: 15534 RVA: 0x000E2A28 File Offset: 0x000E0C28
		internal RegisteredWaitHandle()
		{
			this.internalRegisteredWait = new RegisteredWaitHandleSafe();
		}

		// Token: 0x06003CAF RID: 15535 RVA: 0x000E2A3B File Offset: 0x000E0C3B
		internal void SetHandle(IntPtr handle)
		{
			this.internalRegisteredWait.SetHandle(handle);
		}

		// Token: 0x06003CB0 RID: 15536 RVA: 0x000E2A49 File Offset: 0x000E0C49
		[SecurityCritical]
		internal void SetWaitObject(WaitHandle waitObject)
		{
			this.internalRegisteredWait.SetWaitObject(waitObject);
		}

		// Token: 0x06003CB1 RID: 15537 RVA: 0x000E2A57 File Offset: 0x000E0C57
		[SecuritySafeCritical]
		[ComVisible(true)]
		public bool Unregister(WaitHandle waitObject)
		{
			return this.internalRegisteredWait.Unregister(waitObject);
		}

		// Token: 0x04001958 RID: 6488
		private RegisteredWaitHandleSafe internalRegisteredWait;
	}
}
