using System;
using System.Runtime.InteropServices;

namespace System.Security.Cryptography
{
	// Token: 0x02000267 RID: 615
	[ComVisible(true)]
	public class HMACSHA512 : HMAC
	{
		// Token: 0x060021C5 RID: 8645 RVA: 0x00077A40 File Offset: 0x00075C40
		public HMACSHA512() : this(Utils.GenerateRandom(128))
		{
		}

		// Token: 0x060021C6 RID: 8646 RVA: 0x00077A54 File Offset: 0x00075C54
		[SecuritySafeCritical]
		public HMACSHA512(byte[] key)
		{
			this.m_hashName = "SHA512";
			this.m_hash1 = HMAC.GetHashAlgorithmWithFipsFallback(() => new SHA512Managed(), () => HashAlgorithm.Create("System.Security.Cryptography.SHA512CryptoServiceProvider"));
			this.m_hash2 = HMAC.GetHashAlgorithmWithFipsFallback(() => new SHA512Managed(), () => HashAlgorithm.Create("System.Security.Cryptography.SHA512CryptoServiceProvider"));
			this.HashSizeValue = 512;
			base.BlockSizeValue = this.BlockSize;
			base.InitializeKey(key);
		}

		// Token: 0x1700041E RID: 1054
		// (get) Token: 0x060021C7 RID: 8647 RVA: 0x00077B2D File Offset: 0x00075D2D
		private int BlockSize
		{
			get
			{
				if (!this.m_useLegacyBlockSize)
				{
					return 128;
				}
				return 64;
			}
		}

		// Token: 0x1700041F RID: 1055
		// (get) Token: 0x060021C8 RID: 8648 RVA: 0x00077B3F File Offset: 0x00075D3F
		// (set) Token: 0x060021C9 RID: 8649 RVA: 0x00077B47 File Offset: 0x00075D47
		public bool ProduceLegacyHmacValues
		{
			get
			{
				return this.m_useLegacyBlockSize;
			}
			set
			{
				this.m_useLegacyBlockSize = value;
				base.BlockSizeValue = this.BlockSize;
				base.InitializeKey(this.KeyValue);
			}
		}

		// Token: 0x04000C4E RID: 3150
		private bool m_useLegacyBlockSize = Utils._ProduceLegacyHmacValues();
	}
}
