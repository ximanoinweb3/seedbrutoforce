using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x0200091D RID: 2333
	[ComVisible(true)]
	public struct HandleRef
	{
		// Token: 0x06005F7D RID: 24445 RVA: 0x00147FA1 File Offset: 0x001461A1
		public HandleRef(object wrapper, IntPtr handle)
		{
			this.m_wrapper = wrapper;
			this.m_handle = handle;
		}

		// Token: 0x170010E4 RID: 4324
		// (get) Token: 0x06005F7E RID: 24446 RVA: 0x00147FB1 File Offset: 0x001461B1
		public object Wrapper
		{
			get
			{
				return this.m_wrapper;
			}
		}

		// Token: 0x170010E5 RID: 4325
		// (get) Token: 0x06005F7F RID: 24447 RVA: 0x00147FB9 File Offset: 0x001461B9
		public IntPtr Handle
		{
			get
			{
				return this.m_handle;
			}
		}

		// Token: 0x06005F80 RID: 24448 RVA: 0x00147FC1 File Offset: 0x001461C1
		public static explicit operator IntPtr(HandleRef value)
		{
			return value.m_handle;
		}

		// Token: 0x06005F81 RID: 24449 RVA: 0x00147FC9 File Offset: 0x001461C9
		public static IntPtr ToIntPtr(HandleRef value)
		{
			return value.m_handle;
		}

		// Token: 0x04002A97 RID: 10903
		internal object m_wrapper;

		// Token: 0x04002A98 RID: 10904
		internal IntPtr m_handle;
	}
}
