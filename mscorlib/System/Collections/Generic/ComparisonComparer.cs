using System;

namespace System.Collections.Generic
{
	// Token: 0x02000491 RID: 1169
	[Serializable]
	internal class ComparisonComparer<T> : Comparer<!0>
	{
		// Token: 0x0600390F RID: 14607 RVA: 0x000D9452 File Offset: 0x000D7652
		public ComparisonComparer(Comparison<T> comparison)
		{
			this._comparison = comparison;
		}

		// Token: 0x06003910 RID: 14608 RVA: 0x000D9461 File Offset: 0x000D7661
		public override int Compare(T x, T y)
		{
			return this._comparison(x, y);
		}

		// Token: 0x04001886 RID: 6278
		private readonly Comparison<T> _comparison;
	}
}
