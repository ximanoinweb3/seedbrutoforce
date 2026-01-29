using System;
using System.Runtime.InteropServices;

namespace System.Security.Permissions
{
	// Token: 0x020002C8 RID: 712
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true, Inherited = false)]
	[ComVisible(true)]
	[Serializable]
	public sealed class PrincipalPermissionAttribute : CodeAccessSecurityAttribute
	{
		// Token: 0x06002569 RID: 9577 RVA: 0x00087D40 File Offset: 0x00085F40
		public PrincipalPermissionAttribute(SecurityAction action) : base(action)
		{
		}

		// Token: 0x170004BE RID: 1214
		// (get) Token: 0x0600256A RID: 9578 RVA: 0x00087D50 File Offset: 0x00085F50
		// (set) Token: 0x0600256B RID: 9579 RVA: 0x00087D58 File Offset: 0x00085F58
		public string Name
		{
			get
			{
				return this.m_name;
			}
			set
			{
				this.m_name = value;
			}
		}

		// Token: 0x170004BF RID: 1215
		// (get) Token: 0x0600256C RID: 9580 RVA: 0x00087D61 File Offset: 0x00085F61
		// (set) Token: 0x0600256D RID: 9581 RVA: 0x00087D69 File Offset: 0x00085F69
		public string Role
		{
			get
			{
				return this.m_role;
			}
			set
			{
				this.m_role = value;
			}
		}

		// Token: 0x170004C0 RID: 1216
		// (get) Token: 0x0600256E RID: 9582 RVA: 0x00087D72 File Offset: 0x00085F72
		// (set) Token: 0x0600256F RID: 9583 RVA: 0x00087D7A File Offset: 0x00085F7A
		public bool Authenticated
		{
			get
			{
				return this.m_authenticated;
			}
			set
			{
				this.m_authenticated = value;
			}
		}

		// Token: 0x06002570 RID: 9584 RVA: 0x00087D83 File Offset: 0x00085F83
		public override IPermission CreatePermission()
		{
			if (this.m_unrestricted)
			{
				return new PrincipalPermission(PermissionState.Unrestricted);
			}
			return new PrincipalPermission(this.m_name, this.m_role, this.m_authenticated);
		}

		// Token: 0x04000E3E RID: 3646
		private string m_name;

		// Token: 0x04000E3F RID: 3647
		private string m_role;

		// Token: 0x04000E40 RID: 3648
		private bool m_authenticated = true;
	}
}
