using System;

namespace System.Threading
{
	// Token: 0x020004E8 RID: 1256
	internal struct ThreadHandle
	{
		// Token: 0x06003BF9 RID: 15353 RVA: 0x000E17A8 File Offset: 0x000DF9A8
		internal ThreadHandle(IntPtr pThread)
		{
			this.m_ptr = pThread;
		}

		// Token: 0x0400192C RID: 6444
		private IntPtr m_ptr;
	}
}
