using System;
using System.Runtime.InteropServices;

namespace System.Security.Cryptography
{
	// Token: 0x02000264 RID: 612
	[ComVisible(true)]
	public class HMACSHA1 : HMAC
	{
		// Token: 0x060021BB RID: 8635 RVA: 0x000777CC File Offset: 0x000759CC
		public HMACSHA1() : this(Utils.GenerateRandom(64))
		{
		}

		// Token: 0x060021BC RID: 8636 RVA: 0x000777DB File Offset: 0x000759DB
		public HMACSHA1(byte[] key) : this(key, false)
		{
		}

		// Token: 0x060021BD RID: 8637 RVA: 0x000777E8 File Offset: 0x000759E8
		public HMACSHA1(byte[] key, bool useManagedSha1)
		{
			this.m_hashName = "SHA1";
			if (useManagedSha1)
			{
				this.m_hash1 = new SHA1Managed();
				this.m_hash2 = new SHA1Managed();
			}
			else
			{
				this.m_hash1 = new SHA1CryptoServiceProvider();
				this.m_hash2 = new SHA1CryptoServiceProvider();
			}
			this.HashSizeValue = 160;
			base.InitializeKey(key);
		}
	}
}
