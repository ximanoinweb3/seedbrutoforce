using System;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using System.Security.Util;

namespace System.Security.Permissions
{
	// Token: 0x020002D1 RID: 721
	[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Constructor | AttributeTargets.Method, AllowMultiple = true, Inherited = false)]
	[ComVisible(true)]
	[Serializable]
	public sealed class PublisherIdentityPermissionAttribute : CodeAccessSecurityAttribute
	{
		// Token: 0x060025C7 RID: 9671 RVA: 0x0008849C File Offset: 0x0008669C
		public PublisherIdentityPermissionAttribute(SecurityAction action) : base(action)
		{
			this.m_x509cert = null;
			this.m_certFile = null;
			this.m_signedFile = null;
		}

		// Token: 0x170004E4 RID: 1252
		// (get) Token: 0x060025C8 RID: 9672 RVA: 0x000884BA File Offset: 0x000866BA
		// (set) Token: 0x060025C9 RID: 9673 RVA: 0x000884C2 File Offset: 0x000866C2
		public string X509Certificate
		{
			get
			{
				return this.m_x509cert;
			}
			set
			{
				this.m_x509cert = value;
			}
		}

		// Token: 0x170004E5 RID: 1253
		// (get) Token: 0x060025CA RID: 9674 RVA: 0x000884CB File Offset: 0x000866CB
		// (set) Token: 0x060025CB RID: 9675 RVA: 0x000884D3 File Offset: 0x000866D3
		public string CertFile
		{
			get
			{
				return this.m_certFile;
			}
			set
			{
				this.m_certFile = value;
			}
		}

		// Token: 0x170004E6 RID: 1254
		// (get) Token: 0x060025CC RID: 9676 RVA: 0x000884DC File Offset: 0x000866DC
		// (set) Token: 0x060025CD RID: 9677 RVA: 0x000884E4 File Offset: 0x000866E4
		public string SignedFile
		{
			get
			{
				return this.m_signedFile;
			}
			set
			{
				this.m_signedFile = value;
			}
		}

		// Token: 0x060025CE RID: 9678 RVA: 0x000884F0 File Offset: 0x000866F0
		public override IPermission CreatePermission()
		{
			if (this.m_unrestricted)
			{
				return new PublisherIdentityPermission(PermissionState.Unrestricted);
			}
			if (this.m_x509cert != null)
			{
				return new PublisherIdentityPermission(new X509Certificate(Hex.DecodeHexString(this.m_x509cert)));
			}
			if (this.m_certFile != null)
			{
				return new PublisherIdentityPermission(System.Security.Cryptography.X509Certificates.X509Certificate.CreateFromCertFile(this.m_certFile));
			}
			if (this.m_signedFile != null)
			{
				return new PublisherIdentityPermission(System.Security.Cryptography.X509Certificates.X509Certificate.CreateFromSignedFile(this.m_signedFile));
			}
			return new PublisherIdentityPermission(PermissionState.None);
		}

		// Token: 0x04000E50 RID: 3664
		private string m_x509cert;

		// Token: 0x04000E51 RID: 3665
		private string m_certFile;

		// Token: 0x04000E52 RID: 3666
		private string m_signedFile;
	}
}
