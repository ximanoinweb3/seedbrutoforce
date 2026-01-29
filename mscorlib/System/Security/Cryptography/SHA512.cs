using System;
using System.Runtime.InteropServices;

namespace System.Security.Cryptography
{
	// Token: 0x02000296 RID: 662
	[ComVisible(true)]
	public abstract class SHA512 : HashAlgorithm
	{
		// Token: 0x0600237A RID: 9082 RVA: 0x00081616 File Offset: 0x0007F816
		protected SHA512()
		{
			this.HashSizeValue = 512;
		}

		// Token: 0x0600237B RID: 9083 RVA: 0x00081629 File Offset: 0x0007F829
		public new static SHA512 Create()
		{
			return SHA512.Create("System.Security.Cryptography.SHA512");
		}

		// Token: 0x0600237C RID: 9084 RVA: 0x00081635 File Offset: 0x0007F835
		public new static SHA512 Create(string hashName)
		{
			return (SHA512)CryptoConfig.CreateFromName(hashName);
		}
	}
}
