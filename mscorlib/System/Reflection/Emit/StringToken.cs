using System;
using System.Runtime.InteropServices;

namespace System.Reflection.Emit
{
	// Token: 0x02000634 RID: 1588
	[ComVisible(true)]
	[Serializable]
	public struct StringToken
	{
		// Token: 0x06004C12 RID: 19474 RVA: 0x00113B2C File Offset: 0x00111D2C
		internal StringToken(int str)
		{
			this.m_string = str;
		}

		// Token: 0x17000C00 RID: 3072
		// (get) Token: 0x06004C13 RID: 19475 RVA: 0x00113B35 File Offset: 0x00111D35
		public int Token
		{
			get
			{
				return this.m_string;
			}
		}

		// Token: 0x06004C14 RID: 19476 RVA: 0x00113B3D File Offset: 0x00111D3D
		public override int GetHashCode()
		{
			return this.m_string;
		}

		// Token: 0x06004C15 RID: 19477 RVA: 0x00113B45 File Offset: 0x00111D45
		public override bool Equals(object obj)
		{
			return obj is StringToken && this.Equals((StringToken)obj);
		}

		// Token: 0x06004C16 RID: 19478 RVA: 0x00113B5D File Offset: 0x00111D5D
		public bool Equals(StringToken obj)
		{
			return obj.m_string == this.m_string;
		}

		// Token: 0x06004C17 RID: 19479 RVA: 0x00113B6D File Offset: 0x00111D6D
		public static bool operator ==(StringToken a, StringToken b)
		{
			return a.Equals(b);
		}

		// Token: 0x06004C18 RID: 19480 RVA: 0x00113B77 File Offset: 0x00111D77
		public static bool operator !=(StringToken a, StringToken b)
		{
			return !(a == b);
		}

		// Token: 0x040020EC RID: 8428
		internal int m_string;
	}
}
