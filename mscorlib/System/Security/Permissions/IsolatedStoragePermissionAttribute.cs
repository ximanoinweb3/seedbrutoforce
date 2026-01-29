using System;
using System.Runtime.InteropServices;

namespace System.Security.Permissions
{
	// Token: 0x020002D2 RID: 722
	[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Constructor | AttributeTargets.Method, AllowMultiple = true, Inherited = false)]
	[ComVisible(true)]
	[Serializable]
	public abstract class IsolatedStoragePermissionAttribute : CodeAccessSecurityAttribute
	{
		// Token: 0x060025CF RID: 9679 RVA: 0x00088562 File Offset: 0x00086762
		protected IsolatedStoragePermissionAttribute(SecurityAction action) : base(action)
		{
		}

		// Token: 0x170004E7 RID: 1255
		// (get) Token: 0x060025D1 RID: 9681 RVA: 0x00088574 File Offset: 0x00086774
		// (set) Token: 0x060025D0 RID: 9680 RVA: 0x0008856B File Offset: 0x0008676B
		public long UserQuota
		{
			get
			{
				return this.m_userQuota;
			}
			set
			{
				this.m_userQuota = value;
			}
		}

		// Token: 0x170004E8 RID: 1256
		// (get) Token: 0x060025D3 RID: 9683 RVA: 0x00088585 File Offset: 0x00086785
		// (set) Token: 0x060025D2 RID: 9682 RVA: 0x0008857C File Offset: 0x0008677C
		public IsolatedStorageContainment UsageAllowed
		{
			get
			{
				return this.m_allowed;
			}
			set
			{
				this.m_allowed = value;
			}
		}

		// Token: 0x04000E53 RID: 3667
		internal long m_userQuota;

		// Token: 0x04000E54 RID: 3668
		internal IsolatedStorageContainment m_allowed;
	}
}
