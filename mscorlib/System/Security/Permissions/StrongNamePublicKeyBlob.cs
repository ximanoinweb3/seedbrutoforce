using System;
using System.Runtime.InteropServices;
using System.Security.Util;

namespace System.Security.Permissions
{
	// Token: 0x020002DE RID: 734
	[ComVisible(true)]
	[Serializable]
	public sealed class StrongNamePublicKeyBlob
	{
		// Token: 0x06002642 RID: 9794 RVA: 0x0008AACE File Offset: 0x00088CCE
		internal StrongNamePublicKeyBlob()
		{
		}

		// Token: 0x06002643 RID: 9795 RVA: 0x0008AAD6 File Offset: 0x00088CD6
		public StrongNamePublicKeyBlob(byte[] publicKey)
		{
			if (publicKey == null)
			{
				throw new ArgumentNullException("PublicKey");
			}
			this.PublicKey = new byte[publicKey.Length];
			Array.Copy(publicKey, 0, this.PublicKey, 0, publicKey.Length);
		}

		// Token: 0x06002644 RID: 9796 RVA: 0x0008AB0B File Offset: 0x00088D0B
		internal StrongNamePublicKeyBlob(string publicKey)
		{
			this.PublicKey = Hex.DecodeHexString(publicKey);
		}

		// Token: 0x06002645 RID: 9797 RVA: 0x0008AB20 File Offset: 0x00088D20
		private static bool CompareArrays(byte[] first, byte[] second)
		{
			if (first.Length != second.Length)
			{
				return false;
			}
			int num = first.Length;
			for (int i = 0; i < num; i++)
			{
				if (first[i] != second[i])
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06002646 RID: 9798 RVA: 0x0008AB52 File Offset: 0x00088D52
		internal bool Equals(StrongNamePublicKeyBlob blob)
		{
			return blob != null && StrongNamePublicKeyBlob.CompareArrays(this.PublicKey, blob.PublicKey);
		}

		// Token: 0x06002647 RID: 9799 RVA: 0x0008AB6A File Offset: 0x00088D6A
		public override bool Equals(object obj)
		{
			return obj != null && obj is StrongNamePublicKeyBlob && this.Equals((StrongNamePublicKeyBlob)obj);
		}

		// Token: 0x06002648 RID: 9800 RVA: 0x0008AB88 File Offset: 0x00088D88
		private static int GetByteArrayHashCode(byte[] baData)
		{
			if (baData == null)
			{
				return 0;
			}
			int num = 0;
			for (int i = 0; i < baData.Length; i++)
			{
				num = (num << 8 ^ (int)baData[i] ^ num >> 24);
			}
			return num;
		}

		// Token: 0x06002649 RID: 9801 RVA: 0x0008ABB8 File Offset: 0x00088DB8
		public override int GetHashCode()
		{
			return StrongNamePublicKeyBlob.GetByteArrayHashCode(this.PublicKey);
		}

		// Token: 0x0600264A RID: 9802 RVA: 0x0008ABC5 File Offset: 0x00088DC5
		public override string ToString()
		{
			return Hex.EncodeHexString(this.PublicKey);
		}

		// Token: 0x04000E8E RID: 3726
		internal byte[] PublicKey;
	}
}
