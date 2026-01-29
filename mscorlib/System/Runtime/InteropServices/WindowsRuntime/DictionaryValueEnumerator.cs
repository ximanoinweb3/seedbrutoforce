using System;
using System.Collections;
using System.Collections.Generic;

namespace System.Runtime.InteropServices.WindowsRuntime
{
	// Token: 0x020009A3 RID: 2467
	[Serializable]
	internal sealed class DictionaryValueEnumerator<TKey, TValue> : IEnumerator<!1>, IDisposable, IEnumerator
	{
		// Token: 0x060062D0 RID: 25296 RVA: 0x00150522 File Offset: 0x0014E722
		public DictionaryValueEnumerator(IDictionary<TKey, TValue> dictionary)
		{
			if (dictionary == null)
			{
				throw new ArgumentNullException("dictionary");
			}
			this.dictionary = dictionary;
			this.enumeration = dictionary.GetEnumerator();
		}

		// Token: 0x060062D1 RID: 25297 RVA: 0x0015054B File Offset: 0x0014E74B
		void IDisposable.Dispose()
		{
			this.enumeration.Dispose();
		}

		// Token: 0x060062D2 RID: 25298 RVA: 0x00150558 File Offset: 0x0014E758
		public bool MoveNext()
		{
			return this.enumeration.MoveNext();
		}

		// Token: 0x17001134 RID: 4404
		// (get) Token: 0x060062D3 RID: 25299 RVA: 0x00150565 File Offset: 0x0014E765
		object IEnumerator.Current
		{
			get
			{
				return ((IEnumerator<!1>)this).Current;
			}
		}

		// Token: 0x17001135 RID: 4405
		// (get) Token: 0x060062D4 RID: 25300 RVA: 0x00150574 File Offset: 0x0014E774
		public TValue Current
		{
			get
			{
				KeyValuePair<TKey, TValue> keyValuePair = this.enumeration.Current;
				return keyValuePair.Value;
			}
		}

		// Token: 0x060062D5 RID: 25301 RVA: 0x00150594 File Offset: 0x0014E794
		public void Reset()
		{
			this.enumeration = this.dictionary.GetEnumerator();
		}

		// Token: 0x04002C2E RID: 11310
		private readonly IDictionary<TKey, TValue> dictionary;

		// Token: 0x04002C2F RID: 11311
		private IEnumerator<KeyValuePair<TKey, TValue>> enumeration;
	}
}
