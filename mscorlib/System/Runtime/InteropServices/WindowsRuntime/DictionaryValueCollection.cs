using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;

namespace System.Runtime.InteropServices.WindowsRuntime
{
	// Token: 0x020009A2 RID: 2466
	[DebuggerDisplay("Count = {Count}")]
	[Serializable]
	internal sealed class DictionaryValueCollection<TKey, TValue> : ICollection<!1>, IEnumerable<!1>, IEnumerable
	{
		// Token: 0x060062C6 RID: 25286 RVA: 0x0015039B File Offset: 0x0014E59B
		public DictionaryValueCollection(IDictionary<TKey, TValue> dictionary)
		{
			if (dictionary == null)
			{
				throw new ArgumentNullException("dictionary");
			}
			this.dictionary = dictionary;
		}

		// Token: 0x060062C7 RID: 25287 RVA: 0x001503B8 File Offset: 0x0014E5B8
		public void CopyTo(TValue[] array, int index)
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
				array[num++] = keyValuePair.Value;
			}
		}

		// Token: 0x17001132 RID: 4402
		// (get) Token: 0x060062C8 RID: 25288 RVA: 0x00150470 File Offset: 0x0014E670
		public int Count
		{
			get
			{
				return this.dictionary.Count;
			}
		}

		// Token: 0x17001133 RID: 4403
		// (get) Token: 0x060062C9 RID: 25289 RVA: 0x0015047D File Offset: 0x0014E67D
		bool ICollection<!1>.IsReadOnly
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060062CA RID: 25290 RVA: 0x00150480 File Offset: 0x0014E680
		void ICollection<!1>.Add(TValue item)
		{
			throw new NotSupportedException(Environment.GetResourceString("NotSupported_ValueCollectionSet"));
		}

		// Token: 0x060062CB RID: 25291 RVA: 0x00150491 File Offset: 0x0014E691
		void ICollection<!1>.Clear()
		{
			throw new NotSupportedException(Environment.GetResourceString("NotSupported_ValueCollectionSet"));
		}

		// Token: 0x060062CC RID: 25292 RVA: 0x001504A4 File Offset: 0x0014E6A4
		public bool Contains(TValue item)
		{
			EqualityComparer<TValue> @default = EqualityComparer<!1>.Default;
			foreach (TValue y in this)
			{
				if (@default.Equals(item, y))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060062CD RID: 25293 RVA: 0x001504FC File Offset: 0x0014E6FC
		bool ICollection<!1>.Remove(TValue item)
		{
			throw new NotSupportedException(Environment.GetResourceString("NotSupported_ValueCollectionSet"));
		}

		// Token: 0x060062CE RID: 25294 RVA: 0x0015050D File Offset: 0x0014E70D
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<!1>)this).GetEnumerator();
		}

		// Token: 0x060062CF RID: 25295 RVA: 0x00150515 File Offset: 0x0014E715
		public IEnumerator<TValue> GetEnumerator()
		{
			return new DictionaryValueEnumerator<!0, !1>(this.dictionary);
		}

		// Token: 0x04002C2D RID: 11309
		private readonly IDictionary<TKey, TValue> dictionary;
	}
}
