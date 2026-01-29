using System;
using System.Runtime.InteropServices;

namespace System.Reflection.Emit
{
	// Token: 0x02000622 RID: 1570
	[ComVisible(true)]
	[Serializable]
	public struct MethodToken
	{
		// Token: 0x06004AD8 RID: 19160 RVA: 0x0010E6EC File Offset: 0x0010C8EC
		internal MethodToken(int str)
		{
			this.m_method = str;
		}

		// Token: 0x17000BD7 RID: 3031
		// (get) Token: 0x06004AD9 RID: 19161 RVA: 0x0010E6F5 File Offset: 0x0010C8F5
		public int Token
		{
			get
			{
				return this.m_method;
			}
		}

		// Token: 0x06004ADA RID: 19162 RVA: 0x0010E6FD File Offset: 0x0010C8FD
		public override int GetHashCode()
		{
			return this.m_method;
		}

		// Token: 0x06004ADB RID: 19163 RVA: 0x0010E705 File Offset: 0x0010C905
		public override bool Equals(object obj)
		{
			return obj is MethodToken && this.Equals((MethodToken)obj);
		}

		// Token: 0x06004ADC RID: 19164 RVA: 0x0010E71D File Offset: 0x0010C91D
		public bool Equals(MethodToken obj)
		{
			return obj.m_method == this.m_method;
		}

		// Token: 0x06004ADD RID: 19165 RVA: 0x0010E72D File Offset: 0x0010C92D
		public static bool operator ==(MethodToken a, MethodToken b)
		{
			return a.Equals(b);
		}

		// Token: 0x06004ADE RID: 19166 RVA: 0x0010E737 File Offset: 0x0010C937
		public static bool operator !=(MethodToken a, MethodToken b)
		{
			return !(a == b);
		}

		// Token: 0x04001E98 RID: 7832
		public static readonly MethodToken Empty;

		// Token: 0x04001E99 RID: 7833
		internal int m_method;
	}
}
