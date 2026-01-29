using System;
using System.Runtime.InteropServices;

namespace System.Security.Cryptography
{
	// Token: 0x02000294 RID: 660
	[ComVisible(true)]
	public abstract class SHA384 : HashAlgorithm
	{
		// Token: 0x06002365 RID: 9061 RVA: 0x00080DDA File Offset: 0x0007EFDA
		protected SHA384()
		{
			this.HashSizeValue = 384;
		}

		// Token: 0x06002366 RID: 9062 RVA: 0x00080DED File Offset: 0x0007EFED
		public new static SHA384 Create()
		{
			return SHA384.Create("System.Security.Cryptography.SHA384");
		}

		// Token: 0x06002367 RID: 9063 RVA: 0x00080DF9 File Offset: 0x0007EFF9
		public new static SHA384 Create(string hashName)
		{
			return (SHA384)CryptoConfig.CreateFromName(hashName);
		}
	}
}
