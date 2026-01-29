using System;
using System.Runtime.InteropServices;

namespace System.Security.Permissions
{
	// Token: 0x020002C4 RID: 708
	[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Constructor | AttributeTargets.Method, AllowMultiple = true, Inherited = false)]
	[ComVisible(true)]
	[Serializable]
	public sealed class EnvironmentPermissionAttribute : CodeAccessSecurityAttribute
	{
		// Token: 0x06002537 RID: 9527 RVA: 0x00087960 File Offset: 0x00085B60
		public EnvironmentPermissionAttribute(SecurityAction action) : base(action)
		{
		}

		// Token: 0x170004A9 RID: 1193
		// (get) Token: 0x06002538 RID: 9528 RVA: 0x00087969 File Offset: 0x00085B69
		// (set) Token: 0x06002539 RID: 9529 RVA: 0x00087971 File Offset: 0x00085B71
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

		// Token: 0x170004AA RID: 1194
		// (get) Token: 0x0600253A RID: 9530 RVA: 0x0008797A File Offset: 0x00085B7A
		// (set) Token: 0x0600253B RID: 9531 RVA: 0x00087982 File Offset: 0x00085B82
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

		// Token: 0x170004AB RID: 1195
		// (get) Token: 0x0600253C RID: 9532 RVA: 0x0008798B File Offset: 0x00085B8B
		// (set) Token: 0x0600253D RID: 9533 RVA: 0x0008799C File Offset: 0x00085B9C
		public string All
		{
			get
			{
				throw new NotSupportedException(Environment.GetResourceString("NotSupported_GetMethod"));
			}
			set
			{
				this.m_write = value;
				this.m_read = value;
			}
		}

		// Token: 0x0600253E RID: 9534 RVA: 0x000879AC File Offset: 0x00085BAC
		public override IPermission CreatePermission()
		{
			if (this.m_unrestricted)
			{
				return new EnvironmentPermission(PermissionState.Unrestricted);
			}
			EnvironmentPermission environmentPermission = new EnvironmentPermission(PermissionState.None);
			if (this.m_read != null)
			{
				environmentPermission.SetPathList(EnvironmentPermissionAccess.Read, this.m_read);
			}
			if (this.m_write != null)
			{
				environmentPermission.SetPathList(EnvironmentPermissionAccess.Write, this.m_write);
			}
			return environmentPermission;
		}

		// Token: 0x04000E2D RID: 3629
		private string m_read;

		// Token: 0x04000E2E RID: 3630
		private string m_write;
	}
}
