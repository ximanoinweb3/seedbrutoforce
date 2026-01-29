using System;
using System.Runtime.InteropServices;

namespace System.Security.Policy
{
	// Token: 0x0200032B RID: 811
	[ComVisible(true)]
	public interface IMembershipCondition : ISecurityEncodable, ISecurityPolicyEncodable
	{
		// Token: 0x0600294B RID: 10571
		bool Check(Evidence evidence);

		// Token: 0x0600294C RID: 10572
		IMembershipCondition Copy();

		// Token: 0x0600294D RID: 10573
		string ToString();

		// Token: 0x0600294E RID: 10574
		bool Equals(object obj);
	}
}
