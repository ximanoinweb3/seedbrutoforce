using System;
using System.Runtime.Remoting.Messaging;
using System.Security;

namespace System.Runtime.Remoting.Lifetime
{
	// Token: 0x020007F4 RID: 2036
	internal class LeaseSink : IMessageSink
	{
		// Token: 0x0600581D RID: 22557 RVA: 0x00135C9F File Offset: 0x00133E9F
		public LeaseSink(Lease lease, IMessageSink nextSink)
		{
			this.lease = lease;
			this.nextSink = nextSink;
		}

		// Token: 0x0600581E RID: 22558 RVA: 0x00135CB5 File Offset: 0x00133EB5
		[SecurityCritical]
		public IMessage SyncProcessMessage(IMessage msg)
		{
			this.lease.RenewOnCall();
			return this.nextSink.SyncProcessMessage(msg);
		}

		// Token: 0x0600581F RID: 22559 RVA: 0x00135CCE File Offset: 0x00133ECE
		[SecurityCritical]
		public IMessageCtrl AsyncProcessMessage(IMessage msg, IMessageSink replySink)
		{
			this.lease.RenewOnCall();
			return this.nextSink.AsyncProcessMessage(msg, replySink);
		}

		// Token: 0x17000EB8 RID: 3768
		// (get) Token: 0x06005820 RID: 22560 RVA: 0x00135CE8 File Offset: 0x00133EE8
		public IMessageSink NextSink
		{
			[SecurityCritical]
			get
			{
				return this.nextSink;
			}
		}

		// Token: 0x040027EC RID: 10220
		private Lease lease;

		// Token: 0x040027ED RID: 10221
		private IMessageSink nextSink;
	}
}
