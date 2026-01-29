using System;
using System.Runtime.InteropServices;

namespace System.Security.Cryptography
{
	// Token: 0x0200024C RID: 588
	[ComVisible(true)]
	public abstract class AsymmetricSignatureDeformatter
	{
		// Token: 0x060020E8 RID: 8424
		public abstract void SetKey(AsymmetricAlgorithm key);

		// Token: 0x060020E9 RID: 8425
		public abstract void SetHashAlgorithm(string strName);

		// Token: 0x060020EA RID: 8426 RVA: 0x00072CA5 File Offset: 0x00070EA5
		public virtual bool VerifySignature(HashAlgorithm hash, byte[] rgbSignature)
		{
			if (hash == null)
			{
				throw new ArgumentNullException("hash");
			}
			this.SetHashAlgorithm(hash.ToString());
			return this.VerifySignature(hash.Hash, rgbSignature);
		}

		// Token: 0x060020EB RID: 8427
		public abstract bool VerifySignature(byte[] rgbHash, byte[] rgbSignature);
	}
}
