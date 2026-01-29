using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Security;

namespace System.Runtime.InteropServices.WindowsRuntime
{
	// Token: 0x020009A5 RID: 2469
	internal sealed class EnumerableToBindableIterableAdapter
	{
		// Token: 0x060062D8 RID: 25304 RVA: 0x001505CF File Offset: 0x0014E7CF
		private EnumerableToBindableIterableAdapter()
		{
		}

		// Token: 0x060062D9 RID: 25305 RVA: 0x001505D8 File Offset: 0x0014E7D8
		[SecurityCritical]
		internal IBindableIterator First_Stub()
		{
			IEnumerable enumerable = JitHelpers.UnsafeCast<IEnumerable>(this);
			return new EnumeratorToIteratorAdapter<object>(new EnumerableToBindableIterableAdapter.NonGenericToGenericEnumerator(enumerable.GetEnumerator()));
		}

		// Token: 0x02000C6B RID: 3179
		internal sealed class NonGenericToGenericEnumerator : IEnumerator<object>, IDisposable, IEnumerator
		{
			// Token: 0x06006FF6 RID: 28662 RVA: 0x00180BA1 File Offset: 0x0017EDA1
			public NonGenericToGenericEnumerator(IEnumerator enumerator)
			{
				this.enumerator = enumerator;
			}

			// Token: 0x1700134E RID: 4942
			// (get) Token: 0x06006FF7 RID: 28663 RVA: 0x00180BB0 File Offset: 0x0017EDB0
			public object Current
			{
				get
				{
					return this.enumerator.Current;
				}
			}

			// Token: 0x06006FF8 RID: 28664 RVA: 0x00180BBD File Offset: 0x0017EDBD
			public bool MoveNext()
			{
				return this.enumerator.MoveNext();
			}

			// Token: 0x06006FF9 RID: 28665 RVA: 0x00180BCA File Offset: 0x0017EDCA
			public void Reset()
			{
				this.enumerator.Reset();
			}

			// Token: 0x06006FFA RID: 28666 RVA: 0x00180BD7 File Offset: 0x0017EDD7
			public void Dispose()
			{
			}

			// Token: 0x0400378D RID: 14221
			private IEnumerator enumerator;
		}
	}
}
