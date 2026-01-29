using System;
using System.Runtime.InteropServices;

namespace System.Security.Permissions
{
	// Token: 0x020002CF RID: 719
	[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Constructor | AttributeTargets.Method, AllowMultiple = true, Inherited = false)]
	[ComVisible(true)]
	[Serializable]
	public sealed class SiteIdentityPermissionAttribute : CodeAccessSecurityAttribute
	{
		// Token: 0x060025BF RID: 9663 RVA: 0x00088412 File Offset: 0x00086612
		public SiteIdentityPermissionAttribute(SecurityAction action) : base(action)
		{
		}

		// Token: 0x170004E2 RID: 1250
		// (get) Token: 0x060025C0 RID: 9664 RVA: 0x0008841B File Offset: 0x0008661B
		// (set) Token: 0x060025C1 RID: 9665 RVA: 0x00088423 File Offset: 0x00086623
		public string Site
		{
			get
			{
				return this.m_site;
			}
			set
			{
				this.m_site = value;
			}
		}

		// Token: 0x060025C2 RID: 9666 RVA: 0x0008842C File Offset: 0x0008662C
		public override IPermission CreatePermission()
		{
			if (this.m_unrestricted)
			{
				return new SiteIdentityPermission(PermissionState.Unrestricted);
			}
			if (this.m_site == null)
			{
				return new SiteIdentityPermission(PermissionState.None);
			}
			return new SiteIdentityPermission(this.m_site);
		}

		// Token: 0x04000E4E RID: 3662
		private string m_site;
	}
}
