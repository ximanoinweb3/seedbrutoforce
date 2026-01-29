using System;

namespace System.Collections
{
	// Token: 0x0200047A RID: 1146
	[__DynamicallyInvokable]
	public static class StructuralComparisons
	{
		// Token: 0x17000870 RID: 2160
		// (get) Token: 0x060037D4 RID: 14292 RVA: 0x000D5A38 File Offset: 0x000D3C38
		[__DynamicallyInvokable]
		public static IComparer StructuralComparer
		{
			[__DynamicallyInvokable]
			get
			{
				IComparer comparer = StructuralComparisons.s_StructuralComparer;
				if (comparer == null)
				{
					comparer = new StructuralComparer();
					StructuralComparisons.s_StructuralComparer = comparer;
				}
				return comparer;
			}
		}

		// Token: 0x17000871 RID: 2161
		// (get) Token: 0x060037D5 RID: 14293 RVA: 0x000D5A60 File Offset: 0x000D3C60
		[__DynamicallyInvokable]
		public static IEqualityComparer StructuralEqualityComparer
		{
			[__DynamicallyInvokable]
			get
			{
				IEqualityComparer equalityComparer = StructuralComparisons.s_StructuralEqualityComparer;
				if (equalityComparer == null)
				{
					equalityComparer = new StructuralEqualityComparer();
					StructuralComparisons.s_StructuralEqualityComparer = equalityComparer;
				}
				return equalityComparer;
			}
		}

		// Token: 0x04001853 RID: 6227
		private static volatile IComparer s_StructuralComparer;

		// Token: 0x04001854 RID: 6228
		private static volatile IEqualityComparer s_StructuralEqualityComparer;
	}
}
