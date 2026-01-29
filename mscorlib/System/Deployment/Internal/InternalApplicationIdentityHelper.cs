using System;
using System.Runtime.InteropServices;
using System.Security;

namespace System.Deployment.Internal
{
	// Token: 0x0200063F RID: 1599
	[ComVisible(false)]
	public static class InternalApplicationIdentityHelper
	{
		// Token: 0x06004DEC RID: 19948 RVA: 0x00117898 File Offset: 0x00115A98
		[SecurityCritical]
		public static object GetInternalAppId(ApplicationIdentity id)
		{
			return id.Identity;
		}
	}
}
