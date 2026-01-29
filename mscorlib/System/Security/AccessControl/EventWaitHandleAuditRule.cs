using System;
using System.Security.Principal;

namespace System.Security.AccessControl
{
	// Token: 0x02000216 RID: 534
	public sealed class EventWaitHandleAuditRule : AuditRule
	{
		// Token: 0x06001F19 RID: 7961 RVA: 0x0006D34A File Offset: 0x0006B54A
		public EventWaitHandleAuditRule(IdentityReference identity, EventWaitHandleRights eventRights, AuditFlags flags) : this(identity, (int)eventRights, false, InheritanceFlags.None, PropagationFlags.None, flags)
		{
		}

		// Token: 0x06001F1A RID: 7962 RVA: 0x0006D358 File Offset: 0x0006B558
		internal EventWaitHandleAuditRule(IdentityReference identity, int accessMask, bool isInherited, InheritanceFlags inheritanceFlags, PropagationFlags propagationFlags, AuditFlags flags) : base(identity, accessMask, isInherited, inheritanceFlags, propagationFlags, flags)
		{
		}

		// Token: 0x17000396 RID: 918
		// (get) Token: 0x06001F1B RID: 7963 RVA: 0x0006D369 File Offset: 0x0006B569
		public EventWaitHandleRights EventWaitHandleRights
		{
			get
			{
				return (EventWaitHandleRights)base.AccessMask;
			}
		}
	}
}
