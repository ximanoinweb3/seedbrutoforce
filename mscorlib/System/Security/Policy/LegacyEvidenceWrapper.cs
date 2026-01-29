using System;
using System.Security.Permissions;

namespace System.Security.Policy
{
	// Token: 0x02000323 RID: 803
	[Serializable]
	internal sealed class LegacyEvidenceWrapper : EvidenceBase, ILegacyEvidenceAdapter
	{
		// Token: 0x06002918 RID: 10520 RVA: 0x000980C0 File Offset: 0x000962C0
		internal LegacyEvidenceWrapper(object legacyEvidence)
		{
			this.m_legacyEvidence = legacyEvidence;
		}

		// Token: 0x1700057E RID: 1406
		// (get) Token: 0x06002919 RID: 10521 RVA: 0x000980CF File Offset: 0x000962CF
		public object EvidenceObject
		{
			get
			{
				return this.m_legacyEvidence;
			}
		}

		// Token: 0x1700057F RID: 1407
		// (get) Token: 0x0600291A RID: 10522 RVA: 0x000980D7 File Offset: 0x000962D7
		public Type EvidenceType
		{
			get
			{
				return this.m_legacyEvidence.GetType();
			}
		}

		// Token: 0x0600291B RID: 10523 RVA: 0x000980E4 File Offset: 0x000962E4
		public override bool Equals(object obj)
		{
			return this.m_legacyEvidence.Equals(obj);
		}

		// Token: 0x0600291C RID: 10524 RVA: 0x000980F2 File Offset: 0x000962F2
		public override int GetHashCode()
		{
			return this.m_legacyEvidence.GetHashCode();
		}

		// Token: 0x0600291D RID: 10525 RVA: 0x000980FF File Offset: 0x000962FF
		[SecuritySafeCritical]
		[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
		public override EvidenceBase Clone()
		{
			return base.Clone();
		}

		// Token: 0x04001081 RID: 4225
		private object m_legacyEvidence;
	}
}
