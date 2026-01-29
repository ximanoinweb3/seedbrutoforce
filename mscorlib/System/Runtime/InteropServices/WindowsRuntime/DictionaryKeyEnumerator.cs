using System;
using System.Collections;
using System.Collections.Generic;

namespace System.Runtime.InteropServices.WindowsRuntime
{
	// Token: 0x020009A1 RID: 2465
	[Serializable]
	internal sealed class DictionaryKeyEnumerator<TKey, TValue> : IEnumerator<!0>, IDisposable, IEnumerator
	{
		// Token: 0x060062C0 RID: 25280 RVA: 0x00150316 File Offset: 0x0014E516
		public DictionaryKeyEnumerator(IDictionary<TKey, TValue> dictionary)
		{
			if (dictionary == null)
			{
				throw new ArgumentNullException("dictionary");
			}
			this.dictionary = dictionary;
			this.enumeration = dictionary.GetEnumerator();
		}

		// Token: 0x060062C1 RID: 25281 RVA: 0x0015033F File Offset: 0x0014E53F
		void IDisposable.Dispose()
		{
			this.enumeration.Dispose();
		}

		// Token: 0x060062C2 RID: 25282 RVA: 0x0015034C File Offset: 0x0014E54C
		public bool MoveNext()
		{
			return this.enumeration.MoveNext();
		}

		// Token: 0x17001130 RID: 4400
		// (get) Token: 0x060062C3 RID: 25283 RVA: 0x00150359 File Offset: 0x0014E559
		object IEnumerator.Current
		{
			get
			{
				return ((IEnumerator<!0>)this).Current;
			}
		}

		// Token: 0x17001131 RID: 4401
		// (get) Token: 0x060062C4 RID: 25284 RVA: 0x00150368 File Offset: 0x0014E568
		public TKey Current
		{
			get
			{
				KeyValuePair<TKey, TValue> keyValuePair = this.enumeration.Current;
				return keyValuePair.Key;
			}
		}

		// Token: 0x060062C5 RID: 25285 RVA: 0x00150388 File Offset: 0x0014E588
		public void Reset()
		{
			this.enumeration = this.dictionary.GetEnumerator();
		}

		// Token: 0x04002C2B RID: 11307
		private readonly IDictionary<TKey, TValue> dictionary;

		// Token: 0x04002C2C RID: 11308
		private IEnumerator<KeyValuePair<TKey, TValue>> enumeration;
	}
}
