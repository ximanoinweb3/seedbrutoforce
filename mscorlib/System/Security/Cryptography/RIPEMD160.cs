using System;
using System.Runtime.InteropServices;

namespace System.Security.Cryptography
{
	// Token: 0x02000278 RID: 632
	[ComVisible(true)]
	public abstract class RIPEMD160 : HashAlgorithm
	{
		// Token: 0x06002268 RID: 8808 RVA: 0x00079C0C File Offset: 0x00077E0C
		protected RIPEMD160()
		{
			this.HashSizeValue = 160;
		}

		// Token: 0x06002269 RID: 8809 RVA: 0x00079C1F File Offset: 0x00077E1F
		public new static RIPEMD160 Create()
		{
			return RIPEMD160.Create("System.Security.Cryptography.RIPEMD160");
		}

		// Token: 0x0600226A RID: 8810 RVA: 0x00079C2B File Offset: 0x00077E2B
		public new static RIPEMD160 Create(string hashName)
		{
			return (RIPEMD160)CryptoConfig.CreateFromName(hashName);
		}
	}
}
