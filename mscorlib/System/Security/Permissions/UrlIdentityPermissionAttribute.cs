using System;
using System.Runtime.InteropServices;

namespace System.Security.Permissions
{
	// Token: 0x020002D0 RID: 720
	[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Constructor | AttributeTargets.Method, AllowMultiple = true, Inherited = false)]
	[ComVisible(true)]
	[Serializable]
	public sealed class UrlIdentityPermissionAttribute : CodeAccessSecurityAttribute
	{
		// Token: 0x060025C3 RID: 9667 RVA: 0x00088457 File Offset: 0x00086657
		public UrlIdentityPermissionAttribute(SecurityAction action) : base(action)
		{
		}

		// Token: 0x170004E3 RID: 1251
		// (get) Token: 0x060025C4 RID: 9668 RVA: 0x00088460 File Offset: 0x00086660
		// (set) Token: 0x060025C5 RID: 9669 RVA: 0x00088468 File Offset: 0x00086668
		public string Url
		{
			get
			{
				return this.m_url;
			}
			set
			{
				this.m_url = value;
			}
		}

		// Token: 0x060025C6 RID: 9670 RVA: 0x00088471 File Offset: 0x00086671
		public override IPermission CreatePermission()
		{
			if (this.m_unrestricted)
			{
				return new UrlIdentityPermission(PermissionState.Unrestricted);
			}
			if (this.m_url == null)
			{
				return new UrlIdentityPermission(PermissionState.None);
			}
			return new UrlIdentityPermission(this.m_url);
		}

		// Token: 0x04000E4F RID: 3663
		private string m_url;
	}
}
