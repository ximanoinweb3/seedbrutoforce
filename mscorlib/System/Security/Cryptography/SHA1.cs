using System;
using System.Runtime.InteropServices;

namespace System.Security.Cryptography
{
	// Token: 0x0200028F RID: 655
	[ComVisible(true)]
	public abstract class SHA1 : HashAlgorithm
	{
		// Token: 0x0600233E RID: 9022 RVA: 0x0007FCE1 File Offset: 0x0007DEE1
		protected SHA1()
		{
			this.HashSizeValue = 160;
		}

		// Token: 0x0600233F RID: 9023 RVA: 0x0007FCF4 File Offset: 0x0007DEF4
		public new static SHA1 Create()
		{
			return SHA1.Create("System.Security.Cryptography.SHA1");
		}

		// Token: 0x06002340 RID: 9024 RVA: 0x0007FD00 File Offset: 0x0007DF00
		public new static SHA1 Create(string hashName)
		{
			return (SHA1)CryptoConfig.CreateFromName(hashName);
		}
	}
}
