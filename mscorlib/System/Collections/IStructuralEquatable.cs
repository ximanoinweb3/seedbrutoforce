using System;

namespace System.Collections
{
	// Token: 0x02000478 RID: 1144
	[__DynamicallyInvokable]
	public interface IStructuralEquatable
	{
		// Token: 0x060037D1 RID: 14289
		[__DynamicallyInvokable]
		bool Equals(object other, IEqualityComparer comparer);

		// Token: 0x060037D2 RID: 14290
		[__DynamicallyInvokable]
		int GetHashCode(IEqualityComparer comparer);
	}
}
