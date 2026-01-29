using System;
using System.Runtime.InteropServices;
using System.Security;

namespace System.Runtime.Remoting.Channels
{
	// Token: 0x02000814 RID: 2068
	[ComVisible(true)]
	public interface IClientChannelSinkProvider
	{
		// Token: 0x060058EA RID: 22762
		[SecurityCritical]
		IClientChannelSink CreateSink(IChannelSender channel, string url, object remoteChannelData);

		// Token: 0x17000EDF RID: 3807
		// (get) Token: 0x060058EB RID: 22763
		// (set) Token: 0x060058EC RID: 22764
		IClientChannelSinkProvider Next { [SecurityCritical] get; [SecurityCritical] set; }
	}
}
