using System;
using System.Runtime.InteropServices;
using System.Runtime.Remoting.Activation;
using System.Security;

namespace System.Runtime.Remoting.Contexts
{
	// Token: 0x020007E1 RID: 2017
	[ComVisible(true)]
	public interface IContextPropertyActivator
	{
		// Token: 0x0600579B RID: 22427
		[SecurityCritical]
		bool IsOKToActivate(IConstructionCallMessage msg);

		// Token: 0x0600579C RID: 22428
		[SecurityCritical]
		void CollectFromClientContext(IConstructionCallMessage msg);

		// Token: 0x0600579D RID: 22429
		[SecurityCritical]
		bool DeliverClientContextToServerContext(IConstructionCallMessage msg);

		// Token: 0x0600579E RID: 22430
		[SecurityCritical]
		void CollectFromServerContext(IConstructionReturnMessage msg);

		// Token: 0x0600579F RID: 22431
		[SecurityCritical]
		bool DeliverServerContextToClientContext(IConstructionReturnMessage msg);
	}
}
