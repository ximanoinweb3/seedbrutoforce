using System;

namespace System.Security.Policy
{
	// Token: 0x02000322 RID: 802
	internal interface ILegacyEvidenceAdapter
	{
		// Token: 0x1700057C RID: 1404
		// (get) Token: 0x06002916 RID: 10518
		object EvidenceObject { get; }

		// Token: 0x1700057D RID: 1405
		// (get) Token: 0x06002917 RID: 10519
		Type EvidenceType { get; }
	}
}
