using System;
using System.Runtime.InteropServices;
using System.Security;

namespace System.Runtime
{
	// Token: 0x020006ED RID: 1773
	public static class ProfileOptimization
	{
		// Token: 0x0600500C RID: 20492
		[SecurityCritical]
		[SuppressUnmanagedCodeSecurity]
		[DllImport("QCall", CharSet = CharSet.Unicode)]
		internal static extern void InternalSetProfileRoot(string directoryPath);

		// Token: 0x0600500D RID: 20493
		[SecurityCritical]
		[SuppressUnmanagedCodeSecurity]
		[DllImport("QCall", CharSet = CharSet.Unicode)]
		internal static extern void InternalStartProfile(string profile, IntPtr ptrNativeAssemblyLoadContext);

		// Token: 0x0600500E RID: 20494 RVA: 0x00119BE1 File Offset: 0x00117DE1
		[SecurityCritical]
		public static void SetProfileRoot(string directoryPath)
		{
			ProfileOptimization.InternalSetProfileRoot(directoryPath);
		}

		// Token: 0x0600500F RID: 20495 RVA: 0x00119BE9 File Offset: 0x00117DE9
		[SecurityCritical]
		public static void StartProfile(string profile)
		{
			ProfileOptimization.InternalStartProfile(profile, IntPtr.Zero);
		}
	}
}
