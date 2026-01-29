using System;
using System.Runtime.InteropServices;

namespace System.Security.Permissions
{
	// Token: 0x020002CE RID: 718
	[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Constructor | AttributeTargets.Method, AllowMultiple = true, Inherited = false)]
	[ComVisible(true)]
	[Serializable]
	public sealed class StrongNameIdentityPermissionAttribute : CodeAccessSecurityAttribute
	{
		// Token: 0x060025B7 RID: 9655 RVA: 0x00088336 File Offset: 0x00086536
		public StrongNameIdentityPermissionAttribute(SecurityAction action) : base(action)
		{
		}

		// Token: 0x170004DF RID: 1247
		// (get) Token: 0x060025B8 RID: 9656 RVA: 0x0008833F File Offset: 0x0008653F
		// (set) Token: 0x060025B9 RID: 9657 RVA: 0x00088347 File Offset: 0x00086547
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

		// Token: 0x170004E0 RID: 1248
		// (get) Token: 0x060025BA RID: 9658 RVA: 0x00088350 File Offset: 0x00086550
		// (set) Token: 0x060025BB RID: 9659 RVA: 0x00088358 File Offset: 0x00086558
		public string Version
		{
			get
			{
				return this.m_version;
			}
			set
			{
				this.m_version = value;
			}
		}

		// Token: 0x170004E1 RID: 1249
		// (get) Token: 0x060025BC RID: 9660 RVA: 0x00088361 File Offset: 0x00086561
		// (set) Token: 0x060025BD RID: 9661 RVA: 0x00088369 File Offset: 0x00086569
		public string PublicKey
		{
			get
			{
				return this.m_blob;
			}
			set
			{
				this.m_blob = value;
			}
		}

		// Token: 0x060025BE RID: 9662 RVA: 0x00088374 File Offset: 0x00086574
		public override IPermission CreatePermission()
		{
			if (this.m_unrestricted)
			{
				return new StrongNameIdentityPermission(PermissionState.Unrestricted);
			}
			if (this.m_blob == null && this.m_name == null && this.m_version == null)
			{
				return new StrongNameIdentityPermission(PermissionState.None);
			}
			if (this.m_blob == null)
			{
				throw new ArgumentException(Environment.GetResourceString("ArgumentNull_Key"));
			}
			StrongNamePublicKeyBlob blob = new StrongNamePublicKeyBlob(this.m_blob);
			if (this.m_version == null || this.m_version.Equals(string.Empty))
			{
				return new StrongNameIdentityPermission(blob, this.m_name, null);
			}
			return new StrongNameIdentityPermission(blob, this.m_name, new Version(this.m_version));
		}

		// Token: 0x04000E4B RID: 3659
		private string m_name;

		// Token: 0x04000E4C RID: 3660
		private string m_version;

		// Token: 0x04000E4D RID: 3661
		private string m_blob;
	}
}
