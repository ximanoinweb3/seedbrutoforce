using System;
using System.Security;

namespace System.Runtime.Remoting.Messaging
{
	// Token: 0x0200085B RID: 2139
	internal class ClientAsyncReplyTerminatorSink : IMessageSink
	{
		// Token: 0x06005B78 RID: 23416 RVA: 0x0014046F File Offset: 0x0013E66F
		internal ClientAsyncReplyTerminatorSink(IMessageSink nextSink)
		{
			this._nextSink = nextSink;
		}

		// Token: 0x06005B79 RID: 23417 RVA: 0x00140480 File Offset: 0x0013E680
		[SecurityCritical]
		public virtual IMessage SyncProcessMessage(IMessage replyMsg)
		{
			Guid id = Guid.Empty;
			if (RemotingServices.CORProfilerTrackRemotingCookie())
			{
				object obj = replyMsg.Properties["CORProfilerCookie"];
				if (obj != null)
				{
					id = (Guid)obj;
				}
			}
			RemotingServices.CORProfilerRemotingClientReceivingReply(id, true);
			return this._nextSink.SyncProcessMessage(replyMsg);
		}

		// Token: 0x06005B7A RID: 23418 RVA: 0x001404C8 File Offset: 0x0013E6C8
		[SecurityCritical]
		public virtual IMessageCtrl AsyncProcessMessage(IMessage replyMsg, IMessageSink replySink)
		{
			return null;
		}

		// Token: 0x17000FD3 RID: 4051
		// (get) Token: 0x06005B7B RID: 23419 RVA: 0x001404CB File Offset: 0x0013E6CB
		public IMessageSink NextSink
		{
			[SecurityCritical]
			get
			{
				return this._nextSink;
			}
		}

		// Token: 0x04002917 RID: 10519
		internal IMessageSink _nextSink;
	}
}
