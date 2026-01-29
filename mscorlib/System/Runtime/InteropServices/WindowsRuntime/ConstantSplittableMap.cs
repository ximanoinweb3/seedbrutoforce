using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;

namespace System.Runtime.InteropServices.WindowsRuntime
{
	// Token: 0x0200099F RID: 2463
	[DebuggerDisplay("Count = {Count}")]
	[Serializable]
	internal sealed class ConstantSplittableMap<TKey, TValue> : IMapView<!0, !1>, IIterable<IKeyValuePair<!0, !1>>, IEnumerable<IKeyValuePair<!0, !1>>, IEnumerable
	{
		// Token: 0x060062A3 RID: 25251 RVA: 0x0014FE90 File Offset: 0x0014E090
		internal ConstantSplittableMap(IReadOnlyDictionary<TKey, TValue> data)
		{
			if (data == null)
			{
				throw new ArgumentNullException("data");
			}
			this.firstItemIndex = 0;
			this.lastItemIndex = data.Count - 1;
			this.items = this.CreateKeyValueArray(data.Count, data.GetEnumerator());
		}

		// Token: 0x060062A4 RID: 25252 RVA: 0x0014FEE0 File Offset: 0x0014E0E0
		internal ConstantSplittableMap(IMapView<TKey, TValue> data)
		{
			if (data == null)
			{
				throw new ArgumentNullException("data");
			}
			if (2147483647U < data.Size)
			{
				Exception ex = new InvalidOperationException(Environment.GetResourceString("InvalidOperation_CollectionBackingDictionaryTooLarge"));
				ex.SetErrorCode(-2147483637);
				throw ex;
			}
			int size = (int)data.Size;
			this.firstItemIndex = 0;
			this.lastItemIndex = size - 1;
			this.items = this.CreateKeyValueArray(size, data.GetEnumerator());
		}

		// Token: 0x060062A5 RID: 25253 RVA: 0x0014FF55 File Offset: 0x0014E155
		private ConstantSplittableMap(KeyValuePair<TKey, TValue>[] items, int firstItemIndex, int lastItemIndex)
		{
			this.items = items;
			this.firstItemIndex = firstItemIndex;
			this.lastItemIndex = lastItemIndex;
		}

		// Token: 0x060062A6 RID: 25254 RVA: 0x0014FF74 File Offset: 0x0014E174
		private KeyValuePair<TKey, TValue>[] CreateKeyValueArray(int count, IEnumerator<KeyValuePair<TKey, TValue>> data)
		{
			KeyValuePair<TKey, TValue>[] array = new KeyValuePair<!0, !1>[count];
			int num = 0;
			while (data.MoveNext())
			{
				KeyValuePair<!0, !1> keyValuePair = data.Current;
				array[num++] = keyValuePair;
			}
			Array.Sort<KeyValuePair<TKey, TValue>>(array, ConstantSplittableMap<!0, !1>.keyValuePairComparator);
			return array;
		}

		// Token: 0x060062A7 RID: 25255 RVA: 0x0014FFB4 File Offset: 0x0014E1B4
		private KeyValuePair<TKey, TValue>[] CreateKeyValueArray(int count, IEnumerator<IKeyValuePair<TKey, TValue>> data)
		{
			KeyValuePair<TKey, TValue>[] array = new KeyValuePair<!0, !1>[count];
			int num = 0;
			while (data.MoveNext())
			{
				IKeyValuePair<TKey, TValue> keyValuePair = data.Current;
				array[num++] = new KeyValuePair<!0, !1>(keyValuePair.Key, keyValuePair.Value);
			}
			Array.Sort<KeyValuePair<TKey, TValue>>(array, ConstantSplittableMap<!0, !1>.keyValuePairComparator);
			return array;
		}

		// Token: 0x17001129 RID: 4393
		// (get) Token: 0x060062A8 RID: 25256 RVA: 0x00150003 File Offset: 0x0014E203
		public int Count
		{
			get
			{
				return this.lastItemIndex - this.firstItemIndex + 1;
			}
		}

		// Token: 0x1700112A RID: 4394
		// (get) Token: 0x060062A9 RID: 25257 RVA: 0x00150014 File Offset: 0x0014E214
		public uint Size
		{
			get
			{
				return (uint)(this.lastItemIndex - this.firstItemIndex + 1);
			}
		}

		// Token: 0x060062AA RID: 25258 RVA: 0x00150028 File Offset: 0x0014E228
		public TValue Lookup(TKey key)
		{
			TValue result;
			if (!this.TryGetValue(key, out result))
			{
				Exception ex = new KeyNotFoundException(Environment.GetResourceString("Arg_KeyNotFound"));
				ex.SetErrorCode(-2147483637);
				throw ex;
			}
			return result;
		}

		// Token: 0x060062AB RID: 25259 RVA: 0x00150060 File Offset: 0x0014E260
		public bool HasKey(TKey key)
		{
			TValue tvalue;
			return this.TryGetValue(key, out tvalue);
		}

		// Token: 0x060062AC RID: 25260 RVA: 0x00150078 File Offset: 0x0014E278
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<IKeyValuePair<!0, !1>>)this).GetEnumerator();
		}

		// Token: 0x060062AD RID: 25261 RVA: 0x00150080 File Offset: 0x0014E280
		public IIterator<IKeyValuePair<TKey, TValue>> First()
		{
			return new EnumeratorToIteratorAdapter<IKeyValuePair<!0, !1>>(this.GetEnumerator());
		}

		// Token: 0x060062AE RID: 25262 RVA: 0x0015008D File Offset: 0x0014E28D
		public IEnumerator<IKeyValuePair<TKey, TValue>> GetEnumerator()
		{
			return new ConstantSplittableMap<!0, !1>.IKeyValuePairEnumerator(this.items, this.firstItemIndex, this.lastItemIndex);
		}

		// Token: 0x060062AF RID: 25263 RVA: 0x001500AC File Offset: 0x0014E2AC
		public void Split(out IMapView<TKey, TValue> firstPartition, out IMapView<TKey, TValue> secondPartition)
		{
			if (this.Count < 2)
			{
				firstPartition = null;
				secondPartition = null;
				return;
			}
			int num = (int)(((long)this.firstItemIndex + (long)this.lastItemIndex) / 2L);
			firstPartition = new ConstantSplittableMap<!0, !1>(this.items, this.firstItemIndex, num);
			secondPartition = new ConstantSplittableMap<!0, !1>(this.items, num + 1, this.lastItemIndex);
		}

		// Token: 0x060062B0 RID: 25264 RVA: 0x00150108 File Offset: 0x0014E308
		public bool ContainsKey(TKey key)
		{
			KeyValuePair<TKey, TValue> value = new KeyValuePair<!0, !1>(key, default(!1));
			int num = Array.BinarySearch<KeyValuePair<TKey, TValue>>(this.items, this.firstItemIndex, this.Count, value, ConstantSplittableMap<!0, !1>.keyValuePairComparator);
			return num >= 0;
		}

		// Token: 0x060062B1 RID: 25265 RVA: 0x0015014C File Offset: 0x0014E34C
		public bool TryGetValue(TKey key, out TValue value)
		{
			KeyValuePair<TKey, TValue> value2 = new KeyValuePair<!0, !1>(key, default(!1));
			int num = Array.BinarySearch<KeyValuePair<TKey, TValue>>(this.items, this.firstItemIndex, this.Count, value2, ConstantSplittableMap<!0, !1>.keyValuePairComparator);
			if (num < 0)
			{
				value = default(!1);
				return false;
			}
			value = this.items[num].Value;
			return true;
		}

		// Token: 0x1700112B RID: 4395
		public TValue this[TKey key]
		{
			get
			{
				return this.Lookup(key);
			}
		}

		// Token: 0x1700112C RID: 4396
		// (get) Token: 0x060062B3 RID: 25267 RVA: 0x001501B6 File Offset: 0x0014E3B6
		public IEnumerable<TKey> Keys
		{
			get
			{
				throw new NotImplementedException("NYI");
			}
		}

		// Token: 0x1700112D RID: 4397
		// (get) Token: 0x060062B4 RID: 25268 RVA: 0x001501C2 File Offset: 0x0014E3C2
		public IEnumerable<TValue> Values
		{
			get
			{
				throw new NotImplementedException("NYI");
			}
		}

		// Token: 0x04002C26 RID: 11302
		private static readonly ConstantSplittableMap<TKey, TValue>.KeyValuePairComparator keyValuePairComparator = new ConstantSplittableMap<!0, !1>.KeyValuePairComparator();

		// Token: 0x04002C27 RID: 11303
		private readonly KeyValuePair<TKey, TValue>[] items;

		// Token: 0x04002C28 RID: 11304
		private readonly int firstItemIndex;

		// Token: 0x04002C29 RID: 11305
		private readonly int lastItemIndex;

		// Token: 0x02000C69 RID: 3177
		private class KeyValuePairComparator : IComparer<KeyValuePair<!0, !1>>
		{
			// Token: 0x06006FED RID: 28653 RVA: 0x00180AB1 File Offset: 0x0017ECB1
			public int Compare(KeyValuePair<TKey, TValue> x, KeyValuePair<TKey, TValue> y)
			{
				return ConstantSplittableMap<!0, !1>.KeyValuePairComparator.keyComparator.Compare(x.Key, y.Key);
			}

			// Token: 0x04003788 RID: 14216
			private static readonly IComparer<TKey> keyComparator = Comparer<!0>.Default;
		}

		// Token: 0x02000C6A RID: 3178
		[Serializable]
		internal struct IKeyValuePairEnumerator : IEnumerator<IKeyValuePair<!0, !1>>, IDisposable, IEnumerator
		{
			// Token: 0x06006FF0 RID: 28656 RVA: 0x00180ADF File Offset: 0x0017ECDF
			internal IKeyValuePairEnumerator(KeyValuePair<TKey, TValue>[] items, int first, int end)
			{
				this._array = items;
				this._start = first;
				this._end = end;
				this._current = this._start - 1;
			}

			// Token: 0x06006FF1 RID: 28657 RVA: 0x00180B04 File Offset: 0x0017ED04
			public bool MoveNext()
			{
				if (this._current < this._end)
				{
					this._current++;
					return true;
				}
				return false;
			}

			// Token: 0x1700134C RID: 4940
			// (get) Token: 0x06006FF2 RID: 28658 RVA: 0x00180B28 File Offset: 0x0017ED28
			public IKeyValuePair<TKey, TValue> Current
			{
				get
				{
					if (this._current < this._start)
					{
						throw new InvalidOperationException(Environment.GetResourceString("InvalidOperation_EnumNotStarted"));
					}
					if (this._current > this._end)
					{
						throw new InvalidOperationException(Environment.GetResourceString("InvalidOperation_EnumEnded"));
					}
					return new CLRIKeyValuePairImpl<!0, !1>(ref this._array[this._current]);
				}
			}

			// Token: 0x1700134D RID: 4941
			// (get) Token: 0x06006FF3 RID: 28659 RVA: 0x00180B87 File Offset: 0x0017ED87
			object IEnumerator.Current
			{
				get
				{
					return this.Current;
				}
			}

			// Token: 0x06006FF4 RID: 28660 RVA: 0x00180B8F File Offset: 0x0017ED8F
			void IEnumerator.Reset()
			{
				this._current = this._start - 1;
			}

			// Token: 0x06006FF5 RID: 28661 RVA: 0x00180B9F File Offset: 0x0017ED9F
			public void Dispose()
			{
			}

			// Token: 0x04003789 RID: 14217
			private KeyValuePair<TKey, TValue>[] _array;

			// Token: 0x0400378A RID: 14218
			private int _start;

			// Token: 0x0400378B RID: 14219
			private int _end;

			// Token: 0x0400378C RID: 14220
			private int _current;
		}
	}
}
