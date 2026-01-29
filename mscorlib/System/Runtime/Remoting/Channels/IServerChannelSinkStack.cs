using System;
using System.Runtime.InteropServices;
using System.Security;

namespace System.Runtime.Remoting.Channels
{
	// Token: 0x02000803 RID: 2051
	[ComVisible(true)]
	public interface IServerChannelSinkStack : IServerResponseChannelSinkStack
	{
		// Token: 0x06005883 RID: 22659
		[SecurityCritical]
		void Push(IServerChannelSink sink, object state);

		// Token: 0x06005884 RID: 22660
		[SecurityCritical]
		object Pop(IServerChannelSink sink);

		// Token: 0x06005885 RID: 22661
		[SecurityCritical]
		void Store(IServerChannelSink sink, object state);

		// Token: 0x06005886 RID: 22662
		[SecurityCritical]
		void StoreAndDispatch(IServerChannelSink sink, object state);

		// Token: 0x06005887 RID: 22663
		[SecurityCritical]
		void ServerCallback(IAsyncResult ar);
	}
}
