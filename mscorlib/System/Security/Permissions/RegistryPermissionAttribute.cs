using System;
using System.Runtime.InteropServices;
using System.Security.AccessControl;

namespace System.Security.Permissions
{
	// Token: 0x020002CA RID: 714
	[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Constructor | AttributeTargets.Method, AllowMultiple = true, Inherited = false)]
	[ComVisible(true)]
	[Serializable]
	public sealed class RegistryPermissionAttribute : CodeAccessSecurityAttribute
	{
		// Token: 0x0600257D RID: 9597 RVA: 0x00087E8D File Offset: 0x0008608D
		public RegistryPermissionAttribute(SecurityAction action) : base(action)
		{
		}

		// Token: 0x170004C6 RID: 1222
		// (get) Token: 0x0600257E RID: 9598 RVA: 0x00087E96 File Offset: 0x00086096
		// (set) Token: 0x0600257F RID: 9599 RVA: 0x00087E9E File Offset: 0x0008609E
		public string Read
		{
			get
			{
				return this.m_read;
			}
			set
			{
				this.m_read = value;
			}
		}

		// Token: 0x170004C7 RID: 1223
		// (get) Token: 0x06002580 RID: 9600 RVA: 0x00087EA7 File Offset: 0x000860A7
		// (set) Token: 0x06002581 RID: 9601 RVA: 0x00087EAF File Offset: 0x000860AF
		public string Write
		{
			get
			{
				return this.m_write;
			}
			set
			{
				this.m_write = value;
			}
		}

		// Token: 0x170004C8 RID: 1224
		// (get) Token: 0x06002582 RID: 9602 RVA: 0x00087EB8 File Offset: 0x000860B8
		// (set) Token: 0x06002583 RID: 9603 RVA: 0x00087EC0 File Offset: 0x000860C0
		public string Create
		{
			get
			{
				return this.m_create;
			}
			set
			{
				this.m_create = value;
			}
		}

		// Token: 0x170004C9 RID: 1225
		// (get) Token: 0x06002584 RID: 9604 RVA: 0x00087EC9 File Offset: 0x000860C9
		// (set) Token: 0x06002585 RID: 9605 RVA: 0x00087ED1 File Offset: 0x000860D1
		public string ViewAccessControl
		{
			get
			{
				return this.m_viewAcl;
			}
			set
			{
				this.m_viewAcl = value;
			}
		}

		// Token: 0x170004CA RID: 1226
		// (get) Token: 0x06002586 RID: 9606 RVA: 0x00087EDA File Offset: 0x000860DA
		// (set) Token: 0x06002587 RID: 9607 RVA: 0x00087EE2 File Offset: 0x000860E2
		public string ChangeAccessControl
		{
			get
			{
				return this.m_changeAcl;
			}
			set
			{
				this.m_changeAcl = value;
			}
		}

		// Token: 0x170004CB RID: 1227
		// (get) Token: 0x06002588 RID: 9608 RVA: 0x00087EEB File Offset: 0x000860EB
		// (set) Token: 0x06002589 RID: 9609 RVA: 0x00087EFC File Offset: 0x000860FC
		public string ViewAndModify
		{
			get
			{
				throw new NotSupportedException(Environment.GetResourceString("NotSupported_GetMethod"));
			}
			set
			{
				this.m_read = value;
				this.m_write = value;
				this.m_create = value;
			}
		}

		// Token: 0x170004CC RID: 1228
		// (get) Token: 0x0600258A RID: 9610 RVA: 0x00087F13 File Offset: 0x00086113
		// (set) Token: 0x0600258B RID: 9611 RVA: 0x00087F24 File Offset: 0x00086124
		[Obsolete("Please use the ViewAndModify property instead.")]
		public string All
		{
			get
			{
				throw new NotSupportedException(Environment.GetResourceString("NotSupported_GetMethod"));
			}
			set
			{
				this.m_read = value;
				this.m_write = value;
				this.m_create = value;
			}
		}

		// Token: 0x0600258C RID: 9612 RVA: 0x00087F3C File Offset: 0x0008613C
		public override IPermission CreatePermission()
		{
			if (this.m_unrestricted)
			{
				return new RegistryPermission(PermissionState.Unrestricted);
			}
			RegistryPermission registryPermission = new RegistryPermission(PermissionState.None);
			if (this.m_read != null)
			{
				registryPermission.SetPathList(RegistryPermissionAccess.Read, this.m_read);
			}
			if (this.m_write != null)
			{
				registryPermission.SetPathList(RegistryPermissionAccess.Write, this.m_write);
			}
			if (this.m_create != null)
			{
				registryPermission.SetPathList(RegistryPermissionAccess.Create, this.m_create);
			}
			if (this.m_viewAcl != null)
			{
				registryPermission.SetPathList(AccessControlActions.View, this.m_viewAcl);
			}
			if (this.m_changeAcl != null)
			{
				registryPermission.SetPathList(AccessControlActions.Change, this.m_changeAcl);
			}
			return registryPermission;
		}

		// Token: 0x04000E42 RID: 3650
		private string m_read;

		// Token: 0x04000E43 RID: 3651
		private string m_write;

		// Token: 0x04000E44 RID: 3652
		private string m_create;

		// Token: 0x04000E45 RID: 3653
		private string m_viewAcl;

		// Token: 0x04000E46 RID: 3654
		private string m_changeAcl;
	}
}
