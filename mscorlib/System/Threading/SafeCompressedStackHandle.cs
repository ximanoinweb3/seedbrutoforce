using System;
using System.Runtime.InteropServices;
using System.Security;

namespace System.Threading
{
	// Token: 0x020004C3 RID: 1219
	[SecurityCritical]
	internal class SafeCompressedStackHandle : SafeHandle
	{
		// Token: 0x06003A82 RID: 14978 RVA: 0x000DDE69 File Offset: 0x000DC069
		public SafeCompressedStackHandle() : base(IntPtr.Zero, true)
		{
		}

		// Token: 0x170008F1 RID: 2289
		// (get) Token: 0x06003A83 RID: 14979 RVA: 0x000DDE77 File Offset: 0x000DC077
		public override bool IsInvalid
		{
			[SecurityCritical]
			get
			{
				return this.handle == IntPtr.Zero;
			}
		}

		// Token: 0x06003A84 RID: 14980 RVA: 0x000DDE89 File Offset: 0x000DC089
		[SecurityCritical]
		protected override bool ReleaseHandle()
		{
			CompressedStack.DestroyDelayedCompressedStack(this.handle);
			this.handle = IntPtr.Zero;
			return true;
		}
	}
}
