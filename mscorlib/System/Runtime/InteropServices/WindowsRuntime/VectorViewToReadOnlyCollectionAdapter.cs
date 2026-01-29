using System;
using System.Runtime.CompilerServices;
using System.Security;

namespace System.Runtime.InteropServices.WindowsRuntime
{
	// Token: 0x020009A9 RID: 2473
	internal sealed class VectorViewToReadOnlyCollectionAdapter
	{
		// Token: 0x060062F2 RID: 25330 RVA: 0x00150A9F File Offset: 0x0014EC9F
		private VectorViewToReadOnlyCollectionAdapter()
		{
		}

		// Token: 0x060062F3 RID: 25331 RVA: 0x00150AA8 File Offset: 0x0014ECA8
		[SecurityCritical]
		internal int Count<T>()
		{
			IVectorView<T> vectorView = JitHelpers.UnsafeCast<IVectorView<T>>(this);
			uint size = vectorView.Size;
			if (2147483647U < size)
			{
				throw new InvalidOperationException(Environment.GetResourceString("InvalidOperation_CollectionBackingListTooLarge"));
			}
			return (int)size;
		}
	}
}
