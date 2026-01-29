using System;

namespace System.Security.Cryptography
{
	// Token: 0x02000280 RID: 640
	public sealed class RSAEncryptionPadding : IEquatable<RSAEncryptionPadding>
	{
		// Token: 0x1700045A RID: 1114
		// (get) Token: 0x060022CD RID: 8909 RVA: 0x0007D351 File Offset: 0x0007B551
		public static RSAEncryptionPadding Pkcs1
		{
			get
			{
				return RSAEncryptionPadding.s_pkcs1;
			}
		}

		// Token: 0x1700045B RID: 1115
		// (get) Token: 0x060022CE RID: 8910 RVA: 0x0007D358 File Offset: 0x0007B558
		public static RSAEncryptionPadding OaepSHA1
		{
			get
			{
				return RSAEncryptionPadding.s_oaepSHA1;
			}
		}

		// Token: 0x1700045C RID: 1116
		// (get) Token: 0x060022CF RID: 8911 RVA: 0x0007D35F File Offset: 0x0007B55F
		public static RSAEncryptionPadding OaepSHA256
		{
			get
			{
				return RSAEncryptionPadding.s_oaepSHA256;
			}
		}

		// Token: 0x1700045D RID: 1117
		// (get) Token: 0x060022D0 RID: 8912 RVA: 0x0007D366 File Offset: 0x0007B566
		public static RSAEncryptionPadding OaepSHA384
		{
			get
			{
				return RSAEncryptionPadding.s_oaepSHA384;
			}
		}

		// Token: 0x1700045E RID: 1118
		// (get) Token: 0x060022D1 RID: 8913 RVA: 0x0007D36D File Offset: 0x0007B56D
		public static RSAEncryptionPadding OaepSHA512
		{
			get
			{
				return RSAEncryptionPadding.s_oaepSHA512;
			}
		}

		// Token: 0x060022D2 RID: 8914 RVA: 0x0007D374 File Offset: 0x0007B574
		private RSAEncryptionPadding(RSAEncryptionPaddingMode mode, HashAlgorithmName oaepHashAlgorithm)
		{
			this._mode = mode;
			this._oaepHashAlgorithm = oaepHashAlgorithm;
		}

		// Token: 0x060022D3 RID: 8915 RVA: 0x0007D38A File Offset: 0x0007B58A
		public static RSAEncryptionPadding CreateOaep(HashAlgorithmName hashAlgorithm)
		{
			if (string.IsNullOrEmpty(hashAlgorithm.Name))
			{
				throw new ArgumentException(Environment.GetResourceString("Cryptography_HashAlgorithmNameNullOrEmpty"), "hashAlgorithm");
			}
			return new RSAEncryptionPadding(RSAEncryptionPaddingMode.Oaep, hashAlgorithm);
		}

		// Token: 0x1700045F RID: 1119
		// (get) Token: 0x060022D4 RID: 8916 RVA: 0x0007D3B6 File Offset: 0x0007B5B6
		public RSAEncryptionPaddingMode Mode
		{
			get
			{
				return this._mode;
			}
		}

		// Token: 0x17000460 RID: 1120
		// (get) Token: 0x060022D5 RID: 8917 RVA: 0x0007D3BE File Offset: 0x0007B5BE
		public HashAlgorithmName OaepHashAlgorithm
		{
			get
			{
				return this._oaepHashAlgorithm;
			}
		}

		// Token: 0x060022D6 RID: 8918 RVA: 0x0007D3C6 File Offset: 0x0007B5C6
		public override int GetHashCode()
		{
			return RSAEncryptionPadding.CombineHashCodes(this._mode.GetHashCode(), this._oaepHashAlgorithm.GetHashCode());
		}

		// Token: 0x060022D7 RID: 8919 RVA: 0x0007D3EF File Offset: 0x0007B5EF
		private static int CombineHashCodes(int h1, int h2)
		{
			return (h1 << 5) + h1 ^ h2;
		}

		// Token: 0x060022D8 RID: 8920 RVA: 0x0007D3F8 File Offset: 0x0007B5F8
		public override bool Equals(object obj)
		{
			return this.Equals(obj as RSAEncryptionPadding);
		}

		// Token: 0x060022D9 RID: 8921 RVA: 0x0007D406 File Offset: 0x0007B606
		public bool Equals(RSAEncryptionPadding other)
		{
			return other != null && this._mode == other._mode && this._oaepHashAlgorithm == other._oaepHashAlgorithm;
		}

		// Token: 0x060022DA RID: 8922 RVA: 0x0007D432 File Offset: 0x0007B632
		public static bool operator ==(RSAEncryptionPadding left, RSAEncryptionPadding right)
		{
			if (left == null)
			{
				return right == null;
			}
			return left.Equals(right);
		}

		// Token: 0x060022DB RID: 8923 RVA: 0x0007D443 File Offset: 0x0007B643
		public static bool operator !=(RSAEncryptionPadding left, RSAEncryptionPadding right)
		{
			return !(left == right);
		}

		// Token: 0x060022DC RID: 8924 RVA: 0x0007D44F File Offset: 0x0007B64F
		public override string ToString()
		{
			return this._mode.ToString() + this._oaepHashAlgorithm.Name;
		}

		// Token: 0x04000CA1 RID: 3233
		private static readonly RSAEncryptionPadding s_pkcs1 = new RSAEncryptionPadding(RSAEncryptionPaddingMode.Pkcs1, default(HashAlgorithmName));

		// Token: 0x04000CA2 RID: 3234
		private static readonly RSAEncryptionPadding s_oaepSHA1 = RSAEncryptionPadding.CreateOaep(HashAlgorithmName.SHA1);

		// Token: 0x04000CA3 RID: 3235
		private static readonly RSAEncryptionPadding s_oaepSHA256 = RSAEncryptionPadding.CreateOaep(HashAlgorithmName.SHA256);

		// Token: 0x04000CA4 RID: 3236
		private static readonly RSAEncryptionPadding s_oaepSHA384 = RSAEncryptionPadding.CreateOaep(HashAlgorithmName.SHA384);

		// Token: 0x04000CA5 RID: 3237
		private static readonly RSAEncryptionPadding s_oaepSHA512 = RSAEncryptionPadding.CreateOaep(HashAlgorithmName.SHA512);

		// Token: 0x04000CA6 RID: 3238
		private RSAEncryptionPaddingMode _mode;

		// Token: 0x04000CA7 RID: 3239
		private HashAlgorithmName _oaepHashAlgorithm;
	}
}
