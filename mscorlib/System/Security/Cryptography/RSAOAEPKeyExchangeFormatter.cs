using System;
using System.Runtime.InteropServices;

namespace System.Security.Cryptography
{
	// Token: 0x02000283 RID: 643
	[ComVisible(true)]
	public class RSAOAEPKeyExchangeFormatter : AsymmetricKeyExchangeFormatter
	{
		// Token: 0x060022E5 RID: 8933 RVA: 0x0007D5E0 File Offset: 0x0007B7E0
		public RSAOAEPKeyExchangeFormatter()
		{
		}

		// Token: 0x060022E6 RID: 8934 RVA: 0x0007D5E8 File Offset: 0x0007B7E8
		public RSAOAEPKeyExchangeFormatter(AsymmetricAlgorithm key)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			this._rsaKey = (RSA)key;
		}

		// Token: 0x17000463 RID: 1123
		// (get) Token: 0x060022E7 RID: 8935 RVA: 0x0007D60A File Offset: 0x0007B80A
		// (set) Token: 0x060022E8 RID: 8936 RVA: 0x0007D626 File Offset: 0x0007B826
		public byte[] Parameter
		{
			get
			{
				if (this.ParameterValue != null)
				{
					return (byte[])this.ParameterValue.Clone();
				}
				return null;
			}
			set
			{
				if (value != null)
				{
					this.ParameterValue = (byte[])value.Clone();
					return;
				}
				this.ParameterValue = null;
			}
		}

		// Token: 0x17000464 RID: 1124
		// (get) Token: 0x060022E9 RID: 8937 RVA: 0x0007D644 File Offset: 0x0007B844
		public override string Parameters
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000465 RID: 1125
		// (get) Token: 0x060022EA RID: 8938 RVA: 0x0007D647 File Offset: 0x0007B847
		// (set) Token: 0x060022EB RID: 8939 RVA: 0x0007D64F File Offset: 0x0007B84F
		public RandomNumberGenerator Rng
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

		// Token: 0x060022EC RID: 8940 RVA: 0x0007D658 File Offset: 0x0007B858
		public override void SetKey(AsymmetricAlgorithm key)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			this._rsaKey = (RSA)key;
			this._rsaOverridesEncrypt = null;
		}

		// Token: 0x060022ED RID: 8941 RVA: 0x0007D680 File Offset: 0x0007B880
		[SecuritySafeCritical]
		public override byte[] CreateKeyExchange(byte[] rgbData)
		{
			if (this._rsaKey == null)
			{
				throw new CryptographicUnexpectedOperationException(Environment.GetResourceString("Cryptography_MissingKey"));
			}
			if (this.OverridesEncrypt)
			{
				return this._rsaKey.Encrypt(rgbData, RSAEncryptionPadding.OaepSHA1);
			}
			return Utils.RsaOaepEncrypt(this._rsaKey, SHA1.Create(), new PKCS1MaskGenerationMethod(), RandomNumberGenerator.Create(), rgbData);
		}

		// Token: 0x060022EE RID: 8942 RVA: 0x0007D6DA File Offset: 0x0007B8DA
		public override byte[] CreateKeyExchange(byte[] rgbData, Type symAlgType)
		{
			return this.CreateKeyExchange(rgbData);
		}

		// Token: 0x17000466 RID: 1126
		// (get) Token: 0x060022EF RID: 8943 RVA: 0x0007D6E4 File Offset: 0x0007B8E4
		private bool OverridesEncrypt
		{
			get
			{
				if (this._rsaOverridesEncrypt == null)
				{
					this._rsaOverridesEncrypt = new bool?(Utils.DoesRsaKeyOverride(this._rsaKey, "Encrypt", new Type[]
					{
						typeof(byte[]),
						typeof(RSAEncryptionPadding)
					}));
				}
				return this._rsaOverridesEncrypt.Value;
			}
		}

		// Token: 0x04000CAD RID: 3245
		private byte[] ParameterValue;

		// Token: 0x04000CAE RID: 3246
		private RSA _rsaKey;

		// Token: 0x04000CAF RID: 3247
		private bool? _rsaOverridesEncrypt;

		// Token: 0x04000CB0 RID: 3248
		private RandomNumberGenerator RngValue;
	}
}
