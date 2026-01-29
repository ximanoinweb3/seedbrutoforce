using System;
using System.Collections;
using System.Collections.Generic;

namespace System.Runtime.InteropServices.WindowsRuntime
{
	// Token: 0x020009B9 RID: 2489
	[Serializable]
	internal sealed class ReadOnlyDictionaryKeyEnumerator<TKey, TValue> : IEnumerator<!0>, IDisposable, IEnumerator
	{
		// Token: 0x06006365 RID: 25445 RVA: 0x001521AE File Offset: 0x001503AE
		public ReadOnlyDictionaryKeyEnumerator(IReadOnlyDictionary<TKey, TValue> dictionary)
		{
			if (dictionary == null)
			{
				throw new ArgumentNullException("dictionary");
			}
			this.dictionary = dictionary;
			this.enumeration = dictionary.GetEnumerator();
		}

		// Token: 0x06006366 RID: 25446 RVA: 0x001521D7 File Offset: 0x001503D7
		void IDisposable.Dispose()
		{
			this.enumeration.Dispose();
		}

		// Token: 0x06006367 RID: 25447 RVA: 0x001521E4 File Offset: 0x001503E4
		public bool MoveNext()
		{
			return this.enumeration.MoveNext();
		}

		// Token: 0x1700113C RID: 4412
		// (get) Token: 0x06006368 RID: 25448 RVA: 0x001521F1 File Offset: 0x001503F1
		object IEnumerator.Current
		{
			get
			{
				return ((IEnumerator<!0>)this).Current;
			}
		}

		// Token: 0x1700113D RID: 4413
		// (get) Token: 0x06006369 RID: 25449 RVA: 0x00152200 File Offset: 0x00150400
		public TKey Current
		{
			get
			{
				KeyValuePair<TKey, TValue> keyValuePair = this.enumeration.Current;
				return keyValuePair.Key;
			}
		}

		// Token: 0x0600636A RID: 25450 RVA: 0x00152220 File Offset: 0x00150420
		public void Reset()
		{
			this.enumeration = this.dictionary.GetEnumerator();
		}

		// Token: 0x04002C38 RID: 11320
		private readonly IReadOnlyDictionary<TKey, TValue> dictionary;

		// Token: 0x04002C39 RID: 11321
		private IEnumerator<KeyValuePair<TKey, TValue>> enumeration;
	}
}
