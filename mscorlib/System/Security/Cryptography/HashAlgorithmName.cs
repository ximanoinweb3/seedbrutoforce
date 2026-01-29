using System;

namespace System.Security.Cryptography
{
	// Token: 0x02000269 RID: 617
	public struct HashAlgorithmName : IEquatable<HashAlgorithmName>
	{
		// Token: 0x17000426 RID: 1062
		// (get) Token: 0x060021DE RID: 8670 RVA: 0x00077ED8 File Offset: 0x000760D8
		public static HashAlgorithmName MD5
		{
			get
			{
				return new HashAlgorithmName("MD5");
			}
		}

		// Token: 0x17000427 RID: 1063
		// (get) Token: 0x060021DF RID: 8671 RVA: 0x00077EE4 File Offset: 0x000760E4
		public static HashAlgorithmName SHA1
		{
			get
			{
				return new HashAlgorithmName("SHA1");
			}
		}

		// Token: 0x17000428 RID: 1064
		// (get) Token: 0x060021E0 RID: 8672 RVA: 0x00077EF0 File Offset: 0x000760F0
		public static HashAlgorithmName SHA256
		{
			get
			{
				return new HashAlgorithmName("SHA256");
			}
		}

		// Token: 0x17000429 RID: 1065
		// (get) Token: 0x060021E1 RID: 8673 RVA: 0x00077EFC File Offset: 0x000760FC
		public static HashAlgorithmName SHA384
		{
			get
			{
				return new HashAlgorithmName("SHA384");
			}
		}

		// Token: 0x1700042A RID: 1066
		// (get) Token: 0x060021E2 RID: 8674 RVA: 0x00077F08 File Offset: 0x00076108
		public static HashAlgorithmName SHA512
		{
			get
			{
				return new HashAlgorithmName("SHA512");
			}
		}

		// Token: 0x060021E3 RID: 8675 RVA: 0x00077F14 File Offset: 0x00076114
		public HashAlgorithmName(string name)
		{
			this._name = name;
		}

		// Token: 0x1700042B RID: 1067
		// (get) Token: 0x060021E4 RID: 8676 RVA: 0x00077F1D File Offset: 0x0007611D
		public string Name
		{
			get
			{
				return this._name;
			}
		}

		// Token: 0x060021E5 RID: 8677 RVA: 0x00077F25 File Offset: 0x00076125
		public override string ToString()
		{
			return this._name ?? string.Empty;
		}

		// Token: 0x060021E6 RID: 8678 RVA: 0x00077F36 File Offset: 0x00076136
		public override bool Equals(object obj)
		{
			return obj is HashAlgorithmName && this.Equals((HashAlgorithmName)obj);
		}

		// Token: 0x060021E7 RID: 8679 RVA: 0x00077F4E File Offset: 0x0007614E
		public bool Equals(HashAlgorithmName other)
		{
			return this._name == other._name;
		}

		// Token: 0x060021E8 RID: 8680 RVA: 0x00077F61 File Offset: 0x00076161
		public override int GetHashCode()
		{
			if (this._name != null)
			{
				return this._name.GetHashCode();
			}
			return 0;
		}

		// Token: 0x060021E9 RID: 8681 RVA: 0x00077F78 File Offset: 0x00076178
		public static bool operator ==(HashAlgorithmName left, HashAlgorithmName right)
		{
			return left.Equals(right);
		}

		// Token: 0x060021EA RID: 8682 RVA: 0x00077F82 File Offset: 0x00076182
		public static bool operator !=(HashAlgorithmName left, HashAlgorithmName right)
		{
			return !(left == right);
		}

		// Token: 0x04000C53 RID: 3155
		private readonly string _name;
	}
}
