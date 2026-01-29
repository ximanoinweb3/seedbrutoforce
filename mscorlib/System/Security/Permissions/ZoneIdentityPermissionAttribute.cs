using System;
using System.Runtime.InteropServices;

namespace System.Security.Permissions
{
	// Token: 0x020002CD RID: 717
	[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Constructor | AttributeTargets.Method, AllowMultiple = true, Inherited = false)]
	[ComVisible(true)]
	[Serializable]
	public sealed class ZoneIdentityPermissionAttribute : CodeAccessSecurityAttribute
	{
		// Token: 0x060025B3 RID: 9651 RVA: 0x000882F9 File Offset: 0x000864F9
		public ZoneIdentityPermissionAttribute(SecurityAction action) : base(action)
		{
		}

		// Token: 0x170004DE RID: 1246
		// (get) Token: 0x060025B4 RID: 9652 RVA: 0x00088309 File Offset: 0x00086509
		// (set) Token: 0x060025B5 RID: 9653 RVA: 0x00088311 File Offset: 0x00086511
		public SecurityZone Zone
		{
			get
			{
				return this.m_flag;
			}
			set
			{
				this.m_flag = value;
			}
		}

		// Token: 0x060025B6 RID: 9654 RVA: 0x0008831A File Offset: 0x0008651A
		public override IPermission CreatePermission()
		{
			if (this.m_unrestricted)
			{
				return new ZoneIdentityPermission(PermissionState.Unrestricted);
			}
			return new ZoneIdentityPermission(this.m_flag);
		}

		// Token: 0x04000E4A RID: 3658
		private SecurityZone m_flag = SecurityZone.NoZone;
	}
}
