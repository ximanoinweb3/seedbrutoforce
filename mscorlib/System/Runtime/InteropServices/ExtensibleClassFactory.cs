using System;
using System.Runtime.CompilerServices;
using System.Security;

namespace System.Runtime.InteropServices
{
	// Token: 0x02000936 RID: 2358
	[ComVisible(true)]
	public sealed class ExtensibleClassFactory
	{
		// Token: 0x060060FB RID: 24827 RVA: 0x0014ACB1 File Offset: 0x00148EB1
		private ExtensibleClassFactory()
		{
		}

		// Token: 0x060060FC RID: 24828
		[SecuritySafeCritical]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern void RegisterObjectCreationCallback(ObjectCreationDelegate callback);
	}
}
