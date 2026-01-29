using System;
using System.Runtime.InteropServices;

namespace System.Security.Policy
{
	// Token: 0x02000335 RID: 821
	[ComVisible(true)]
	[Obsolete("Assembly level declarative security is obsolete and is no longer enforced by the CLR by default. See http://go.microsoft.com/fwlink/?LinkID=155570 for more information.")]
	[Serializable]
	public sealed class PermissionRequestEvidence : EvidenceBase
	{
		// Token: 0x060029A2 RID: 10658 RVA: 0x00099CE0 File Offset: 0x00097EE0
		public PermissionRequestEvidence(PermissionSet request, PermissionSet optional, PermissionSet denied)
		{
			if (request == null)
			{
				this.m_request = null;
			}
			else
			{
				this.m_request = request.Copy();
			}
			if (optional == null)
			{
				this.m_optional = null;
			}
			else
			{
				this.m_optional = optional.Copy();
			}
			if (denied == null)
			{
				this.m_denied = null;
				return;
			}
			this.m_denied = denied.Copy();
		}

		// Token: 0x1700059F RID: 1439
		// (get) Token: 0x060029A3 RID: 10659 RVA: 0x00099D3A File Offset: 0x00097F3A
		public PermissionSet RequestedPermissions
		{
			get
			{
				return this.m_request;
			}
		}

		// Token: 0x170005A0 RID: 1440
		// (get) Token: 0x060029A4 RID: 10660 RVA: 0x00099D42 File Offset: 0x00097F42
		public PermissionSet OptionalPermissions
		{
			get
			{
				return this.m_optional;
			}
		}

		// Token: 0x170005A1 RID: 1441
		// (get) Token: 0x060029A5 RID: 10661 RVA: 0x00099D4A File Offset: 0x00097F4A
		public PermissionSet DeniedPermissions
		{
			get
			{
				return this.m_denied;
			}
		}

		// Token: 0x060029A6 RID: 10662 RVA: 0x00099D52 File Offset: 0x00097F52
		public override EvidenceBase Clone()
		{
			return this.Copy();
		}

		// Token: 0x060029A7 RID: 10663 RVA: 0x00099D5A File Offset: 0x00097F5A
		public PermissionRequestEvidence Copy()
		{
			return new PermissionRequestEvidence(this.m_request, this.m_optional, this.m_denied);
		}

		// Token: 0x060029A8 RID: 10664 RVA: 0x00099D74 File Offset: 0x00097F74
		internal SecurityElement ToXml()
		{
			SecurityElement securityElement = new SecurityElement("System.Security.Policy.PermissionRequestEvidence");
			securityElement.AddAttribute("version", "1");
			if (this.m_request != null)
			{
				SecurityElement securityElement2 = new SecurityElement("Request");
				securityElement2.AddChild(this.m_request.ToXml());
				securityElement.AddChild(securityElement2);
			}
			if (this.m_optional != null)
			{
				SecurityElement securityElement2 = new SecurityElement("Optional");
				securityElement2.AddChild(this.m_optional.ToXml());
				securityElement.AddChild(securityElement2);
			}
			if (this.m_denied != null)
			{
				SecurityElement securityElement2 = new SecurityElement("Denied");
				securityElement2.AddChild(this.m_denied.ToXml());
				securityElement.AddChild(securityElement2);
			}
			return securityElement;
		}

		// Token: 0x060029A9 RID: 10665 RVA: 0x00099E1E File Offset: 0x0009801E
		public override string ToString()
		{
			return this.ToXml().ToString();
		}

		// Token: 0x040010B4 RID: 4276
		private PermissionSet m_request;

		// Token: 0x040010B5 RID: 4277
		private PermissionSet m_optional;

		// Token: 0x040010B6 RID: 4278
		private PermissionSet m_denied;

		// Token: 0x040010B7 RID: 4279
		private string m_strRequest;

		// Token: 0x040010B8 RID: 4280
		private string m_strOptional;

		// Token: 0x040010B9 RID: 4281
		private string m_strDenied;
	}
}
