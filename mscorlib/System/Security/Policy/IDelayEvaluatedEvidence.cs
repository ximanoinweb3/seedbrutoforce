using System;

namespace System.Security.Policy
{
	// Token: 0x0200032A RID: 810
	internal interface IDelayEvaluatedEvidence
	{
		// Token: 0x1700058A RID: 1418
		// (get) Token: 0x06002948 RID: 10568
		bool IsVerified { [SecurityCritical] get; }

		// Token: 0x1700058B RID: 1419
		// (get) Token: 0x06002949 RID: 10569
		bool WasUsed { get; }

		// Token: 0x0600294A RID: 10570
		void MarkUsed();
	}
}
