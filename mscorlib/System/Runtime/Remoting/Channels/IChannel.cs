using System;
using System.Runtime.InteropServices;
using System.Security;

namespace System.Runtime.Remoting.Channels
{
	// Token: 0x02000810 RID: 2064
	[ComVisible(true)]
	public interface IChannel
	{
		// Token: 0x17000ED9 RID: 3801
		// (get) Token: 0x060058DE RID: 22750
		int ChannelPriority { [SecurityCritical] get; }

		// Token: 0x17000EDA RID: 3802
		// (get) Token: 0x060058DF RID: 22751
		string ChannelName { [SecurityCritical] get; }

		// Token: 0x060058E0 RID: 22752
		[SecurityCritical]
		string Parse(string url, out string objectURI);
	}
}
