using System;
using System.Runtime.InteropServices;
using System.Security;

namespace System.Threading
{
	// Token: 0x020004CF RID: 1231
	[SecurityCritical]
	internal class IUnknownSafeHandle : SafeHandle
	{
		// Token: 0x06003B1C RID: 15132 RVA: 0x000DF552 File Offset: 0x000DD752
		public IUnknownSafeHandle() : base(IntPtr.Zero, true)
		{
		}

		// Token: 0x17000902 RID: 2306
		// (get) Token: 0x06003B1D RID: 15133 RVA: 0x000DF560 File Offset: 0x000DD760
		public override bool IsInvalid
		{
			[SecurityCritical]
			get
			{
				return this.handle == IntPtr.Zero;
			}
		}

		// Token: 0x06003B1E RID: 15134 RVA: 0x000DF572 File Offset: 0x000DD772
		[SecurityCritical]
		protected override bool ReleaseHandle()
		{
			HostExecutionContextManager.ReleaseHostSecurityContext(this.handle);
			return true;
		}

		// Token: 0x06003B1F RID: 15135 RVA: 0x000DF584 File Offset: 0x000DD784
		internal object Clone()
		{
			IUnknownSafeHandle unknownSafeHandle = new IUnknownSafeHandle();
			if (!this.IsInvalid)
			{
				HostExecutionContextManager.CloneHostSecurityContext(this, unknownSafeHandle);
			}
			return unknownSafeHandle;
		}
	}
}
