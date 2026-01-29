using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;

namespace System.Runtime.InteropServices.WindowsRuntime
{
	// Token: 0x020009A0 RID: 2464
	[DebuggerDisplay("Count = {Count}")]
	[Serializable]
	internal sealed class DictionaryKeyCollection<TKey, TValue> : ICollection<!0>, IEnumerable<!0>, IEnumerable
	{
		// Token: 0x060062B6 RID: 25270 RVA: 0x001501DA File Offset: 0x0014E3DA
		public DictionaryKeyCollection(IDictionary<TKey, TValue> dictionary)
		{
			if (dictionary == null)
			{
				throw new ArgumentNullException("dictionary");
			}
			this.dictionary = dictionary;
		}

		// Token: 0x060062B7 RID: 25271 RVA: 0x001501F8 File Offset: 0x0014E3F8
		public void CopyTo(TKey[] array, int index)
		{
			if (array == null)
			{
				throw new ArgumentNullException("array");
			}
			if (index < 0)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			if (array.Length <= index && this.Count > 0)
			{
				throw new ArgumentException(Environment.GetResourceString("Arg_IndexOutOfRangeException"));
			}
			if (array.Length - index < this.dictionary.Count)
			{
				throw new ArgumentException(Environment.GetResourceString("Argument_InsufficientSpaceToCopyCollection"));
			}
			int num = index;
			foreach (KeyValuePair<TKey, TValue> keyValuePair in this.dictionary)
			{
				array[num++] = keyValuePair.Key;
			}
		}

		// Token: 0x1700112E RID: 4398
		// (get) Token: 0x060062B8 RID: 25272 RVA: 0x001502B0 File Offset: 0x0014E4B0
		public int Count
		{
			get
			{
				return this.dictionary.Count;
			}
		}

		// Token: 0x1700112F RID: 4399
		// (get) Token: 0x060062B9 RID: 25273 RVA: 0x001502BD File Offset: 0x0014E4BD
		bool ICollection<!0>.IsReadOnly
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060062BA RID: 25274 RVA: 0x001502C0 File Offset: 0x0014E4C0
		void ICollection<!0>.Add(TKey item)
		{
			throw new NotSupportedException(Environment.GetResourceString("NotSupported_KeyCollectionSet"));
		}

		// Token: 0x060062BB RID: 25275 RVA: 0x001502D1 File Offset: 0x0014E4D1
		void ICollection<!0>.Clear()
		{
			throw new NotSupportedException(Environment.GetResourceString("NotSupported_KeyCollectionSet"));
		}

		// Token: 0x060062BC RID: 25276 RVA: 0x001502E2 File Offset: 0x0014E4E2
		public bool Contains(TKey item)
		{
			return this.dictionary.ContainsKey(item);
		}

		// Token: 0x060062BD RID: 25277 RVA: 0x001502F0 File Offset: 0x0014E4F0
		bool ICollection<!0>.Remove(TKey item)
		{
			throw new NotSupportedException(Environment.GetResourceString("NotSupported_KeyCollectionSet"));
		}

		// Token: 0x060062BE RID: 25278 RVA: 0x00150301 File Offset: 0x0014E501
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<!0>)this).GetEnumerator();
		}

		// Token: 0x060062BF RID: 25279 RVA: 0x00150309 File Offset: 0x0014E509
		public IEnumerator<TKey> GetEnumerator()
		{
			return new DictionaryKeyEnumerator<!0, !1>(this.dictionary);
		}

		// Token: 0x04002C2A RID: 11306
		private readonly IDictionary<TKey, TValue> dictionary;
	}
}
