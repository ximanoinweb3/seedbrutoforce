using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Security;

namespace System.Runtime.InteropServices.WindowsRuntime
{
	// Token: 0x020009C2 RID: 2498
	internal sealed class BindableIterableToEnumerableAdapter
	{
		// Token: 0x0600638D RID: 25485 RVA: 0x00152679 File Offset: 0x00150879
		private BindableIterableToEnumerableAdapter()
		{
		}

		// Token: 0x0600638E RID: 25486 RVA: 0x00152684 File Offset: 0x00150884
		[SecurityCritical]
		internal IEnumerator GetEnumerator_Stub()
		{
			IBindableIterable bindableIterable = JitHelpers.UnsafeCast<IBindableIterable>(this);
			return new IteratorToEnumeratorAdapter<object>(new BindableIterableToEnumerableAdapter.NonGenericToGenericIterator(bindableIterable.First()));
		}

		// Token: 0x02000C6C RID: 3180
		private sealed class NonGenericToGenericIterator : IIterator<object>
		{
			// Token: 0x06006FFB RID: 28667 RVA: 0x00180BD9 File Offset: 0x0017EDD9
			public NonGenericToGenericIterator(IBindableIterator iterator)
			{
				this.iterator = iterator;
			}

			// Token: 0x1700134F RID: 4943
			// (get) Token: 0x06006FFC RID: 28668 RVA: 0x00180BE8 File Offset: 0x0017EDE8
			public object Current
			{
				get
				{
					return this.iterator.Current;
				}
			}

			// Token: 0x17001350 RID: 4944
			// (get) Token: 0x06006FFD RID: 28669 RVA: 0x00180BF5 File Offset: 0x0017EDF5
			public bool HasCurrent
			{
				get
				{
					return this.iterator.HasCurrent;
				}
			}

			// Token: 0x06006FFE RID: 28670 RVA: 0x00180C02 File Offset: 0x0017EE02
			public bool MoveNext()
			{
				return this.iterator.MoveNext();
			}

			// Token: 0x06006FFF RID: 28671 RVA: 0x00180C0F File Offset: 0x0017EE0F
			public int GetMany(object[] items)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0400378E RID: 14222
			private IBindableIterator iterator;
		}
	}
}
