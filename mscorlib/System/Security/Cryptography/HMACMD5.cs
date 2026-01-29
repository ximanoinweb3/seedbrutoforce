using System;
using System.Runtime.InteropServices;

namespace System.Security.Cryptography
{
	// Token: 0x02000262 RID: 610
	[ComVisible(true)]
	public class HMACMD5 : HMAC
	{
		// Token: 0x060021B7 RID: 8631 RVA: 0x00077738 File Offset: 0x00075938
		public HMACMD5() : this(Utils.GenerateRandom(64))
		{
		}

		// Token: 0x060021B8 RID: 8632 RVA: 0x00077747 File Offset: 0x00075947
		public HMACMD5(byte[] key)
		{
			this.m_hashName = "MD5";
			this.m_hash1 = new MD5CryptoServiceProvider();
			this.m_hash2 = new MD5CryptoServiceProvider();
			this.HashSizeValue = 128;
			base.InitializeKey(key);
		}
	}
}
