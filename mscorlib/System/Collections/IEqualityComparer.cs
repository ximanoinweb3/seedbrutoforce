using System;
using System.Runtime.InteropServices;

namespace System.Collections
{
	// Token: 0x02000473 RID: 1139
	[ComVisible(true)]
	[__DynamicallyInvokable]
	public interface IEqualityComparer
	{
		// Token: 0x06003796 RID: 14230
		[__DynamicallyInvokable]
		bool Equals(object x, object y);

		// Token: 0x06003797 RID: 14231
		[__DynamicallyInvokable]
		int GetHashCode(object obj);
	}
}
