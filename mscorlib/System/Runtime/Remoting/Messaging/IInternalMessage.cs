using System;
using System.Security;

namespace System.Runtime.Remoting.Messaging
{
	// Token: 0x02000829 RID: 2089
	internal interface IInternalMessage
	{
		// Token: 0x17000F0B RID: 3851
		// (get) Token: 0x0600594D RID: 22861
		// (set) Token: 0x0600594E RID: 22862
		ServerIdentity ServerIdentityObject { [SecurityCritical] get; [SecurityCritical] set; }

		// Token: 0x17000F0C RID: 3852
		// (get) Token: 0x0600594F RID: 22863
		// (set) Token: 0x06005950 RID: 22864
		Identity IdentityObject { [SecurityCritical] get; [SecurityCritical] set; }

		// Token: 0x06005951 RID: 22865
		[SecurityCritical]
		void SetURI(string uri);

		// Token: 0x06005952 RID: 22866
		[SecurityCritical]
		void SetCallContext(LogicalCallContext callContext);

		// Token: 0x06005953 RID: 22867
		[SecurityCritical]
		bool HasProperties();
	}
}
