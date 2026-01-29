using System;
using System.Security;

namespace System
{
	// Token: 0x02000131 RID: 305
	internal struct RuntimeMethodHandleInternal
	{
		// Token: 0x170001EF RID: 495
		// (get) Token: 0x0600122F RID: 4655 RVA: 0x0003737C File Offset: 0x0003557C
		internal static RuntimeMethodHandleInternal EmptyHandle
		{
			get
			{
				return default(RuntimeMethodHandleInternal);
			}
		}

		// Token: 0x06001230 RID: 4656 RVA: 0x00037392 File Offset: 0x00035592
		internal bool IsNullHandle()
		{
			return this.m_handle.IsNull();
		}

		// Token: 0x170001F0 RID: 496
		// (get) Token: 0x06001231 RID: 4657 RVA: 0x0003739F File Offset: 0x0003559F
		internal IntPtr Value
		{
			[SecurityCritical]
			get
			{
				return this.m_handle;
			}
		}

		// Token: 0x06001232 RID: 4658 RVA: 0x000373A7 File Offset: 0x000355A7
		[SecurityCritical]
		internal RuntimeMethodHandleInternal(IntPtr value)
		{
			this.m_handle = value;
		}

		// Token: 0x04000660 RID: 1632
		internal IntPtr m_handle;
	}
}
