using System;
using System.Runtime.InteropServices;

namespace System.Security.Cryptography
{
	// Token: 0x02000298 RID: 664
	[ComVisible(true)]
	public class SignatureDescription
	{
		// Token: 0x0600238F RID: 9103 RVA: 0x00081E52 File Offset: 0x00080052
		public SignatureDescription()
		{
		}

		// Token: 0x06002390 RID: 9104 RVA: 0x00081E5C File Offset: 0x0008005C
		public SignatureDescription(SecurityElement el)
		{
			if (el == null)
			{
				throw new ArgumentNullException("el");
			}
			this._strKey = el.SearchForTextOfTag("Key");
			this._strDigest = el.SearchForTextOfTag("Digest");
			this._strFormatter = el.SearchForTextOfTag("Formatter");
			this._strDeformatter = el.SearchForTextOfTag("Deformatter");
		}

		// Token: 0x17000477 RID: 1143
		// (get) Token: 0x06002391 RID: 9105 RVA: 0x00081EC1 File Offset: 0x000800C1
		// (set) Token: 0x06002392 RID: 9106 RVA: 0x00081EC9 File Offset: 0x000800C9
		public string KeyAlgorithm
		{
			get
			{
				return this._strKey;
			}
			set
			{
				this._strKey = value;
			}
		}

		// Token: 0x17000478 RID: 1144
		// (get) Token: 0x06002393 RID: 9107 RVA: 0x00081ED2 File Offset: 0x000800D2
		// (set) Token: 0x06002394 RID: 9108 RVA: 0x00081EDA File Offset: 0x000800DA
		public string DigestAlgorithm
		{
			get
			{
				return this._strDigest;
			}
			set
			{
				this._strDigest = value;
			}
		}

		// Token: 0x17000479 RID: 1145
		// (get) Token: 0x06002395 RID: 9109 RVA: 0x00081EE3 File Offset: 0x000800E3
		// (set) Token: 0x06002396 RID: 9110 RVA: 0x00081EEB File Offset: 0x000800EB
		public string FormatterAlgorithm
		{
			get
			{
				return this._strFormatter;
			}
			set
			{
				this._strFormatter = value;
			}
		}

		// Token: 0x1700047A RID: 1146
		// (get) Token: 0x06002397 RID: 9111 RVA: 0x00081EF4 File Offset: 0x000800F4
		// (set) Token: 0x06002398 RID: 9112 RVA: 0x00081EFC File Offset: 0x000800FC
		public string DeformatterAlgorithm
		{
			get
			{
				return this._strDeformatter;
			}
			set
			{
				this._strDeformatter = value;
			}
		}

		// Token: 0x06002399 RID: 9113 RVA: 0x00081F08 File Offset: 0x00080108
		public virtual AsymmetricSignatureDeformatter CreateDeformatter(AsymmetricAlgorithm key)
		{
			AsymmetricSignatureDeformatter asymmetricSignatureDeformatter = (AsymmetricSignatureDeformatter)CryptoConfig.CreateFromName(this._strDeformatter);
			asymmetricSignatureDeformatter.SetKey(key);
			return asymmetricSignatureDeformatter;
		}

		// Token: 0x0600239A RID: 9114 RVA: 0x00081F30 File Offset: 0x00080130
		public virtual AsymmetricSignatureFormatter CreateFormatter(AsymmetricAlgorithm key)
		{
			AsymmetricSignatureFormatter asymmetricSignatureFormatter = (AsymmetricSignatureFormatter)CryptoConfig.CreateFromName(this._strFormatter);
			asymmetricSignatureFormatter.SetKey(key);
			return asymmetricSignatureFormatter;
		}

		// Token: 0x0600239B RID: 9115 RVA: 0x00081F56 File Offset: 0x00080156
		public virtual HashAlgorithm CreateDigest()
		{
			return (HashAlgorithm)CryptoConfig.CreateFromName(this._strDigest);
		}

		// Token: 0x04000CF2 RID: 3314
		private string _strKey;

		// Token: 0x04000CF3 RID: 3315
		private string _strDigest;

		// Token: 0x04000CF4 RID: 3316
		private string _strFormatter;

		// Token: 0x04000CF5 RID: 3317
		private string _strDeformatter;
	}
}
