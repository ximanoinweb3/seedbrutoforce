using System;
using System.Runtime.Remoting.Messaging;
using System.Security;

namespace System.Runtime.Remoting.Channels
{
	// Token: 0x020007FF RID: 2047
	internal class ServerAsyncReplyTerminatorSink : IMessageSink
	{
		// Token: 0x06005873 RID: 22643 RVA: 0x00137588 File Offset: 0x00135788
		internal ServerAsyncReplyTerminatorSink(IMessageSink nextSink)
		{
			this._nextSink = nextSink;
		}

		// Token: 0x06005874 RID: 22644 RVA: 0x00137598 File Offset: 0x00135798
		[SecurityCritical]
		public virtual IMessage SyncProcessMessage(IMessage replyMsg)
		{
			Guid guid;
			RemotingServices.CORProfilerRemotingServerSendingReply(out guid, true);
			if (RemotingServices.CORProfilerTrackRemotingCookie())
			{
				replyMsg.Properties["CORProfilerCookie"] = guid;
			}
			return this._nextSink.SyncProcessMessage(replyMsg);
		}

		// Token: 0x06005875 RID: 22645 RVA: 0x001375D6 File Offset: 0x001357D6
		[SecurityCritical]
		public virtual IMessageCtrl AsyncProcessMessage(IMessage replyMsg, IMessageSink replySink)
		{
			return null;
		}

		// Token: 0x17000EC6 RID: 3782
		// (get) Token: 0x06005876 RID: 22646 RVA: 0x001375D9 File Offset: 0x001357D9
		public IMessageSink NextSink
		{
			[SecurityCritical]
			get
			{
				return this._nextSink;
			}
		}

		// Token: 0x04002817 RID: 10263
		internal IMessageSink _nextSink;
	}
}
