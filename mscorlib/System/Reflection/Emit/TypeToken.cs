using System;
using System.Runtime.InteropServices;

namespace System.Reflection.Emit
{
	// Token: 0x0200063A RID: 1594
	[ComVisible(true)]
	[Serializable]
	public struct TypeToken
	{
		// Token: 0x06004D8D RID: 19853 RVA: 0x00117199 File Offset: 0x00115399
		internal TypeToken(int str)
		{
			this.m_class = str;
		}

		// Token: 0x17000C55 RID: 3157
		// (get) Token: 0x06004D8E RID: 19854 RVA: 0x001171A2 File Offset: 0x001153A2
		public int Token
		{
			get
			{
				return this.m_class;
			}
		}

		// Token: 0x06004D8F RID: 19855 RVA: 0x001171AA File Offset: 0x001153AA
		public override int GetHashCode()
		{
			return this.m_class;
		}

		// Token: 0x06004D90 RID: 19856 RVA: 0x001171B2 File Offset: 0x001153B2
		public override bool Equals(object obj)
		{
			return obj is TypeToken && this.Equals((TypeToken)obj);
		}

		// Token: 0x06004D91 RID: 19857 RVA: 0x001171CA File Offset: 0x001153CA
		public bool Equals(TypeToken obj)
		{
			return obj.m_class == this.m_class;
		}

		// Token: 0x06004D92 RID: 19858 RVA: 0x001171DA File Offset: 0x001153DA
		public static bool operator ==(TypeToken a, TypeToken b)
		{
			return a.Equals(b);
		}

		// Token: 0x06004D93 RID: 19859 RVA: 0x001171E4 File Offset: 0x001153E4
		public static bool operator !=(TypeToken a, TypeToken b)
		{
			return !(a == b);
		}

		// Token: 0x04002118 RID: 8472
		public static readonly TypeToken Empty;

		// Token: 0x04002119 RID: 8473
		internal int m_class;
	}
}
