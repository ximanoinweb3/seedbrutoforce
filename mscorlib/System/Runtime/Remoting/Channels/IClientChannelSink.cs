using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Runtime.Remoting.Messaging;
using System.Security;

namespace System.Runtime.Remoting.Channels
{
	// Token: 0x02000818 RID: 2072
	[ComVisible(true)]
	public interface IClientChannelSink : IChannelSinkBase
	{
		// Token: 0x060058F1 RID: 22769
		[SecurityCritical]
		void ProcessMessage(IMessage msg, ITransportHeaders requestHeaders, Stream requestStream, out ITransportHeaders responseHeaders, out Stream responseStream);

		// Token: 0x060058F2 RID: 22770
		[SecurityCritical]
		void AsyncProcessRequest(IClientChannelSinkStack sinkStack, IMessage msg, ITransportHeaders headers, Stream stream);

		// Token: 0x060058F3 RID: 22771
		[SecurityCritical]
		void AsyncProcessResponse(IClientResponseChannelSinkStack sinkStack, object state, ITransportHeaders headers, Stream stream);

		// Token: 0x060058F4 RID: 22772
		[SecurityCritical]
		Stream GetRequestStream(IMessage msg, ITransportHeaders headers);

		// Token: 0x17000EE1 RID: 3809
		// (get) Token: 0x060058F5 RID: 22773
		IClientChannelSink NextChannelSink { [SecurityCritical] get; }
	}
}
