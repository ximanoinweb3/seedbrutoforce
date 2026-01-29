using System;
using System.Runtime.InteropServices;
using System.Security;

namespace System.Runtime.Remoting.Messaging
{
	// Token: 0x0200082B RID: 2091
	[ComVisible(true)]
	public interface IMessageCtrl
	{
		// Token: 0x06005955 RID: 22869
		[SecurityCritical]
		void Cancel(int msToCancel);
	}
}
