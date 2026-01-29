using System;
using System.Runtime.InteropServices;

namespace System.Reflection.Emit
{
	// Token: 0x0200062F RID: 1583
	[ComVisible(true)]
	[Serializable]
	public struct ParameterToken
	{
		// Token: 0x06004BA0 RID: 19360 RVA: 0x001124C8 File Offset: 0x001106C8
		internal ParameterToken(int tkParam)
		{
			this.m_tkParameter = tkParam;
		}

		// Token: 0x17000BF2 RID: 3058
		// (get) Token: 0x06004BA1 RID: 19361 RVA: 0x001124D1 File Offset: 0x001106D1
		public int Token
		{
			get
			{
				return this.m_tkParameter;
			}
		}

		// Token: 0x06004BA2 RID: 19362 RVA: 0x001124D9 File Offset: 0x001106D9
		public override int GetHashCode()
		{
			return this.m_tkParameter;
		}

		// Token: 0x06004BA3 RID: 19363 RVA: 0x001124E1 File Offset: 0x001106E1
		public override bool Equals(object obj)
		{
			return obj is ParameterToken && this.Equals((ParameterToken)obj);
		}

		// Token: 0x06004BA4 RID: 19364 RVA: 0x001124F9 File Offset: 0x001106F9
		public bool Equals(ParameterToken obj)
		{
			return obj.m_tkParameter == this.m_tkParameter;
		}

		// Token: 0x06004BA5 RID: 19365 RVA: 0x00112509 File Offset: 0x00110709
		public static bool operator ==(ParameterToken a, ParameterToken b)
		{
			return a.Equals(b);
		}

		// Token: 0x06004BA6 RID: 19366 RVA: 0x00112513 File Offset: 0x00110713
		public static bool operator !=(ParameterToken a, ParameterToken b)
		{
			return !(a == b);
		}

		// Token: 0x040020D4 RID: 8404
		public static readonly ParameterToken Empty;

		// Token: 0x040020D5 RID: 8405
		internal int m_tkParameter;
	}
}
