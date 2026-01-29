using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Security;

namespace System.Runtime.InteropServices.WindowsRuntime
{
	// Token: 0x020009A4 RID: 2468
	internal sealed class EnumerableToIterableAdapter
	{
		// Token: 0x060062D6 RID: 25302 RVA: 0x001505A7 File Offset: 0x0014E7A7
		private EnumerableToIterableAdapter()
		{
		}

		// Token: 0x060062D7 RID: 25303 RVA: 0x001505B0 File Offset: 0x0014E7B0
		[SecurityCritical]
		internal IIterator<T> First_Stub<T>()
		{
			IEnumerable<T> enumerable = JitHelpers.UnsafeCast<IEnumerable<T>>(this);
			return new EnumeratorToIteratorAdapter<!!0>(enumerable.GetEnumerator());
		}
	}
}
