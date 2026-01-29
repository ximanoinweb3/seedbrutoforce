using System;
using System.Runtime.InteropServices;

namespace System.Security.Cryptography
{
	// Token: 0x02000284 RID: 644
	[ComVisible(true)]
	public class RSAPKCS1KeyExchangeDeformatter : AsymmetricKeyExchangeDeformatter
	{
		// Token: 0x060022F0 RID: 8944 RVA: 0x0007D744 File Offset: 0x0007B944
		public RSAPKCS1KeyExchangeDeformatter()
		{
		}

		// Token: 0x060022F1 RID: 8945 RVA: 0x0007D74C File Offset: 0x0007B94C
		public RSAPKCS1KeyExchangeDeformatter(AsymmetricAlgorithm key)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			this._rsaKey = (RSA)key;
		}

		// Token: 0x17000467 RID: 1127
		// (get) Token: 0x060022F2 RID: 8946 RVA: 0x0007D76E File Offset: 0x0007B96E
		// (set) Token: 0x060022F3 RID: 8947 RVA: 0x0007D776 File Offset: 0x0007B976
		public RandomNumberGenerator RNG
		{
			get
			{
				return this.RngValue;
			}
			set
			{
				this.RngValue = value;
			}
		}

		// Token: 0x17000468 RID: 1128
		// (get) Token: 0x060022F4 RID: 8948 RVA: 0x0007D77F File Offset: 0x0007B97F
		// (set) Token: 0x060022F5 RID: 8949 RVA: 0x0007D782 File Offset: 0x0007B982
		public override string Parameters
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		// Token: 0x060022F6 RID: 8950 RVA: 0x0007D784 File Offset: 0x0007B984
		public override byte[] DecryptKeyExchange(byte[] rgbIn)
		{
			if (this._rsaKey == null)
			{
				throw new CryptographicUnexpectedOperationException(Environment.GetResourceString("Cryptography_MissingKey"));
			}
			byte[] array;
			if (this.OverridesDecrypt)
			{
				array = this._rsaKey.Decrypt(rgbIn, RSAEncryptionPadding.Pkcs1);
			}
			else
			{
				byte[] array2 = this._rsaKey.DecryptValue(rgbIn);
				int num = 2;
				while (num < array2.Length && array2[num] != 0)
				{
					num++;
				}
				if (num >= array2.Length)
				{
					throw new CryptographicUnexpectedOperationException(Environment.GetResourceString("Cryptography_PKCS1Decoding"));
				}
				num++;
				array = new byte[array2.Length - num];
				Buffer.InternalBlockCopy(array2, num, array, 0, array.Length);
			}
			return array;
		}

		// Token: 0x060022F7 RID: 8951 RVA: 0x0007D817 File Offset: 0x0007BA17
		public override void SetKey(AsymmetricAlgorithm key)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			this._rsaKey = (RSA)key;
			this._rsaOverridesDecrypt = null;
		}

		// Token: 0x17000469 RID: 1129
		// (get) Token: 0x060022F8 RID: 8952 RVA: 0x0007D840 File Offset: 0x0007BA40
		private bool OverridesDecrypt
		{
			get
			{
				if (this._rsaOverridesDecrypt == null)
				{
					this._rsaOverridesDecrypt = new bool?(Utils.DoesRsaKeyOverride(this._rsaKey, "Decrypt", new Type[]
					{
						typeof(byte[]),
						typeof(RSAEncryptionPadding)
					}));
				}
				return this._rsaOverridesDecrypt.Value;
			}
		}

		// Token: 0x04000CB1 RID: 3249
		private RSA _rsaKey;

		// Token: 0x04000CB2 RID: 3250
		private bool? _rsaOverridesDecrypt;

		// Token: 0x04000CB3 RID: 3251
		private RandomNumberGenerator RngValue;
	}
}
