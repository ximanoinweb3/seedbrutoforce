using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Security.Util;

namespace System.Security.Policy
{
	// Token: 0x0200033D RID: 829
	[ComVisible(true)]
	[Serializable]
	public sealed class Site : EvidenceBase, IIdentityPermissionFactory
	{
		// Token: 0x06002A0B RID: 10763 RVA: 0x0009C85B File Offset: 0x0009AA5B
		public Site(string name)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			this.m_name = new SiteString(name);
		}

		// Token: 0x06002A0C RID: 10764 RVA: 0x0009C87D File Offset: 0x0009AA7D
		private Site(SiteString name)
		{
			this.m_name = name;
		}

		// Token: 0x06002A0D RID: 10765 RVA: 0x0009C88C File Offset: 0x0009AA8C
		public static Site CreateFromUrl(string url)
		{
			return new Site(Site.ParseSiteFromUrl(url));
		}

		// Token: 0x06002A0E RID: 10766 RVA: 0x0009C89C File Offset: 0x0009AA9C
		private static SiteString ParseSiteFromUrl(string name)
		{
			URLString urlstring = new URLString(name);
			if (string.Compare(urlstring.Scheme, "file", StringComparison.OrdinalIgnoreCase) == 0)
			{
				throw new ArgumentException(Environment.GetResourceString("Argument_InvalidSite"));
			}
			return new SiteString(new URLString(name).Host);
		}

		// Token: 0x170005B0 RID: 1456
		// (get) Token: 0x06002A0F RID: 10767 RVA: 0x0009C8E3 File Offset: 0x0009AAE3
		public string Name
		{
			get
			{
				return this.m_name.ToString();
			}
		}

		// Token: 0x06002A10 RID: 10768 RVA: 0x0009C8F0 File Offset: 0x0009AAF0
		internal SiteString GetSiteString()
		{
			return this.m_name;
		}

		// Token: 0x06002A11 RID: 10769 RVA: 0x0009C8F8 File Offset: 0x0009AAF8
		public IPermission CreateIdentityPermission(Evidence evidence)
		{
			return new SiteIdentityPermission(this.Name);
		}

		// Token: 0x06002A12 RID: 10770 RVA: 0x0009C908 File Offset: 0x0009AB08
		public override bool Equals(object o)
		{
			Site site = o as Site;
			return site != null && string.Equals(this.Name, site.Name, StringComparison.OrdinalIgnoreCase);
		}

		// Token: 0x06002A13 RID: 10771 RVA: 0x0009C933 File Offset: 0x0009AB33
		public override int GetHashCode()
		{
			return this.Name.GetHashCode();
		}

		// Token: 0x06002A14 RID: 10772 RVA: 0x0009C940 File Offset: 0x0009AB40
		public override EvidenceBase Clone()
		{
			return new Site(this.m_name);
		}

		// Token: 0x06002A15 RID: 10773 RVA: 0x0009C94D File Offset: 0x0009AB4D
		public object Copy()
		{
			return this.Clone();
		}

		// Token: 0x06002A16 RID: 10774 RVA: 0x0009C958 File Offset: 0x0009AB58
		internal SecurityElement ToXml()
		{
			SecurityElement securityElement = new SecurityElement("System.Security.Policy.Site");
			securityElement.AddAttribute("version", "1");
			if (this.m_name != null)
			{
				securityElement.AddChild(new SecurityElement("Name", this.m_name.ToString()));
			}
			return securityElement;
		}

		// Token: 0x06002A17 RID: 10775 RVA: 0x0009C9A4 File Offset: 0x0009ABA4
		public override string ToString()
		{
			return this.ToXml().ToString();
		}

		// Token: 0x06002A18 RID: 10776 RVA: 0x0009C9B1 File Offset: 0x0009ABB1
		internal object Normalize()
		{
			return this.m_name.ToString().ToUpper(CultureInfo.InvariantCulture);
		}

		// Token: 0x040010DD RID: 4317
		private SiteString m_name;
	}
}
