using System;
using System.Runtime.InteropServices;
using System.Security;

namespace System.Runtime.Remoting.Channels
{
	// Token: 0x02000812 RID: 2066
	[ComVisible(true)]
	public interface IChannelReceiver : IChannel
	{
		// Token: 0x17000EDB RID: 3803
		// (get) Token: 0x060058E2 RID: 22754
		object ChannelData { [SecurityCritical] get; }

		// Token: 0x060058E3 RID: 22755
		[SecurityCritical]
		string[] GetUrlsForUri(string objectURI);

		// Token: 0x060058E4 RID: 22756
		[SecurityCritical]
		void StartListening(object data);

		// Token: 0x060058E5 RID: 22757
		[SecurityCritical]
		void StopListening(object data);
	}
}
