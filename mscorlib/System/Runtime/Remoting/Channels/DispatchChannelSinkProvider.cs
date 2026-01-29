using System;
using System.Security;

namespace System.Runtime.Remoting.Channels
{
	// Token: 0x0200080E RID: 2062
	internal class DispatchChannelSinkProvider : IServerChannelSinkProvider
	{
		// Token: 0x060058D3 RID: 22739 RVA: 0x00138A22 File Offset: 0x00136C22
		internal DispatchChannelSinkProvider()
		{
		}

		// Token: 0x060058D4 RID: 22740 RVA: 0x00138A2A File Offset: 0x00136C2A
		[SecurityCritical]
		public void GetChannelData(IChannelDataStore channelData)
		{
		}

		// Token: 0x060058D5 RID: 22741 RVA: 0x00138A2C File Offset: 0x00136C2C
		[SecurityCritical]
		public IServerChannelSink CreateSink(IChannelReceiver channel)
		{
			return new DispatchChannelSink();
		}

		// Token: 0x17000ED6 RID: 3798
		// (get) Token: 0x060058D6 RID: 22742 RVA: 0x00138A33 File Offset: 0x00136C33
		// (set) Token: 0x060058D7 RID: 22743 RVA: 0x00138A36 File Offset: 0x00136C36
		public IServerChannelSinkProvider Next
		{
			[SecurityCritical]
			get
			{
				return null;
			}
			[SecurityCritical]
			set
			{
				throw new NotSupportedException();
			}
		}
	}
}
