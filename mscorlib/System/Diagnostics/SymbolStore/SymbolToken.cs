using System;
using System.Runtime.InteropServices;

namespace System.Diagnostics.SymbolStore
{
	// Token: 0x020003DC RID: 988
	[ComVisible(true)]
	public struct SymbolToken
	{
		// Token: 0x060032BE RID: 12990 RVA: 0x000C1C5C File Offset: 0x000BFE5C
		public SymbolToken(int val)
		{
			this.m_token = val;
		}

		// Token: 0x060032BF RID: 12991 RVA: 0x000C1C65 File Offset: 0x000BFE65
		public int GetToken()
		{
			return this.m_token;
		}

		// Token: 0x060032C0 RID: 12992 RVA: 0x000C1C6D File Offset: 0x000BFE6D
		public override int GetHashCode()
		{
			return this.m_token;
		}

		// Token: 0x060032C1 RID: 12993 RVA: 0x000C1C75 File Offset: 0x000BFE75
		public override bool Equals(object obj)
		{
			return obj is SymbolToken && this.Equals((SymbolToken)obj);
		}

		// Token: 0x060032C2 RID: 12994 RVA: 0x000C1C8D File Offset: 0x000BFE8D
		public bool Equals(SymbolToken obj)
		{
			return obj.m_token == this.m_token;
		}

		// Token: 0x060032C3 RID: 12995 RVA: 0x000C1C9D File Offset: 0x000BFE9D
		public static bool operator ==(SymbolToken a, SymbolToken b)
		{
			return a.Equals(b);
		}

		// Token: 0x060032C4 RID: 12996 RVA: 0x000C1CA7 File Offset: 0x000BFEA7
		public static bool operator !=(SymbolToken a, SymbolToken b)
		{
			return !(a == b);
		}

		// Token: 0x0400164B RID: 5707
		internal int m_token;
	}
}
