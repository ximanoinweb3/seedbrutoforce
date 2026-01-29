using System;
using System.Security;

namespace System.Threading
{
	// Token: 0x020004DD RID: 1245
	internal interface IDeferredDisposable
	{
		// Token: 0x06003B9A RID: 15258
		[SecurityCritical]
		void OnFinalRelease(bool disposed);
	}
}
