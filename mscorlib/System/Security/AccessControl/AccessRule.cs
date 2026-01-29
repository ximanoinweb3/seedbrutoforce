using System;
using System.Security.Principal;

namespace System.Security.AccessControl
{
	// Token: 0x02000225 RID: 549
	public class AccessRule<T> : AccessRule where T : struct
	{
		// Token: 0x06001FBA RID: 8122 RVA: 0x0006ECEA File Offset: 0x0006CEEA
		public AccessRule(IdentityReference identity, T rights, AccessControlType type) : this(identity, (int)((object)rights), false, InheritanceFlags.None, PropagationFlags.None, type)
		{
		}

		// Token: 0x06001FBB RID: 8123 RVA: 0x0006ED02 File Offset: 0x0006CF02
		public AccessRule(string identity, T rights, AccessControlType type) : this(new NTAccount(identity), (int)((object)rights), false, InheritanceFlags.None, PropagationFlags.None, type)
		{
		}

		// Token: 0x06001FBC RID: 8124 RVA: 0x0006ED1F File Offset: 0x0006CF1F
		public AccessRule(IdentityReference identity, T rights, InheritanceFlags inheritanceFlags, PropagationFlags propagationFlags, AccessControlType type) : this(identity, (int)((object)rights), false, inheritanceFlags, propagationFlags, type)
		{
		}

		// Token: 0x06001FBD RID: 8125 RVA: 0x0006ED39 File Offset: 0x0006CF39
		public AccessRule(string identity, T rights, InheritanceFlags inheritanceFlags, PropagationFlags propagationFlags, AccessControlType type) : this(new NTAccount(identity), (int)((object)rights), false, inheritanceFlags, propagationFlags, type)
		{
		}

		// Token: 0x06001FBE RID: 8126 RVA: 0x0006ED58 File Offset: 0x0006CF58
		internal AccessRule(IdentityReference identity, int accessMask, bool isInherited, InheritanceFlags inheritanceFlags, PropagationFlags propagationFlags, AccessControlType type) : base(identity, accessMask, isInherited, inheritanceFlags, propagationFlags, type)
		{
		}

		// Token: 0x170003B1 RID: 945
		// (get) Token: 0x06001FBF RID: 8127 RVA: 0x0006ED69 File Offset: 0x0006CF69
		public T Rights
		{
			get
			{
				return (!0)((object)base.AccessMask);
			}
		}
	}
}
