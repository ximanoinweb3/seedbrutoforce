using System;
using System.Runtime.InteropServices;
using System.Security;

namespace System.Runtime.Remoting.Channels
{
	// Token: 0x02000813 RID: 2067
	[ComVisible(true)]
	public interface IChannelReceiverHook
	{
		// Token: 0x17000EDC RID: 3804
		// (get) Token: 0x060058E6 RID: 22758
		string ChannelScheme { [SecurityCritical] get; }

		// Token: 0x17000EDD RID: 3805
		// (get) Token: 0x060058E7 RID: 22759
		bool WantsToListen { [SecurityCritical] get; }

		// Token: 0x17000EDE RID: 3806
		// (get) Token: 0x060058E8 RID: 22760
		IServerChannelSink ChannelSinkChain { [SecurityCritical] get; }

		// Token: 0x060058E9 RID: 22761
		[SecurityCritical]
		void AddHookChannelUri(string channelUri);
	}
}
