using System;
using System.Runtime.InteropServices;
using System.Security;

namespace System.Runtime.Remoting.Channels
{
	// Token: 0x02000815 RID: 2069
	[ComVisible(true)]
	public interface IServerChannelSinkProvider
	{
		// Token: 0x060058ED RID: 22765
		[SecurityCritical]
		void GetChannelData(IChannelDataStore channelData);

		// Token: 0x060058EE RID: 22766
		[SecurityCritical]
		IServerChannelSink CreateSink(IChannelReceiver channel);

		// Token: 0x17000EE0 RID: 3808
		// (get) Token: 0x060058EF RID: 22767
		// (set) Token: 0x060058F0 RID: 22768
		IServerChannelSinkProvider Next { [SecurityCritical] get; [SecurityCritical] set; }
	}
}
