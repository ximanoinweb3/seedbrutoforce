using System;
using System.Runtime.InteropServices;

namespace System.Security.Permissions
{
	// Token: 0x020002C5 RID: 709
	[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Constructor | AttributeTargets.Method, AllowMultiple = true, Inherited = false)]
	[ComVisible(true)]
	[Serializable]
	public sealed class FileDialogPermissionAttribute : CodeAccessSecurityAttribute
	{
		// Token: 0x0600253F RID: 9535 RVA: 0x000879FA File Offset: 0x00085BFA
		public FileDialogPermissionAttribute(SecurityAction action) : base(action)
		{
		}

		// Token: 0x170004AC RID: 1196
		// (get) Token: 0x06002540 RID: 9536 RVA: 0x00087A03 File Offset: 0x00085C03
		// (set) Token: 0x06002541 RID: 9537 RVA: 0x00087A10 File Offset: 0x00085C10
		public bool Open
		{
			get
			{
				return (this.m_access & FileDialogPermissionAccess.Open) > FileDialogPermissionAccess.None;
			}
			set
			{
				this.m_access = (value ? (this.m_access | FileDialogPermissionAccess.Open) : (this.m_access & ~FileDialogPermissionAccess.Open));
			}
		}

		// Token: 0x170004AD RID: 1197
		// (get) Token: 0x06002542 RID: 9538 RVA: 0x00087A2E File Offset: 0x00085C2E
		// (set) Token: 0x06002543 RID: 9539 RVA: 0x00087A3B File Offset: 0x00085C3B
		public bool Save
		{
			get
			{
				return (this.m_access & FileDialogPermissionAccess.Save) > FileDialogPermissionAccess.None;
			}
			set
			{
				this.m_access = (value ? (this.m_access | FileDialogPermissionAccess.Save) : (this.m_access & ~FileDialogPermissionAccess.Save));
			}
		}

		// Token: 0x06002544 RID: 9540 RVA: 0x00087A59 File Offset: 0x00085C59
		public override IPermission CreatePermission()
		{
			if (this.m_unrestricted)
			{
				return new FileDialogPermission(PermissionState.Unrestricted);
			}
			return new FileDialogPermission(this.m_access);
		}

		// Token: 0x04000E2F RID: 3631
		private FileDialogPermissionAccess m_access;
	}
}
