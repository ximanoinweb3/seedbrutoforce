using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;

namespace System.Security.Policy
{
	// Token: 0x02000346 RID: 838
	[ComVisible(true)]
	[Serializable]
	public sealed class GacInstalled : EvidenceBase, IIdentityPermissionFactory
	{
		// Token: 0x06002A96 RID: 10902 RVA: 0x0009E49F File Offset: 0x0009C69F
		public IPermission CreateIdentityPermission(Evidence evidence)
		{
			return new GacIdentityPermission();
		}

		// Token: 0x06002A97 RID: 10903 RVA: 0x0009E4A6 File Offset: 0x0009C6A6
		public override bool Equals(object o)
		{
			return o is GacInstalled;
		}

		// Token: 0x06002A98 RID: 10904 RVA: 0x0009E4B1 File Offset: 0x0009C6B1
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x06002A99 RID: 10905 RVA: 0x0009E4B4 File Offset: 0x0009C6B4
		public override EvidenceBase Clone()
		{
			return new GacInstalled();
		}

		// Token: 0x06002A9A RID: 10906 RVA: 0x0009E4BB File Offset: 0x0009C6BB
		public object Copy()
		{
			return this.Clone();
		}

		// Token: 0x06002A9B RID: 10907 RVA: 0x0009E4C4 File Offset: 0x0009C6C4
		internal SecurityElement ToXml()
		{
			SecurityElement securityElement = new SecurityElement(base.GetType().FullName);
			securityElement.AddAttribute("version", "1");
			return securityElement;
		}

		// Token: 0x06002A9C RID: 10908 RVA: 0x0009E4F3 File Offset: 0x0009C6F3
		public override string ToString()
		{
			return this.ToXml().ToString();
		}
	}
}
