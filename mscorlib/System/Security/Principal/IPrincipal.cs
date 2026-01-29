using System;
using System.Runtime.InteropServices;

namespace System.Security.Principal
{
	// Token: 0x020002F8 RID: 760
	[ComVisible(true)]
	[__DynamicallyInvokable]
	public interface IPrincipal
	{
		// Token: 0x1700052B RID: 1323
		// (get) Token: 0x06002777 RID: 10103
		[__DynamicallyInvokable]
		IIdentity Identity { [__DynamicallyInvokable] get; }

		// Token: 0x06002778 RID: 10104
		[__DynamicallyInvokable]
		bool IsInRole(string role);
	}
}
