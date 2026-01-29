using System;
using System.Security;

namespace System.Threading
{
	// Token: 0x020004F5 RID: 1269
	internal interface IThreadPoolWorkItem
	{
		// Token: 0x06003CBB RID: 15547
		[SecurityCritical]
		void ExecuteWorkItem();

		// Token: 0x06003CBC RID: 15548
		[SecurityCritical]
		void MarkAborted(ThreadAbortException tae);
	}
}
