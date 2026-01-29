using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;

namespace System.Runtime.InteropServices.WindowsRuntime
{
	// Token: 0x020009B8 RID: 2488
	[DebuggerDisplay("Count = {Count}")]
	[Serializable]
	internal sealed class ReadOnlyDictionaryKeyCollection<TKey, TValue> : IEnumerable<!0>, IEnumerable
	{
		// Token: 0x06006362 RID: 25442 RVA: 0x0015217C File Offset: 0x0015037C
		public ReadOnlyDictionaryKeyCollection(IReadOnlyDictionary<TKey, TValue> dictionary)
		{
			if (dictionary == null)
			{
				throw new ArgumentNullException("dictionary");
			}
			this.dictionary = dictionary;
		}

		// Token: 0x06006363 RID: 25443 RVA: 0x00152199 File Offset: 0x00150399
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<!0>)this).GetEnumerator();
		}

		// Token: 0x06006364 RID: 25444 RVA: 0x001521A1 File Offset: 0x001503A1
		public IEnumerator<TKey> GetEnumerator()
		{
			return new ReadOnlyDictionaryKeyEnumerator<!0, !1>(this.dictionary);
		}

		// Token: 0x04002C37 RID: 11319
		private readonly IReadOnlyDictionary<TKey, TValue> dictionary;
	}
}
