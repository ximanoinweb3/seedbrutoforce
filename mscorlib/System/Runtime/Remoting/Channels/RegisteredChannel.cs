using System;

namespace System.Runtime.Remoting.Channels
{
	// Token: 0x020007FC RID: 2044
	internal class RegisteredChannel
	{
		// Token: 0x06005864 RID: 22628 RVA: 0x001373FC File Offset: 0x001355FC
		internal RegisteredChannel(IChannel chnl)
		{
			this.channel = chnl;
			this.flags = 0;
			if (chnl is IChannelSender)
			{
				this.flags |= 1;
			}
			if (chnl is IChannelReceiver)
			{
				this.flags |= 2;
			}
		}

		// Token: 0x17000EC2 RID: 3778
		// (get) Token: 0x06005865 RID: 22629 RVA: 0x0013744B File Offset: 0x0013564B
		internal virtual IChannel Channel
		{
			get
			{
				return this.channel;
			}
		}

		// Token: 0x06005866 RID: 22630 RVA: 0x00137453 File Offset: 0x00135653
		internal virtual bool IsSender()
		{
			return (this.flags & 1) > 0;
		}

		// Token: 0x06005867 RID: 22631 RVA: 0x00137460 File Offset: 0x00135660
		internal virtual bool IsReceiver()
		{
			return (this.flags & 2) > 0;
		}

		// Token: 0x0400280E RID: 10254
		private IChannel channel;

		// Token: 0x0400280F RID: 10255
		private byte flags;

		// Token: 0x04002810 RID: 10256
		private const byte SENDER = 1;

		// Token: 0x04002811 RID: 10257
		private const byte RECEIVER = 2;
	}
}
