using System;
using System.Runtime.InteropServices;

namespace System.Collections
{
	// Token: 0x02000474 RID: 1140
	[Obsolete("Please use IEqualityComparer instead.")]
	[ComVisible(true)]
	public interface IHashCodeProvider
	{
		// Token: 0x06003798 RID: 14232
		int GetHashCode(object obj);
	}
}
