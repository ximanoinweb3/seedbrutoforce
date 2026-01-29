using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Runtime.Remoting.Messaging;
using System.Security;

namespace System.Runtime.Remoting.Channels
{
	// Token: 0x02000801 RID: 2049
	[ComVisible(true)]
	public interface IClientResponseChannelSinkStack
	{
		// Token: 0x06005879 RID: 22649
		[SecurityCritical]
		void AsyncProcessResponse(ITransportHeaders headers, Stream stream);

		// Token: 0x0600587A RID: 22650
		[SecurityCritical]
		void DispatchReplyMessage(IMessage msg);

		// Token: 0x0600587B RID: 22651
		[SecurityCritical]
		void DispatchException(Exception e);
	}
}
