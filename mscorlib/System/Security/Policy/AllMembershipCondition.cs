using System;
using System.Runtime.InteropServices;
using System.Security.Util;

namespace System.Security.Policy
{
	// Token: 0x02000312 RID: 786
	[ComVisible(true)]
	[Serializable]
	public sealed class AllMembershipCondition : IMembershipCondition, ISecurityEncodable, ISecurityPolicyEncodable, IConstantMembershipCondition, IReportMatchMembershipCondition
	{
		// Token: 0x06002836 RID: 10294 RVA: 0x00094414 File Offset: 0x00092614
		public bool Check(Evidence evidence)
		{
			object obj = null;
			return ((IReportMatchMembershipCondition)this).Check(evidence, out obj);
		}

		// Token: 0x06002837 RID: 10295 RVA: 0x0009442C File Offset: 0x0009262C
		bool IReportMatchMembershipCondition.Check(Evidence evidence, out object usedEvidence)
		{
			usedEvidence = null;
			return true;
		}

		// Token: 0x06002838 RID: 10296 RVA: 0x00094432 File Offset: 0x00092632
		public IMembershipCondition Copy()
		{
			return new AllMembershipCondition();
		}

		// Token: 0x06002839 RID: 10297 RVA: 0x00094439 File Offset: 0x00092639
		public override string ToString()
		{
			return Environment.GetResourceString("All_ToString");
		}

		// Token: 0x0600283A RID: 10298 RVA: 0x00094445 File Offset: 0x00092645
		public SecurityElement ToXml()
		{
			return this.ToXml(null);
		}

		// Token: 0x0600283B RID: 10299 RVA: 0x0009444E File Offset: 0x0009264E
		public void FromXml(SecurityElement e)
		{
			this.FromXml(e, null);
		}

		// Token: 0x0600283C RID: 10300 RVA: 0x00094458 File Offset: 0x00092658
		public SecurityElement ToXml(PolicyLevel level)
		{
			SecurityElement securityElement = new SecurityElement("IMembershipCondition");
			XMLUtil.AddClassAttribute(securityElement, base.GetType(), "System.Security.Policy.AllMembershipCondition");
			securityElement.AddAttribute("version", "1");
			return securityElement;
		}

		// Token: 0x0600283D RID: 10301 RVA: 0x00094492 File Offset: 0x00092692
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

		// Token: 0x0600283E RID: 10302 RVA: 0x000944C4 File Offset: 0x000926C4
		public override bool Equals(object o)
		{
			return o is AllMembershipCondition;
		}

		// Token: 0x0600283F RID: 10303 RVA: 0x000944CF File Offset: 0x000926CF
		public override int GetHashCode()
		{
			return typeof(AllMembershipCondition).GetHashCode();
		}
	}
}
