using System;
using System.Collections;
using System.Collections.Generic;

namespace System.Runtime.InteropServices.WindowsRuntime
{
	// Token: 0x020009BB RID: 2491
	[Serializable]
	internal sealed class ReadOnlyDictionaryValueEnumerator<TKey, TValue> : IEnumerator<!1>, IDisposable, IEnumerator
	{
		// Token: 0x0600636E RID: 25454 RVA: 0x00152265 File Offset: 0x00150465
		public ReadOnlyDictionaryValueEnumerator(IReadOnlyDictionary<TKey, TValue> dictionary)
		{
			if (dictionary == null)
			{
				throw new ArgumentNullException("dictionary");
			}
			this.dictionary = dictionary;
			this.enumeration = dictionary.GetEnumerator();
		}

		// Token: 0x0600636F RID: 25455 RVA: 0x0015228E File Offset: 0x0015048E
		void IDisposable.Dispose()
		{
			this.enumeration.Dispose();
		}

		// Token: 0x06006370 RID: 25456 RVA: 0x0015229B File Offset: 0x0015049B
		public bool MoveNext()
		{
			return this.enumeration.MoveNext();
		}

		// Token: 0x1700113E RID: 4414
		// (get) Token: 0x06006371 RID: 25457 RVA: 0x001522A8 File Offset: 0x001504A8
		object IEnumerator.Current
		{
			get
			{
				return ((IEnumerator<!1>)this).Current;
			}
		}

		// Token: 0x1700113F RID: 4415
		// (get) Token: 0x06006372 RID: 25458 RVA: 0x001522B8 File Offset: 0x001504B8
		public TValue Current
		{
			get
			{
				KeyValuePair<TKey, TValue> keyValuePair = this.enumeration.Current;
				return keyValuePair.Value;
			}
		}

		// Token: 0x06006373 RID: 25459 RVA: 0x001522D8 File Offset: 0x001504D8
		public void Reset()
		{
			this.enumeration = this.dictionary.GetEnumerator();
		}

		// Token: 0x04002C3B RID: 11323
		private readonly IReadOnlyDictionary<TKey, TValue> dictionary;

		// Token: 0x04002C3C RID: 11324
		private IEnumerator<KeyValuePair<TKey, TValue>> enumeration;
	}
}
