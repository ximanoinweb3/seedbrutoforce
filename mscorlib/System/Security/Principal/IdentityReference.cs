using System;
using System.Runtime.InteropServices;

namespace System.Security.Principal
{
	// Token: 0x02000307 RID: 775
	[ComVisible(false)]
	public abstract class IdentityReference
	{
		// Token: 0x060027CF RID: 10191 RVA: 0x0009262B File Offset: 0x0009082B
		internal IdentityReference()
		{
		}

		// Token: 0x1700053E RID: 1342
		// (get) Token: 0x060027D0 RID: 10192
		public abstract string Value { get; }

		// Token: 0x060027D1 RID: 10193
		public abstract bool IsValidTargetType(Type targetType);

		// Token: 0x060027D2 RID: 10194
		public abstract IdentityReference Translate(Type targetType);

		// Token: 0x060027D3 RID: 10195
		public abstract override bool Equals(object o);

		// Token: 0x060027D4 RID: 10196
		public abstract override int GetHashCode();

		// Token: 0x060027D5 RID: 10197
		public abstract override string ToString();

		// Token: 0x060027D6 RID: 10198 RVA: 0x00092634 File Offset: 0x00090834
		public static bool operator ==(IdentityReference left, IdentityReference right)
		{
			return (left == null && right == null) || (left != null && right != null && left.Equals(right));
		}

		// Token: 0x060027D7 RID: 10199 RVA: 0x0009265C File Offset: 0x0009085C
		public static bool operator !=(IdentityReference left, IdentityReference right)
		{
			return !(left == right);
		}
	}
}
