using System;
using System.Runtime.InteropServices;

namespace System.Security.Cryptography
{
	// Token: 0x0200026C RID: 620
	[ComVisible(true)]
	public interface ICspAsymmetricAlgorithm
	{
		// Token: 0x17000439 RID: 1081
		// (get) Token: 0x060021FB RID: 8699
		CspKeyContainerInfo CspKeyContainerInfo { get; }

		// Token: 0x060021FC RID: 8700
		byte[] ExportCspBlob(bool includePrivateParameters);

		// Token: 0x060021FD RID: 8701
		void ImportCspBlob(byte[] rawData);
	}
}
