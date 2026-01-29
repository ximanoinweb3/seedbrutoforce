using System;
using System.Runtime.CompilerServices;
using System.Security.Principal;

namespace System.Security.AccessControl
{
	// Token: 0x02000213 RID: 531
	public sealed class CryptoKeySecurity : NativeObjectSecurity
	{
		// Token: 0x06001F02 RID: 7938 RVA: 0x0006D1D5 File Offset: 0x0006B3D5
		public CryptoKeySecurity() : base(false, ResourceType.FileObject)
		{
		}

		// Token: 0x06001F03 RID: 7939 RVA: 0x0006D1DF File Offset: 0x0006B3DF
		[SecuritySafeCritical]
		public CryptoKeySecurity(CommonSecurityDescriptor securityDescriptor) : base(ResourceType.FileObject, securityDescriptor)
		{
		}

		// Token: 0x06001F04 RID: 7940 RVA: 0x0006D1E9 File Offset: 0x0006B3E9
		public sealed override AccessRule AccessRuleFactory(IdentityReference identityReference, int accessMask, bool isInherited, InheritanceFlags inheritanceFlags, PropagationFlags propagationFlags, AccessControlType type)
		{
			return new CryptoKeyAccessRule(identityReference, CryptoKeyAccessRule.RightsFromAccessMask(accessMask), type);
		}

		// Token: 0x06001F05 RID: 7941 RVA: 0x0006D1F9 File Offset: 0x0006B3F9
		public sealed override AuditRule AuditRuleFactory(IdentityReference identityReference, int accessMask, bool isInherited, InheritanceFlags inheritanceFlags, PropagationFlags propagationFlags, AuditFlags flags)
		{
			return new CryptoKeyAuditRule(identityReference, CryptoKeyAuditRule.RightsFromAccessMask(accessMask), flags);
		}

		// Token: 0x06001F06 RID: 7942 RVA: 0x0006D209 File Offset: 0x0006B409
		public void AddAccessRule(CryptoKeyAccessRule rule)
		{
			base.AddAccessRule(rule);
		}

		// Token: 0x06001F07 RID: 7943 RVA: 0x0006D212 File Offset: 0x0006B412
		public void SetAccessRule(CryptoKeyAccessRule rule)
		{
			base.SetAccessRule(rule);
		}

		// Token: 0x06001F08 RID: 7944 RVA: 0x0006D21B File Offset: 0x0006B41B
		public void ResetAccessRule(CryptoKeyAccessRule rule)
		{
			base.ResetAccessRule(rule);
		}

		// Token: 0x06001F09 RID: 7945 RVA: 0x0006D224 File Offset: 0x0006B424
		public bool RemoveAccessRule(CryptoKeyAccessRule rule)
		{
			return base.RemoveAccessRule(rule);
		}

		// Token: 0x06001F0A RID: 7946 RVA: 0x0006D22D File Offset: 0x0006B42D
		public void RemoveAccessRuleAll(CryptoKeyAccessRule rule)
		{
			base.RemoveAccessRuleAll(rule);
		}

		// Token: 0x06001F0B RID: 7947 RVA: 0x0006D236 File Offset: 0x0006B436
		public void RemoveAccessRuleSpecific(CryptoKeyAccessRule rule)
		{
			base.RemoveAccessRuleSpecific(rule);
		}

		// Token: 0x06001F0C RID: 7948 RVA: 0x0006D23F File Offset: 0x0006B43F
		public void AddAuditRule(CryptoKeyAuditRule rule)
		{
			base.AddAuditRule(rule);
		}

		// Token: 0x06001F0D RID: 7949 RVA: 0x0006D248 File Offset: 0x0006B448
		public void SetAuditRule(CryptoKeyAuditRule rule)
		{
			base.SetAuditRule(rule);
		}

		// Token: 0x06001F0E RID: 7950 RVA: 0x0006D251 File Offset: 0x0006B451
		public bool RemoveAuditRule(CryptoKeyAuditRule rule)
		{
			return base.RemoveAuditRule(rule);
		}

		// Token: 0x06001F0F RID: 7951 RVA: 0x0006D25A File Offset: 0x0006B45A
		public void RemoveAuditRuleAll(CryptoKeyAuditRule rule)
		{
			base.RemoveAuditRuleAll(rule);
		}

		// Token: 0x06001F10 RID: 7952 RVA: 0x0006D263 File Offset: 0x0006B463
		public void RemoveAuditRuleSpecific(CryptoKeyAuditRule rule)
		{
			base.RemoveAuditRuleSpecific(rule);
		}

		// Token: 0x17000391 RID: 913
		// (get) Token: 0x06001F11 RID: 7953 RVA: 0x0006D26C File Offset: 0x0006B46C
		public override Type AccessRightType
		{
			get
			{
				return typeof(CryptoKeyRights);
			}
		}

		// Token: 0x17000392 RID: 914
		// (get) Token: 0x06001F12 RID: 7954 RVA: 0x0006D278 File Offset: 0x0006B478
		public override Type AccessRuleType
		{
			get
			{
				return typeof(CryptoKeyAccessRule);
			}
		}

		// Token: 0x17000393 RID: 915
		// (get) Token: 0x06001F13 RID: 7955 RVA: 0x0006D284 File Offset: 0x0006B484
		public override Type AuditRuleType
		{
			get
			{
				return typeof(CryptoKeyAuditRule);
			}
		}

		// Token: 0x17000394 RID: 916
		// (get) Token: 0x06001F14 RID: 7956 RVA: 0x0006D290 File Offset: 0x0006B490
		internal AccessControlSections ChangedAccessControlSections
		{
			[SecurityCritical]
			get
			{
				AccessControlSections accessControlSections = AccessControlSections.None;
				bool flag = false;
				RuntimeHelpers.PrepareConstrainedRegions();
				try
				{
					RuntimeHelpers.PrepareConstrainedRegions();
					try
					{
					}
					finally
					{
						base.ReadLock();
						flag = true;
					}
					if (base.AccessRulesModified)
					{
						accessControlSections |= AccessControlSections.Access;
					}
					if (base.AuditRulesModified)
					{
						accessControlSections |= AccessControlSections.Audit;
					}
					if (base.GroupModified)
					{
						accessControlSections |= AccessControlSections.Group;
					}
					if (base.OwnerModified)
					{
						accessControlSections |= AccessControlSections.Owner;
					}
				}
				finally
				{
					if (flag)
					{
						base.ReadUnlock();
					}
				}
				return accessControlSections;
			}
		}

		// Token: 0x04000B25 RID: 2853
		private const ResourceType s_ResourceType = ResourceType.FileObject;
	}
}
