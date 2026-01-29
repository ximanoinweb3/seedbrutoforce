using System;
using System.Runtime.InteropServices;
using System.Security;

namespace System.Runtime.Remoting
{
	// Token: 0x02000789 RID: 1929
	[ComVisible(true)]
	public interface IChannelInfo
	{
		// Token: 0x17000DFF RID: 3583
		// (get) Token: 0x0600545F RID: 21599
		// (set) Token: 0x06005460 RID: 21600
		object[] ChannelData { [SecurityCritical] get; [SecurityCritical] set; }
	}
}
