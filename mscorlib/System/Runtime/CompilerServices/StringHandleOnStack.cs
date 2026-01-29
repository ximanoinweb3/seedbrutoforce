using System;

namespace System.Runtime.CompilerServices
{
	// Token: 0x020008A6 RID: 2214
	internal struct StringHandleOnStack
	{
		// Token: 0x06005C9B RID: 23707 RVA: 0x00144E35 File Offset: 0x00143035
		internal StringHandleOnStack(IntPtr pString)
		{
			this.m_ptr = pString;
		}

		// Token: 0x04002979 RID: 10617
		private IntPtr m_ptr;
	}
}
