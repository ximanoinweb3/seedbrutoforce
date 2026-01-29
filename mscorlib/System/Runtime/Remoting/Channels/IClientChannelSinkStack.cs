using System;
using System.Runtime.InteropServices;
using System.Security;

namespace System.Runtime.Remoting.Channels
{
	// Token: 0x02000800 RID: 2048
	[ComVisible(true)]
	public interface IClientChannelSinkStack : IClientResponseChannelSinkStack
	{
		// Token: 0x06005877 RID: 22647
		[SecurityCritical]
		void Push(IClientChannelSink sink, object state);

		// Token: 0x06005878 RID: 22648
		[SecurityCritical]
		object Pop(IClientChannelSink sink);
	}
}
