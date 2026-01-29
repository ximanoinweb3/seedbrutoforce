using System;
using System.Runtime.InteropServices;
using System.Security;

namespace System.Runtime.Remoting.Services
{
	// Token: 0x020007D9 RID: 2009
	[ComVisible(true)]
	public interface ITrackingHandler
	{
		// Token: 0x0600574A RID: 22346
		[SecurityCritical]
		void MarshaledObject(object obj, ObjRef or);

		// Token: 0x0600574B RID: 22347
		[SecurityCritical]
		void UnmarshaledObject(object obj, ObjRef or);

		// Token: 0x0600574C RID: 22348
		[SecurityCritical]
		void DisconnectedObject(object obj);
	}
}
