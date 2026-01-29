using System;
using System.Runtime.InteropServices;
using System.Security.Util;

namespace System.Security.Policy
{
	// Token: 0x02000347 RID: 839
	[ComVisible(true)]
	[Serializable]
	public sealed class GacMembershipCondition : IMembershipCondition, ISecurityEncodable, ISecurityPolicyEncodable, IConstantMembershipCondition, IReportMatchMembershipCondition
	{
		// Token: 0x06002A9E RID: 10910 RVA: 0x0009E508 File Offset: 0x0009C708
		public bool Check(Evidence evidence)
		{
			object obj = null;
			return ((IReportMatchMembershipCondition)this).Check(evidence, out obj);
		}

		// Token: 0x06002A9F RID: 10911 RVA: 0x0009E520 File Offset: 0x0009C720
		bool IReportMatchMembershipCondition.Check(Evidence evidence, out object usedEvidence)
		{
			usedEvidence = null;
			return evidence != null && evidence.GetHostEvidence<GacInstalled>() != null;
		}

		// Token: 0x06002AA0 RID: 10912 RVA: 0x0009E533 File Offset: 0x0009C733
		public IMembershipCondition Copy()
		{
			return new GacMembershipCondition();
		}

		// Token: 0x06002AA1 RID: 10913 RVA: 0x0009E53A File Offset: 0x0009C73A
		public SecurityElement ToXml()
		{
			return this.ToXml(null);
		}

		// Token: 0x06002AA2 RID: 10914 RVA: 0x0009E543 File Offset: 0x0009C743
		public void FromXml(SecurityElement e)
		{
			this.FromXml(e, null);
		}

		// Token: 0x06002AA3 RID: 10915 RVA: 0x0009E550 File Offset: 0x0009C750
		public SecurityElement ToXml(PolicyLevel level)
		{
			SecurityElement securityElement = new SecurityElement("IMembershipCondition");
			XMLUtil.AddClassAttribute(securityElement, base.GetType(), base.GetType().FullName);
			securityElement.AddAttribute("version", "1");
			return securityElement;
		}

		// Token: 0x06002AA4 RID: 10916 RVA: 0x0009E590 File Offset: 0x0009C790
		public void FromXml(SecurityElement e, PolicyLevel level)
		{
			if (e == null)
			{
				throw new ArgumentNullException("e");
			}
			if (!e.Tag.Equals("IMembershipCondition"))
			{
				throw new ArgumentException(Environment.GetResourceString("Argument_MembershipConditionElement"));
			}
		}

		// Token: 0x06002AA5 RID: 10917 RVA: 0x0009E5C4 File Offset: 0x0009C7C4
		public override bool Equals(object o)
		{
			return o is GacMembershipCondition;
		}

		// Token: 0x06002AA6 RID: 10918 RVA: 0x0009E5DE File Offset: 0x0009C7DE
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x06002AA7 RID: 10919 RVA: 0x0009E5E1 File Offset: 0x0009C7E1
		public override string ToString()
		{
			return Environment.GetResourceString("GAC_ToString");
		}
	}
}
