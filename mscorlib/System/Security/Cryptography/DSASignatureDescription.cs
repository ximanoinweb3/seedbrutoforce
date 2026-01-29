using System;

namespace System.Security.Cryptography
{
	// Token: 0x0200029E RID: 670
	internal class DSASignatureDescription : SignatureDescription
	{
		// Token: 0x060023A3 RID: 9123 RVA: 0x0008202E File Offset: 0x0008022E
		public DSASignatureDescription()
		{
			base.KeyAlgorithm = "System.Security.Cryptography.DSACryptoServiceProvider";
			base.DigestAlgorithm = "System.Security.Cryptography.SHA1CryptoServiceProvider";
			base.FormatterAlgorithm = "System.Security.Cryptography.DSASignatureFormatter";
			base.DeformatterAlgorithm = "System.Security.Cryptography.DSASignatureDeformatter";
		}
	}
}
