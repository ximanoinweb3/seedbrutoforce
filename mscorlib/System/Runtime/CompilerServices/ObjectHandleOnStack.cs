using System;

namespace System.Runtime.CompilerServices
{
	// Token: 0x020008A7 RID: 2215
	internal struct ObjectHandleOnStack
	{
		// Token: 0x06005C9C RID: 23708 RVA: 0x00144E3E File Offset: 0x0014303E
		internal ObjectHandleOnStack(IntPtr pObject)
		{
			this.m_ptr = pObject;
		}

		// Token: 0x0400297A RID: 10618
		private IntPtr m_ptr;
	}
}
