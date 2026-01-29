using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;

namespace System.Runtime.InteropServices.WindowsRuntime
{
	// Token: 0x020009BA RID: 2490
	[DebuggerDisplay("Count = {Count}")]
	[Serializable]
	internal sealed class ReadOnlyDictionaryValueCollection<TKey, TValue> : IEnumerable<!1>, IEnumerable
	{
		// Token: 0x0600636B RID: 25451 RVA: 0x00152233 File Offset: 0x00150433
		public ReadOnlyDictionaryValueCollection(IReadOnlyDictionary<TKey, TValue> dictionary)
		{
			if (dictionary == null)
			{
				throw new ArgumentNullException("dictionary");
			}
			this.dictionary = dictionary;
		}

		// Token: 0x0600636C RID: 25452 RVA: 0x00152250 File Offset: 0x00150450
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<!1>)this).GetEnumerator();
		}

		// Token: 0x0600636D RID: 25453 RVA: 0x00152258 File Offset: 0x00150458
		public IEnumerator<TValue> GetEnumerator()
		{
			return new ReadOnlyDictionaryValueEnumerator<!0, !1>(this.dictionary);
		}

		// Token: 0x04002C3A RID: 11322
		private readonly IReadOnlyDictionary<TKey, TValue> dictionary;
	}
}
