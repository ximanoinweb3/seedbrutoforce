using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Security.Util;

namespace System.Security.Policy
{
	// Token: 0x02000342 RID: 834
	[ComVisible(true)]
	[Serializable]
	public sealed class Url : EvidenceBase, IIdentityPermissionFactory
	{
		// Token: 0x06002A59 RID: 10841 RVA: 0x0009DA5A File Offset: 0x0009BC5A
		internal Url(string name, bool parsed)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			this.m_url = new URLString(name, parsed);
		}

		// Token: 0x06002A5A RID: 10842 RVA: 0x0009DA7D File Offset: 0x0009BC7D
		public Url(string name)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			this.m_url = new URLString(name);
		}

		// Token: 0x06002A5B RID: 10843 RVA: 0x0009DA9F File Offset: 0x0009BC9F
		private Url(Url url)
		{
			this.m_url = url.m_url;
		}

		// Token: 0x170005BB RID: 1467
		// (get) Token: 0x06002A5C RID: 10844 RVA: 0x0009DAB3 File Offset: 0x0009BCB3
		public string Value
		{
			get
			{
				return this.m_url.ToString();
			}
		}

		// Token: 0x06002A5D RID: 10845 RVA: 0x0009DAC0 File Offset: 0x0009BCC0
		internal URLString GetURLString()
		{
			return this.m_url;
		}

		// Token: 0x06002A5E RID: 10846 RVA: 0x0009DAC8 File Offset: 0x0009BCC8
		public IPermission CreateIdentityPermission(Evidence evidence)
		{
			return new UrlIdentityPermission(this.m_url);
		}

		// Token: 0x06002A5F RID: 10847 RVA: 0x0009DAD8 File Offset: 0x0009BCD8
		public override bool Equals(object o)
		{
			Url url = o as Url;
			return url != null && url.m_url.Equals(this.m_url);
		}

		// Token: 0x06002A60 RID: 10848 RVA: 0x0009DB02 File Offset: 0x0009BD02
		public override int GetHashCode()
		{
			return this.m_url.GetHashCode();
		}

		// Token: 0x06002A61 RID: 10849 RVA: 0x0009DB0F File Offset: 0x0009BD0F
		public override EvidenceBase Clone()
		{
			return new Url(this);
		}

		// Token: 0x06002A62 RID: 10850 RVA: 0x0009DB17 File Offset: 0x0009BD17
		public object Copy()
		{
			return this.Clone();
		}

		// Token: 0x06002A63 RID: 10851 RVA: 0x0009DB20 File Offset: 0x0009BD20
		internal SecurityElement ToXml()
		{
			SecurityElement securityElement = new SecurityElement("System.Security.Policy.Url");
			securityElement.AddAttribute("version", "1");
			if (this.m_url != null)
			{
				securityElement.AddChild(new SecurityElement("Url", this.m_url.ToString()));
			}
			return securityElement;
		}

		// Token: 0x06002A64 RID: 10852 RVA: 0x0009DB6C File Offset: 0x0009BD6C
		public override string ToString()
		{
			return this.ToXml().ToString();
		}

		// Token: 0x06002A65 RID: 10853 RVA: 0x0009DB79 File Offset: 0x0009BD79
		internal object Normalize()
		{
			return this.m_url.NormalizeUrl();
		}

		// Token: 0x040010EC RID: 4332
		private URLString m_url;
	}
}
