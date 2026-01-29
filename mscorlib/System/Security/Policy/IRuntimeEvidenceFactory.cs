using System;
using System.Collections.Generic;

namespace System.Security.Policy
{
	// Token: 0x0200032D RID: 813
	internal interface IRuntimeEvidenceFactory
	{
		// Token: 0x1700058C RID: 1420
		// (get) Token: 0x06002950 RID: 10576
		IEvidenceFactory Target { get; }

		// Token: 0x06002951 RID: 10577
		IEnumerable<EvidenceBase> GetFactorySuppliedEvidence();

		// Token: 0x06002952 RID: 10578
		EvidenceBase GenerateEvidence(Type evidenceType);
	}
}
