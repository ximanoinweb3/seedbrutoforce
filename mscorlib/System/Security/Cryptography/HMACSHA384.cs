using System;
using System.Runtime.InteropServices;

namespace System.Security.Cryptography
{
	// Token: 0x02000266 RID: 614
	[ComVisible(true)]
	public class HMACSHA384 : HMAC
	{
		// Token: 0x060021C0 RID: 8640 RVA: 0x0007791A File Offset: 0x00075B1A
		public HMACSHA384() : this(Utils.GenerateRandom(128))
		{
		}

		// Token: 0x060021C1 RID: 8641 RVA: 0x0007792C File Offset: 0x00075B2C
		[SecuritySafeCritical]
		public HMACSHA384(byte[] key)
		{
			this.m_hashName = "SHA384";
			this.m_hash1 = HMAC.GetHashAlgorithmWithFipsFallback(() => new SHA384Managed(), () => HashAlgorithm.Create("System.Security.Cryptography.SHA384CryptoServiceProvider"));
			this.m_hash2 = HMAC.GetHashAlgorithmWithFipsFallback(() => new SHA384Managed(), () => HashAlgorithm.Create("System.Security.Cryptography.SHA384CryptoServiceProvider"));
			this.HashSizeValue = 384;
			base.BlockSizeValue = this.BlockSize;
			base.InitializeKey(key);
		}

		// Token: 0x1700041C RID: 1052
		// (get) Token: 0x060021C2 RID: 8642 RVA: 0x00077A05 File Offset: 0x00075C05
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

		// Token: 0x1700041D RID: 1053
		// (get) Token: 0x060021C3 RID: 8643 RVA: 0x00077A17 File Offset: 0x00075C17
		// (set) Token: 0x060021C4 RID: 8644 RVA: 0x00077A1F File Offset: 0x00075C1F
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

		// Token: 0x04000C4D RID: 3149
		private bool m_useLegacyBlockSize = Utils._ProduceLegacyHmacValues();
	}
}
