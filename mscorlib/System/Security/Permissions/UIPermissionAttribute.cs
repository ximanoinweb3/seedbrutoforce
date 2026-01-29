using System;
using System.Runtime.InteropServices;

namespace System.Security.Permissions
{
	// Token: 0x020002CC RID: 716
	[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Constructor | AttributeTargets.Method, AllowMultiple = true, Inherited = false)]
	[ComVisible(true)]
	[Serializable]
	public sealed class UIPermissionAttribute : CodeAccessSecurityAttribute
	{
		// Token: 0x060025AD RID: 9645 RVA: 0x000882AC File Offset: 0x000864AC
		public UIPermissionAttribute(SecurityAction action) : base(action)
		{
		}

		// Token: 0x170004DC RID: 1244
		// (get) Token: 0x060025AE RID: 9646 RVA: 0x000882B5 File Offset: 0x000864B5
		// (set) Token: 0x060025AF RID: 9647 RVA: 0x000882BD File Offset: 0x000864BD
		public UIPermissionWindow Window
		{
			get
			{
				return this.m_windowFlag;
			}
			set
			{
				this.m_windowFlag = value;
			}
		}

		// Token: 0x170004DD RID: 1245
		// (get) Token: 0x060025B0 RID: 9648 RVA: 0x000882C6 File Offset: 0x000864C6
		// (set) Token: 0x060025B1 RID: 9649 RVA: 0x000882CE File Offset: 0x000864CE
		public UIPermissionClipboard Clipboard
		{
			get
			{
				return this.m_clipboardFlag;
			}
			set
			{
				this.m_clipboardFlag = value;
			}
		}

		// Token: 0x060025B2 RID: 9650 RVA: 0x000882D7 File Offset: 0x000864D7
		public override IPermission CreatePermission()
		{
			if (this.m_unrestricted)
			{
				return new UIPermission(PermissionState.Unrestricted);
			}
			return new UIPermission(this.m_windowFlag, this.m_clipboardFlag);
		}

		// Token: 0x04000E48 RID: 3656
		private UIPermissionWindow m_windowFlag;

		// Token: 0x04000E49 RID: 3657
		private UIPermissionClipboard m_clipboardFlag;
	}
}
