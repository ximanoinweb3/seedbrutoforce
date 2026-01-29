using System;

namespace System.Runtime.Remoting
{
	// Token: 0x02000798 RID: 1944
	internal class RemoteAppEntry
	{
		// Token: 0x060054E8 RID: 21736 RVA: 0x0012CA9B File Offset: 0x0012AC9B
		internal RemoteAppEntry(string appName, string appURI)
		{
			this._remoteAppName = appName;
			this._remoteAppURI = appURI;
		}

		// Token: 0x060054E9 RID: 21737 RVA: 0x0012CAB1 File Offset: 0x0012ACB1
		internal string GetAppURI()
		{
			return this._remoteAppURI;
		}

		// Token: 0x040026CD RID: 9933
		private string _remoteAppName;

		// Token: 0x040026CE RID: 9934
		private string _remoteAppURI;
	}
}
