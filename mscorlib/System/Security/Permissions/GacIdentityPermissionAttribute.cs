using System;
using System.Runtime.InteropServices;

namespace System.Security.Permissions
{
	// Token: 0x020002E4 RID: 740
	[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Constructor | AttributeTargets.Method, AllowMultiple = true, Inherited = false)]
	[ComVisible(true)]
	[Serializable]
	public sealed class GacIdentityPermissionAttribute : CodeAccessSecurityAttribute
	{
		// Token: 0x06002683 RID: 9859 RVA: 0x0008BBD3 File Offset: 0x00089DD3
		public GacIdentityPermissionAttribute(SecurityAction action) : base(action)
		{
		}

		// Token: 0x06002684 RID: 9860 RVA: 0x0008BBDC File Offset: 0x00089DDC
		public override IPermission CreatePermission()
		{
			return new GacIdentityPermission();
		}
	}
}
