using System;
using System.Runtime.InteropServices;

namespace System.Security.Cryptography
{
	// Token: 0x02000292 RID: 658
	[ComVisible(true)]
	public abstract class SHA256 : HashAlgorithm
	{
		// Token: 0x06002350 RID: 9040 RVA: 0x000805E4 File Offset: 0x0007E7E4
		protected SHA256()
		{
			this.HashSizeValue = 256;
		}

		// Token: 0x06002351 RID: 9041 RVA: 0x000805F7 File Offset: 0x0007E7F7
		public new static SHA256 Create()
		{
			return SHA256.Create("System.Security.Cryptography.SHA256");
		}

		// Token: 0x06002352 RID: 9042 RVA: 0x00080603 File Offset: 0x0007E803
		public new static SHA256 Create(string hashName)
		{
			return (SHA256)CryptoConfig.CreateFromName(hashName);
		}
	}
}
