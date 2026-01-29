using System;
using System.Runtime.InteropServices;

namespace System.Security.Cryptography
{
	// Token: 0x02000282 RID: 642
	[ComVisible(true)]
	public class RSAOAEPKeyExchangeDeformatter : AsymmetricKeyExchangeDeformatter
	{
		// Token: 0x060022DE RID: 8926 RVA: 0x0007D4D1 File Offset: 0x0007B6D1
		public RSAOAEPKeyExchangeDeformatter()
		{
		}

		// Token: 0x060022DF RID: 8927 RVA: 0x0007D4D9 File Offset: 0x0007B6D9
		public RSAOAEPKeyExchangeDeformatter(AsymmetricAlgorithm key)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			this._rsaKey = (RSA)key;
		}

		// Token: 0x17000461 RID: 1121
		// (get) Token: 0x060022E0 RID: 8928 RVA: 0x0007D4FB File Offset: 0x0007B6FB
		// (set) Token: 0x060022E1 RID: 8929 RVA: 0x0007D4FE File Offset: 0x0007B6FE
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

		// Token: 0x060022E2 RID: 8930 RVA: 0x0007D500 File Offset: 0x0007B700
		[SecuritySafeCritical]
		public override byte[] DecryptKeyExchange(byte[] rgbData)
		{
			if (this._rsaKey == null)
			{
				throw new CryptographicUnexpectedOperationException(Environment.GetResourceString("Cryptography_MissingKey"));
			}
			if (this.OverridesDecrypt)
			{
				return this._rsaKey.Decrypt(rgbData, RSAEncryptionPadding.OaepSHA1);
			}
			return Utils.RsaOaepDecrypt(this._rsaKey, SHA1.Create(), new PKCS1MaskGenerationMethod(), rgbData);
		}

		// Token: 0x060022E3 RID: 8931 RVA: 0x0007D555 File Offset: 0x0007B755
		public override void SetKey(AsymmetricAlgorithm key)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			this._rsaKey = (RSA)key;
			this._rsaOverridesDecrypt = null;
		}

		// Token: 0x17000462 RID: 1122
		// (get) Token: 0x060022E4 RID: 8932 RVA: 0x0007D580 File Offset: 0x0007B780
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

		// Token: 0x04000CAB RID: 3243
		private RSA _rsaKey;

		// Token: 0x04000CAC RID: 3244
		private bool? _rsaOverridesDecrypt;
	}
}
