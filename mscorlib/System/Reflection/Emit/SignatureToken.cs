using System;
using System.Runtime.InteropServices;

namespace System.Reflection.Emit
{
	// Token: 0x02000633 RID: 1587
	[ComVisible(true)]
	public struct SignatureToken
	{
		// Token: 0x06004C0A RID: 19466 RVA: 0x00113ACC File Offset: 0x00111CCC
		internal SignatureToken(int str, ModuleBuilder mod)
		{
			this.m_signature = str;
			this.m_moduleBuilder = mod;
		}

		// Token: 0x17000BFF RID: 3071
		// (get) Token: 0x06004C0B RID: 19467 RVA: 0x00113ADC File Offset: 0x00111CDC
		public int Token
		{
			get
			{
				return this.m_signature;
			}
		}

		// Token: 0x06004C0C RID: 19468 RVA: 0x00113AE4 File Offset: 0x00111CE4
		public override int GetHashCode()
		{
			return this.m_signature;
		}

		// Token: 0x06004C0D RID: 19469 RVA: 0x00113AEC File Offset: 0x00111CEC
		public override bool Equals(object obj)
		{
			return obj is SignatureToken && this.Equals((SignatureToken)obj);
		}

		// Token: 0x06004C0E RID: 19470 RVA: 0x00113B04 File Offset: 0x00111D04
		public bool Equals(SignatureToken obj)
		{
			return obj.m_signature == this.m_signature;
		}

		// Token: 0x06004C0F RID: 19471 RVA: 0x00113B14 File Offset: 0x00111D14
		public static bool operator ==(SignatureToken a, SignatureToken b)
		{
			return a.Equals(b);
		}

		// Token: 0x06004C10 RID: 19472 RVA: 0x00113B1E File Offset: 0x00111D1E
		public static bool operator !=(SignatureToken a, SignatureToken b)
		{
			return !(a == b);
		}

		// Token: 0x040020E9 RID: 8425
		public static readonly SignatureToken Empty;

		// Token: 0x040020EA RID: 8426
		internal int m_signature;

		// Token: 0x040020EB RID: 8427
		internal ModuleBuilder m_moduleBuilder;
	}
}
