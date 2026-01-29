using System;
using System.Security.Principal;

namespace System.Security.AccessControl
{
	// Token: 0x02000234 RID: 564
	public abstract class AuditRule : AuthorizationRule
	{
		// Token: 0x06002041 RID: 8257 RVA: 0x0007149C File Offset: 0x0006F69C
		protected AuditRule(IdentityReference identity, int accessMask, bool isInherited, InheritanceFlags inheritanceFlags, PropagationFlags propagationFlags, AuditFlags auditFlags) : base(identity, accessMask, isInherited, inheritanceFlags, propagationFlags)
		{
			if (auditFlags == AuditFlags.None)
			{
				throw new ArgumentException(Environment.GetResourceString("Arg_EnumAtLeastOneFlag"), "auditFlags");
			}
			if ((auditFlags & ~(AuditFlags.Success | AuditFlags.Failure)) != AuditFlags.None)
			{
				throw new ArgumentOutOfRangeException("auditFlags", Environment.GetResourceString("ArgumentOutOfRange_Enum"));
			}
			this._flags = auditFlags;
		}

		// Token: 0x170003C6 RID: 966
		// (get) Token: 0x06002042 RID: 8258 RVA: 0x000714F3 File Offset: 0x0006F6F3
		public AuditFlags AuditFlags
		{
			get
			{
				return this._flags;
			}
		}

		// Token: 0x04000BAB RID: 2987
		private readonly AuditFlags _flags;
	}
}
