using System;
using System.Security.Principal;

namespace System.Security.AccessControl
{
	// Token: 0x02000226 RID: 550
	public class AuditRule<T> : AuditRule where T : struct
	{
		// Token: 0x06001FC0 RID: 8128 RVA: 0x0006ED7B File Offset: 0x0006CF7B
		public AuditRule(IdentityReference identity, T rights, AuditFlags flags) : this(identity, rights, InheritanceFlags.None, PropagationFlags.None, flags)
		{
		}

		// Token: 0x06001FC1 RID: 8129 RVA: 0x0006ED88 File Offset: 0x0006CF88
		public AuditRule(IdentityReference identity, T rights, InheritanceFlags inheritanceFlags, PropagationFlags propagationFlags, AuditFlags flags) : this(identity, (int)((object)rights), false, inheritanceFlags, propagationFlags, flags)
		{
		}

		// Token: 0x06001FC2 RID: 8130 RVA: 0x0006EDA2 File Offset: 0x0006CFA2
		public AuditRule(string identity, T rights, AuditFlags flags) : this(new NTAccount(identity), rights, InheritanceFlags.None, PropagationFlags.None, flags)
		{
		}

		// Token: 0x06001FC3 RID: 8131 RVA: 0x0006EDB4 File Offset: 0x0006CFB4
		public AuditRule(string identity, T rights, InheritanceFlags inheritanceFlags, PropagationFlags propagationFlags, AuditFlags flags) : this(new NTAccount(identity), (int)((object)rights), false, inheritanceFlags, propagationFlags, flags)
		{
		}

		// Token: 0x06001FC4 RID: 8132 RVA: 0x0006EDD3 File Offset: 0x0006CFD3
		internal AuditRule(IdentityReference identity, int accessMask, bool isInherited, InheritanceFlags inheritanceFlags, PropagationFlags propagationFlags, AuditFlags flags) : base(identity, accessMask, isInherited, inheritanceFlags, propagationFlags, flags)
		{
		}

		// Token: 0x170003B2 RID: 946
		// (get) Token: 0x06001FC5 RID: 8133 RVA: 0x0006EDE4 File Offset: 0x0006CFE4
		public T Rights
		{
			get
			{
				return (!0)((object)base.AccessMask);
			}
		}
	}
}
