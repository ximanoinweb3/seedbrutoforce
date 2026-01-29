using System;
using System.Runtime.InteropServices;
using System.Security;

namespace System.Deployment.Internal
{
	// Token: 0x02000640 RID: 1600
	[ComVisible(false)]
	public static class InternalActivationContextHelper
	{
		// Token: 0x06004DED RID: 19949 RVA: 0x001178A0 File Offset: 0x00115AA0
		[SecuritySafeCritical]
		public static object GetActivationContextData(ActivationContext appInfo)
		{
			return appInfo.ActivationContextData;
		}

		// Token: 0x06004DEE RID: 19950 RVA: 0x001178A8 File Offset: 0x00115AA8
		[SecuritySafeCritical]
		public static object GetApplicationComponentManifest(ActivationContext appInfo)
		{
			return appInfo.ApplicationComponentManifest;
		}

		// Token: 0x06004DEF RID: 19951 RVA: 0x001178B0 File Offset: 0x00115AB0
		[SecuritySafeCritical]
		public static object GetDeploymentComponentManifest(ActivationContext appInfo)
		{
			return appInfo.DeploymentComponentManifest;
		}

		// Token: 0x06004DF0 RID: 19952 RVA: 0x001178B8 File Offset: 0x00115AB8
		public static void PrepareForExecution(ActivationContext appInfo)
		{
			appInfo.PrepareForExecution();
		}

		// Token: 0x06004DF1 RID: 19953 RVA: 0x001178C0 File Offset: 0x00115AC0
		public static bool IsFirstRun(ActivationContext appInfo)
		{
			return appInfo.LastApplicationStateResult == ActivationContext.ApplicationStateDisposition.RunningFirstTime;
		}

		// Token: 0x06004DF2 RID: 19954 RVA: 0x001178CF File Offset: 0x00115ACF
		public static byte[] GetApplicationManifestBytes(ActivationContext appInfo)
		{
			if (appInfo == null)
			{
				throw new ArgumentNullException("appInfo");
			}
			return appInfo.GetApplicationManifestBytes();
		}

		// Token: 0x06004DF3 RID: 19955 RVA: 0x001178E5 File Offset: 0x00115AE5
		public static byte[] GetDeploymentManifestBytes(ActivationContext appInfo)
		{
			if (appInfo == null)
			{
				throw new ArgumentNullException("appInfo");
			}
			return appInfo.GetDeploymentManifestBytes();
		}
	}
}
