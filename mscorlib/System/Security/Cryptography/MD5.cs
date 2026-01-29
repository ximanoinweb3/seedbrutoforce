using System;
using System.Runtime.InteropServices;

namespace System.Security.Cryptography
{
	// Token: 0x02000270 RID: 624
	[ComVisible(true)]
	public abstract class MD5 : HashAlgorithm
	{
		// Token: 0x0600221C RID: 8732 RVA: 0x00078921 File Offset: 0x00076B21
		protected MD5()
		{
			this.HashSizeValue = 128;
		}

		// Token: 0x0600221D RID: 8733 RVA: 0x00078934 File Offset: 0x00076B34
		public new static MD5 Create()
		{
			return MD5.Create("System.Security.Cryptography.MD5");
		}

		// Token: 0x0600221E RID: 8734 RVA: 0x00078940 File Offset: 0x00076B40
		public new static MD5 Create(string algName)
		{
			return (MD5)CryptoConfig.CreateFromName(algName);
		}
	}
}
