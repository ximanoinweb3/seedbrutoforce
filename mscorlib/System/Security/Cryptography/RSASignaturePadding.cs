using System;

namespace System.Security.Cryptography
{
	// Token: 0x0200027C RID: 636
	public sealed class RSASignaturePadding : IEquatable<RSASignaturePadding>
	{
		// Token: 0x06002293 RID: 8851 RVA: 0x0007C6CB File Offset: 0x0007A8CB
		private RSASignaturePadding(RSASignaturePaddingMode mode)
		{
			this._mode = mode;
		}

		// Token: 0x17000450 RID: 1104
		// (get) Token: 0x06002294 RID: 8852 RVA: 0x0007C6DA File Offset: 0x0007A8DA
		public static RSASignaturePadding Pkcs1
		{
			get
			{
				return RSASignaturePadding.s_pkcs1;
			}
		}

		// Token: 0x17000451 RID: 1105
		// (get) Token: 0x06002295 RID: 8853 RVA: 0x0007C6E1 File Offset: 0x0007A8E1
		public static RSASignaturePadding Pss
		{
			get
			{
				return RSASignaturePadding.s_pss;
			}
		}

		// Token: 0x17000452 RID: 1106
		// (get) Token: 0x06002296 RID: 8854 RVA: 0x0007C6E8 File Offset: 0x0007A8E8
		public RSASignaturePaddingMode Mode
		{
			get
			{
				return this._mode;
			}
		}

		// Token: 0x06002297 RID: 8855 RVA: 0x0007C6F0 File Offset: 0x0007A8F0
		public override int GetHashCode()
		{
			return this._mode.GetHashCode();
		}

		// Token: 0x06002298 RID: 8856 RVA: 0x0007C711 File Offset: 0x0007A911
		public override bool Equals(object obj)
		{
			return this.Equals(obj as RSASignaturePadding);
		}

		// Token: 0x06002299 RID: 8857 RVA: 0x0007C71F File Offset: 0x0007A91F
		public bool Equals(RSASignaturePadding other)
		{
			return other != null && this._mode == other._mode;
		}

		// Token: 0x0600229A RID: 8858 RVA: 0x0007C73A File Offset: 0x0007A93A
		public static bool operator ==(RSASignaturePadding left, RSASignaturePadding right)
		{
			if (left == null)
			{
				return right == null;
			}
			return left.Equals(right);
		}

		// Token: 0x0600229B RID: 8859 RVA: 0x0007C74B File Offset: 0x0007A94B
		public static bool operator !=(RSASignaturePadding left, RSASignaturePadding right)
		{
			return !(left == right);
		}

		// Token: 0x0600229C RID: 8860 RVA: 0x0007C758 File Offset: 0x0007A958
		public override string ToString()
		{
			return this._mode.ToString();
		}

		// Token: 0x04000C8D RID: 3213
		private static readonly RSASignaturePadding s_pkcs1 = new RSASignaturePadding(RSASignaturePaddingMode.Pkcs1);

		// Token: 0x04000C8E RID: 3214
		private static readonly RSASignaturePadding s_pss = new RSASignaturePadding(RSASignaturePaddingMode.Pss);

		// Token: 0x04000C8F RID: 3215
		private readonly RSASignaturePaddingMode _mode;
	}
}
