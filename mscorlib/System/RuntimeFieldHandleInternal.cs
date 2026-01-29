using System;
using System.Security;

namespace System
{
	// Token: 0x02000135 RID: 309
	internal struct RuntimeFieldHandleInternal
	{
		// Token: 0x170001F5 RID: 501
		// (get) Token: 0x0600127F RID: 4735 RVA: 0x000377F0 File Offset: 0x000359F0
		internal static RuntimeFieldHandleInternal EmptyHandle
		{
			get
			{
				return default(RuntimeFieldHandleInternal);
			}
		}

		// Token: 0x06001280 RID: 4736 RVA: 0x00037806 File Offset: 0x00035A06
		internal bool IsNullHandle()
		{
			return this.m_handle.IsNull();
		}

		// Token: 0x170001F6 RID: 502
		// (get) Token: 0x06001281 RID: 4737 RVA: 0x00037813 File Offset: 0x00035A13
		internal IntPtr Value
		{
			[SecurityCritical]
			get
			{
				return this.m_handle;
			}
		}

		// Token: 0x06001282 RID: 4738 RVA: 0x0003781B File Offset: 0x00035A1B
		[SecurityCritical]
		internal RuntimeFieldHandleInternal(IntPtr value)
		{
			this.m_handle = value;
		}

		// Token: 0x0400066C RID: 1644
		internal IntPtr m_handle;
	}
}
