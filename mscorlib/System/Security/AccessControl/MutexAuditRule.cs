using System;
using System.Security.Principal;

namespace System.Security.AccessControl
{
	// Token: 0x02000220 RID: 544
	public sealed class MutexAuditRule : AuditRule
	{
		// Token: 0x06001F61 RID: 8033 RVA: 0x0006DBBE File Offset: 0x0006BDBE
		public MutexAuditRule(IdentityReference identity, MutexRights eventRights, AuditFlags flags) : this(identity, (int)eventRights, false, InheritanceFlags.None, PropagationFlags.None, flags)
		{
		}

		// Token: 0x06001F62 RID: 8034 RVA: 0x0006DBCC File Offset: 0x0006BDCC
		internal MutexAuditRule(IdentityReference identity, int accessMask, bool isInherited, InheritanceFlags inheritanceFlags, PropagationFlags propagationFlags, AuditFlags flags) : base(identity, accessMask, isInherited, inheritanceFlags, propagationFlags, flags)
		{
		}

		// Token: 0x170003A0 RID: 928
		// (get) Token: 0x06001F63 RID: 8035 RVA: 0x0006DBDD File Offset: 0x0006BDDD
		public MutexRights MutexRights
		{
			get
			{
				return (MutexRights)base.AccessMask;
			}
		}
	}
}
