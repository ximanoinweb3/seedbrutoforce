using System;
using System.Runtime.InteropServices;

namespace System.Security.Permissions
{
	// Token: 0x020002C9 RID: 713
	[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Constructor | AttributeTargets.Method, AllowMultiple = true, Inherited = false)]
	[ComVisible(true)]
	[Serializable]
	public sealed class ReflectionPermissionAttribute : CodeAccessSecurityAttribute
	{
		// Token: 0x06002571 RID: 9585 RVA: 0x00087DAB File Offset: 0x00085FAB
		public ReflectionPermissionAttribute(SecurityAction action) : base(action)
		{
		}

		// Token: 0x170004C1 RID: 1217
		// (get) Token: 0x06002572 RID: 9586 RVA: 0x00087DB4 File Offset: 0x00085FB4
		// (set) Token: 0x06002573 RID: 9587 RVA: 0x00087DBC File Offset: 0x00085FBC
		public ReflectionPermissionFlag Flags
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

		// Token: 0x170004C2 RID: 1218
		// (get) Token: 0x06002574 RID: 9588 RVA: 0x00087DC5 File Offset: 0x00085FC5
		// (set) Token: 0x06002575 RID: 9589 RVA: 0x00087DD2 File Offset: 0x00085FD2
		[Obsolete("This API has been deprecated. http://go.microsoft.com/fwlink/?linkid=14202")]
		public bool TypeInformation
		{
			get
			{
				return (this.m_flag & ReflectionPermissionFlag.TypeInformation) > ReflectionPermissionFlag.NoFlags;
			}
			set
			{
				this.m_flag = (value ? (this.m_flag | ReflectionPermissionFlag.TypeInformation) : (this.m_flag & ~ReflectionPermissionFlag.TypeInformation));
			}
		}

		// Token: 0x170004C3 RID: 1219
		// (get) Token: 0x06002576 RID: 9590 RVA: 0x00087DF0 File Offset: 0x00085FF0
		// (set) Token: 0x06002577 RID: 9591 RVA: 0x00087DFD File Offset: 0x00085FFD
		public bool MemberAccess
		{
			get
			{
				return (this.m_flag & ReflectionPermissionFlag.MemberAccess) > ReflectionPermissionFlag.NoFlags;
			}
			set
			{
				this.m_flag = (value ? (this.m_flag | ReflectionPermissionFlag.MemberAccess) : (this.m_flag & ~ReflectionPermissionFlag.MemberAccess));
			}
		}

		// Token: 0x170004C4 RID: 1220
		// (get) Token: 0x06002578 RID: 9592 RVA: 0x00087E1B File Offset: 0x0008601B
		// (set) Token: 0x06002579 RID: 9593 RVA: 0x00087E28 File Offset: 0x00086028
		[Obsolete("This permission is no longer used by the CLR.")]
		public bool ReflectionEmit
		{
			get
			{
				return (this.m_flag & ReflectionPermissionFlag.ReflectionEmit) > ReflectionPermissionFlag.NoFlags;
			}
			set
			{
				this.m_flag = (value ? (this.m_flag | ReflectionPermissionFlag.ReflectionEmit) : (this.m_flag & ~ReflectionPermissionFlag.ReflectionEmit));
			}
		}

		// Token: 0x170004C5 RID: 1221
		// (get) Token: 0x0600257A RID: 9594 RVA: 0x00087E46 File Offset: 0x00086046
		// (set) Token: 0x0600257B RID: 9595 RVA: 0x00087E53 File Offset: 0x00086053
		public bool RestrictedMemberAccess
		{
			get
			{
				return (this.m_flag & ReflectionPermissionFlag.RestrictedMemberAccess) > ReflectionPermissionFlag.NoFlags;
			}
			set
			{
				this.m_flag = (value ? (this.m_flag | ReflectionPermissionFlag.RestrictedMemberAccess) : (this.m_flag & ~ReflectionPermissionFlag.RestrictedMemberAccess));
			}
		}

		// Token: 0x0600257C RID: 9596 RVA: 0x00087E71 File Offset: 0x00086071
		public override IPermission CreatePermission()
		{
			if (this.m_unrestricted)
			{
				return new ReflectionPermission(PermissionState.Unrestricted);
			}
			return new ReflectionPermission(this.m_flag);
		}

		// Token: 0x04000E41 RID: 3649
		private ReflectionPermissionFlag m_flag;
	}
}
