using System;
using System.Security;

namespace System.Runtime.Remoting.Channels
{
	// Token: 0x02000827 RID: 2087
	public interface ISecurableChannel
	{
		// Token: 0x17000F03 RID: 3843
		// (get) Token: 0x0600593D RID: 22845
		// (set) Token: 0x0600593E RID: 22846
		bool IsSecured { [SecurityCritical] get; [SecurityCritical] set; }
	}
}
