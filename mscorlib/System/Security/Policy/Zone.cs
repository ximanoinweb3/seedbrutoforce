using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace System.Security.Policy
{
	// Token: 0x02000344 RID: 836
	[ComVisible(true)]
	[Serializable]
	public sealed class Zone : EvidenceBase, IIdentityPermissionFactory
	{
		// Token: 0x06002A75 RID: 10869 RVA: 0x0009DF71 File Offset: 0x0009C171
		public Zone(SecurityZone zone)
		{
			if (zone < SecurityZone.NoZone || zone > SecurityZone.Untrusted)
			{
				throw new ArgumentException(Environment.GetResourceString("Argument_IllegalZone"));
			}
			this.m_zone = zone;
		}

		// Token: 0x06002A76 RID: 10870 RVA: 0x0009DF98 File Offset: 0x0009C198
		private Zone(Zone zone)
		{
			this.m_url = zone.m_url;
			this.m_zone = zone.m_zone;
		}

		// Token: 0x06002A77 RID: 10871 RVA: 0x0009DFB8 File Offset: 0x0009C1B8
		private Zone(string url)
		{
			this.m_url = url;
			this.m_zone = SecurityZone.NoZone;
		}

		// Token: 0x06002A78 RID: 10872 RVA: 0x0009DFCE File Offset: 0x0009C1CE
		public static Zone CreateFromUrl(string url)
		{
			if (url == null)
			{
				throw new ArgumentNullException("url");
			}
			return new Zone(url);
		}

		// Token: 0x06002A79 RID: 10873
		[SecurityCritical]
		[SuppressUnmanagedCodeSecurity]
		[DllImport("QCall", CharSet = CharSet.Unicode)]
		private static extern SecurityZone _CreateFromUrl(string url);

		// Token: 0x06002A7A RID: 10874 RVA: 0x0009DFE4 File Offset: 0x0009C1E4
		public IPermission CreateIdentityPermission(Evidence evidence)
		{
			return new ZoneIdentityPermission(this.SecurityZone);
		}

		// Token: 0x170005BD RID: 1469
		// (get) Token: 0x06002A7B RID: 10875 RVA: 0x0009DFF1 File Offset: 0x0009C1F1
		public SecurityZone SecurityZone
		{
			[SecuritySafeCritical]
			get
			{
				if (this.m_url != null)
				{
					this.m_zone = Zone._CreateFromUrl(this.m_url);
				}
				return this.m_zone;
			}
		}

		// Token: 0x06002A7C RID: 10876 RVA: 0x0009E014 File Offset: 0x0009C214
		public override bool Equals(object o)
		{
			Zone zone = o as Zone;
			return zone != null && this.SecurityZone == zone.SecurityZone;
		}

		// Token: 0x06002A7D RID: 10877 RVA: 0x0009E03B File Offset: 0x0009C23B
		public override int GetHashCode()
		{
			return (int)this.SecurityZone;
		}

		// Token: 0x06002A7E RID: 10878 RVA: 0x0009E043 File Offset: 0x0009C243
		public override EvidenceBase Clone()
		{
			return new Zone(this);
		}

		// Token: 0x06002A7F RID: 10879 RVA: 0x0009E04B File Offset: 0x0009C24B
		public object Copy()
		{
			return this.Clone();
		}

		// Token: 0x06002A80 RID: 10880 RVA: 0x0009E054 File Offset: 0x0009C254
		internal SecurityElement ToXml()
		{
			SecurityElement securityElement = new SecurityElement("System.Security.Policy.Zone");
			securityElement.AddAttribute("version", "1");
			if (this.SecurityZone != SecurityZone.NoZone)
			{
				securityElement.AddChild(new SecurityElement("Zone", Zone.s_names[(int)this.SecurityZone]));
			}
			else
			{
				securityElement.AddChild(new SecurityElement("Zone", Zone.s_names[Zone.s_names.Length - 1]));
			}
			return securityElement;
		}

		// Token: 0x06002A81 RID: 10881 RVA: 0x0009E0C3 File Offset: 0x0009C2C3
		public override string ToString()
		{
			return this.ToXml().ToString();
		}

		// Token: 0x06002A82 RID: 10882 RVA: 0x0009E0D0 File Offset: 0x0009C2D0
		internal object Normalize()
		{
			return Zone.s_names[(int)this.SecurityZone];
		}

		// Token: 0x040010EF RID: 4335
		[OptionalField(VersionAdded = 2)]
		private string m_url;

		// Token: 0x040010F0 RID: 4336
		private SecurityZone m_zone;

		// Token: 0x040010F1 RID: 4337
		private static readonly string[] s_names = new string[]
		{
			"MyComputer",
			"Intranet",
			"Trusted",
			"Internet",
			"Untrusted",
			"NoZone"
		};
	}
}
