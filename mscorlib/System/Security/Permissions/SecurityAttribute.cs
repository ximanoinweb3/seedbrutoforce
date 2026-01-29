using System;
using System.Runtime.InteropServices;

namespace System.Security.Permissions
{
	// Token: 0x020002C2 RID: 706
	[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Constructor | AttributeTargets.Method, AllowMultiple = true, Inherited = false)]
	[ComVisible(true)]
	[Serializable]
	public abstract class SecurityAttribute : Attribute
	{
		// Token: 0x0600252F RID: 9519 RVA: 0x000878E4 File Offset: 0x00085AE4
		protected SecurityAttribute(SecurityAction action)
		{
			this.m_action = action;
		}

		// Token: 0x170004A7 RID: 1191
		// (get) Token: 0x06002530 RID: 9520 RVA: 0x000878F3 File Offset: 0x00085AF3
		// (set) Token: 0x06002531 RID: 9521 RVA: 0x000878FB File Offset: 0x00085AFB
		public SecurityAction Action
		{
			get
			{
				return this.m_action;
			}
			set
			{
				this.m_action = value;
			}
		}

		// Token: 0x170004A8 RID: 1192
		// (get) Token: 0x06002532 RID: 9522 RVA: 0x00087904 File Offset: 0x00085B04
		// (set) Token: 0x06002533 RID: 9523 RVA: 0x0008790C File Offset: 0x00085B0C
		public bool Unrestricted
		{
			get
			{
				return this.m_unrestricted;
			}
			set
			{
				this.m_unrestricted = value;
			}
		}

		// Token: 0x06002534 RID: 9524
		public abstract IPermission CreatePermission();

		// Token: 0x06002535 RID: 9525 RVA: 0x00087918 File Offset: 0x00085B18
		[SecurityCritical]
		internal static IntPtr FindSecurityAttributeTypeHandle(string typeName)
		{
			PermissionSet.s_fullTrust.Assert();
			Type type = Type.GetType(typeName, false, false);
			if (type == null)
			{
				return IntPtr.Zero;
			}
			return type.TypeHandle.Value;
		}

		// Token: 0x04000E2B RID: 3627
		internal SecurityAction m_action;

		// Token: 0x04000E2C RID: 3628
		internal bool m_unrestricted;
	}
}
