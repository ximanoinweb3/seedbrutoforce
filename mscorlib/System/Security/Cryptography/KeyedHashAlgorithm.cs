using System;
using System.Runtime.InteropServices;

namespace System.Security.Cryptography
{
	// Token: 0x0200026D RID: 621
	[ComVisible(true)]
	public abstract class KeyedHashAlgorithm : HashAlgorithm
	{
		// Token: 0x060021FF RID: 8703 RVA: 0x0007839C File Offset: 0x0007659C
		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				if (this.KeyValue != null)
				{
					Array.Clear(this.KeyValue, 0, this.KeyValue.Length);
				}
				this.KeyValue = null;
			}
			base.Dispose(disposing);
		}

		// Token: 0x1700043A RID: 1082
		// (get) Token: 0x06002200 RID: 8704 RVA: 0x000783CB File Offset: 0x000765CB
		// (set) Token: 0x06002201 RID: 8705 RVA: 0x000783DD File Offset: 0x000765DD
		public virtual byte[] Key
		{
			get
			{
				return (byte[])this.KeyValue.Clone();
			}
			set
			{
				if (this.State != 0)
				{
					throw new CryptographicException(Environment.GetResourceString("Cryptography_HashKeySet"));
				}
				this.KeyValue = (byte[])value.Clone();
			}
		}

		// Token: 0x06002202 RID: 8706 RVA: 0x00078408 File Offset: 0x00076608
		public new static KeyedHashAlgorithm Create()
		{
			return KeyedHashAlgorithm.Create("System.Security.Cryptography.KeyedHashAlgorithm");
		}

		// Token: 0x06002203 RID: 8707 RVA: 0x00078414 File Offset: 0x00076614
		public new static KeyedHashAlgorithm Create(string algName)
		{
			return (KeyedHashAlgorithm)CryptoConfig.CreateFromName(algName);
		}

		// Token: 0x04000C59 RID: 3161
		protected byte[] KeyValue;
	}
}
