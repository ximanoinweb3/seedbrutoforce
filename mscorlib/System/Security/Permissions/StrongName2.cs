using System;
using System.Security.Policy;

namespace System.Security.Permissions
{
	// Token: 0x020002DC RID: 732
	[Serializable]
	internal sealed class StrongName2
	{
		// Token: 0x0600262D RID: 9773 RVA: 0x0008A05D File Offset: 0x0008825D
		public StrongName2(StrongNamePublicKeyBlob publicKeyBlob, string name, Version version)
		{
			this.m_publicKeyBlob = publicKeyBlob;
			this.m_name = name;
			this.m_version = version;
		}

		// Token: 0x0600262E RID: 9774 RVA: 0x0008A07A File Offset: 0x0008827A
		public StrongName2 Copy()
		{
			return new StrongName2(this.m_publicKeyBlob, this.m_name, this.m_version);
		}

		// Token: 0x0600262F RID: 9775 RVA: 0x0008A094 File Offset: 0x00088294
		public bool IsSubsetOf(StrongName2 target)
		{
			return this.m_publicKeyBlob == null || (this.m_publicKeyBlob.Equals(target.m_publicKeyBlob) && (this.m_name == null || (target.m_name != null && StrongName.CompareNames(target.m_name, this.m_name))) && (this.m_version == null || (target.m_version != null && target.m_version.CompareTo(this.m_version) == 0)));
		}

		// Token: 0x06002630 RID: 9776 RVA: 0x0008A10B File Offset: 0x0008830B
		public StrongName2 Intersect(StrongName2 target)
		{
			if (target.IsSubsetOf(this))
			{
				return target.Copy();
			}
			if (this.IsSubsetOf(target))
			{
				return this.Copy();
			}
			return null;
		}

		// Token: 0x06002631 RID: 9777 RVA: 0x0008A12E File Offset: 0x0008832E
		public bool Equals(StrongName2 target)
		{
			return target.IsSubsetOf(this) && this.IsSubsetOf(target);
		}

		// Token: 0x04000E89 RID: 3721
		public StrongNamePublicKeyBlob m_publicKeyBlob;

		// Token: 0x04000E8A RID: 3722
		public string m_name;

		// Token: 0x04000E8B RID: 3723
		public Version m_version;
	}
}
