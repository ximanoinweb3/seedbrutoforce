using System;
using System.Runtime.InteropServices;
using System.Runtime.Remoting.Messaging;
using System.Security;

namespace System.Runtime.Remoting
{
	// Token: 0x0200078A RID: 1930
	[ComVisible(true)]
	public interface IEnvoyInfo
	{
		// Token: 0x17000E00 RID: 3584
		// (get) Token: 0x06005461 RID: 21601
		// (set) Token: 0x06005462 RID: 21602
		IMessageSink EnvoySinks { [SecurityCritical] get; [SecurityCritical] set; }
	}
}
