using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;

namespace System.Collections.ObjectModel
{
	// Token: 0x0200048A RID: 1162
	[DebuggerTypeProxy(typeof(Mscorlib_DictionaryDebugView<, >))]
	[DebuggerDisplay("Count = {Count}")]
	[__DynamicallyInvokable]
	[Serializable]
	public class ReadOnlyDictionary<TKey, TValue> : IDictionary<!0, !1>, ICollection<KeyValuePair<!0, !1>>, IEnumerable<KeyValuePair<!0, !1>>, IEnumerable, IDictionary, ICollection, IReadOnlyDictionary<!0, !1>, IReadOnlyCollection<KeyValuePair<!0, !1>>
	{
		// Token: 0x060038C2 RID: 14530 RVA: 0x000D886C File Offset: 0x000D6A6C
		[__DynamicallyInvokable]
		public ReadOnlyDictionary(IDictionary<TKey, TValue> dictionary)
		{
			if (dictionary == null)
			{
				throw new ArgumentNullException("dictionary");
			}
			this.m_dictionary = dictionary;
		}

		// Token: 0x170008A2 RID: 2210
		// (get) Token: 0x060038C3 RID: 14531 RVA: 0x000D8889 File Offset: 0x000D6A89
		[__DynamicallyInvokable]
		protected IDictionary<TKey, TValue> Dictionary
		{
			[__DynamicallyInvokable]
			get
			{
				return this.m_dictionary;
			}
		}

		// Token: 0x170008A3 RID: 2211
		// (get) Token: 0x060038C4 RID: 14532 RVA: 0x000D8891 File Offset: 0x000D6A91
		[__DynamicallyInvokable]
		public ReadOnlyDictionary<TKey, TValue>.KeyCollection Keys
		{
			[__DynamicallyInvokable]
			get
			{
				if (this.m_keys == null)
				{
					this.m_keys = new ReadOnlyDictionary<!0, !1>.KeyCollection(this.m_dictionary.Keys);
				}
				return this.m_keys;
			}
		}

		// Token: 0x170008A4 RID: 2212
		// (get) Token: 0x060038C5 RID: 14533 RVA: 0x000D88B7 File Offset: 0x000D6AB7
		[__DynamicallyInvokable]
		public ReadOnlyDictionary<TKey, TValue>.ValueCollection Values
		{
			[__DynamicallyInvokable]
			get
			{
				if (this.m_values == null)
				{
					this.m_values = new ReadOnlyDictionary<!0, !1>.ValueCollection(this.m_dictionary.Values);
				}
				return this.m_values;
			}
		}

		// Token: 0x060038C6 RID: 14534 RVA: 0x000D88DD File Offset: 0x000D6ADD
		[__DynamicallyInvokable]
		public bool ContainsKey(TKey key)
		{
			return this.m_dictionary.ContainsKey(key);
		}

		// Token: 0x170008A5 RID: 2213
		// (get) Token: 0x060038C7 RID: 14535 RVA: 0x000D88EB File Offset: 0x000D6AEB
		[__DynamicallyInvokable]
		ICollection<TKey> IDictionary<!0, !1>.Keys
		{
			[__DynamicallyInvokable]
			get
			{
				return this.Keys;
			}
		}

		// Token: 0x060038C8 RID: 14536 RVA: 0x000D88F3 File Offset: 0x000D6AF3
		[__DynamicallyInvokable]
		public bool TryGetValue(TKey key, out TValue value)
		{
			return this.m_dictionary.TryGetValue(key, out value);
		}

		// Token: 0x170008A6 RID: 2214
		// (get) Token: 0x060038C9 RID: 14537 RVA: 0x000D8902 File Offset: 0x000D6B02
		[__DynamicallyInvokable]
		ICollection<TValue> IDictionary<!0, !1>.Values
		{
			[__DynamicallyInvokable]
			get
			{
				return this.Values;
			}
		}

		// Token: 0x170008A7 RID: 2215
		[__DynamicallyInvokable]
		public TValue this[TKey key]
		{
			[__DynamicallyInvokable]
			get
			{
				return this.m_dictionary[key];
			}
		}

		// Token: 0x060038CB RID: 14539 RVA: 0x000D8918 File Offset: 0x000D6B18
		[__DynamicallyInvokable]
		void IDictionary<!0, !1>.Add(TKey key, TValue value)
		{
			ThrowHelper.ThrowNotSupportedException(ExceptionResource.NotSupported_ReadOnlyCollection);
		}

		// Token: 0x060038CC RID: 14540 RVA: 0x000D8921 File Offset: 0x000D6B21
		[__DynamicallyInvokable]
		bool IDictionary<!0, !1>.Remove(TKey key)
		{
			ThrowHelper.ThrowNotSupportedException(ExceptionResource.NotSupported_ReadOnlyCollection);
			return false;
		}

		// Token: 0x170008A8 RID: 2216
		[__DynamicallyInvokable]
		TValue IDictionary<!0, !1>.this[TKey key]
		{
			[__DynamicallyInvokable]
			get
			{
				return this.m_dictionary[key];
			}
			[__DynamicallyInvokable]
			set
			{
				ThrowHelper.ThrowNotSupportedException(ExceptionResource.NotSupported_ReadOnlyCollection);
			}
		}

		// Token: 0x170008A9 RID: 2217
		// (get) Token: 0x060038CF RID: 14543 RVA: 0x000D8942 File Offset: 0x000D6B42
		[__DynamicallyInvokable]
		public int Count
		{
			[__DynamicallyInvokable]
			get
			{
				return this.m_dictionary.Count;
			}
		}

		// Token: 0x060038D0 RID: 14544 RVA: 0x000D894F File Offset: 0x000D6B4F
		[__DynamicallyInvokable]
		bool ICollection<KeyValuePair<!0, !1>>.Contains(KeyValuePair<TKey, TValue> item)
		{
			return this.m_dictionary.Contains(item);
		}

		// Token: 0x060038D1 RID: 14545 RVA: 0x000D895D File Offset: 0x000D6B5D
		[__DynamicallyInvokable]
		void ICollection<KeyValuePair<!0, !1>>.CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex)
		{
			this.m_dictionary.CopyTo(array, arrayIndex);
		}

		// Token: 0x170008AA RID: 2218
		// (get) Token: 0x060038D2 RID: 14546 RVA: 0x000D896C File Offset: 0x000D6B6C
		[__DynamicallyInvokable]
		bool ICollection<KeyValuePair<!0, !1>>.IsReadOnly
		{
			[__DynamicallyInvokable]
			get
			{
				return true;
			}
		}

		// Token: 0x060038D3 RID: 14547 RVA: 0x000D896F File Offset: 0x000D6B6F
		[__DynamicallyInvokable]
		void ICollection<KeyValuePair<!0, !1>>.Add(KeyValuePair<TKey, TValue> item)
		{
			ThrowHelper.ThrowNotSupportedException(ExceptionResource.NotSupported_ReadOnlyCollection);
		}

		// Token: 0x060038D4 RID: 14548 RVA: 0x000D8978 File Offset: 0x000D6B78
		[__DynamicallyInvokable]
		void ICollection<KeyValuePair<!0, !1>>.Clear()
		{
			ThrowHelper.ThrowNotSupportedException(ExceptionResource.NotSupported_ReadOnlyCollection);
		}

		// Token: 0x060038D5 RID: 14549 RVA: 0x000D8981 File Offset: 0x000D6B81
		[__DynamicallyInvokable]
		bool ICollection<KeyValuePair<!0, !1>>.Remove(KeyValuePair<TKey, TValue> item)
		{
			ThrowHelper.ThrowNotSupportedException(ExceptionResource.NotSupported_ReadOnlyCollection);
			return false;
		}

		// Token: 0x060038D6 RID: 14550 RVA: 0x000D898B File Offset: 0x000D6B8B
		[__DynamicallyInvokable]
		public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
		{
			return this.m_dictionary.GetEnumerator();
		}

		// Token: 0x060038D7 RID: 14551 RVA: 0x000D8998 File Offset: 0x000D6B98
		[__DynamicallyInvokable]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.m_dictionary.GetEnumerator();
		}

		// Token: 0x060038D8 RID: 14552 RVA: 0x000D89A5 File Offset: 0x000D6BA5
		private static bool IsCompatibleKey(object key)
		{
			if (key == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.key);
			}
			return key is !0;
		}

		// Token: 0x060038D9 RID: 14553 RVA: 0x000D89B9 File Offset: 0x000D6BB9
		[__DynamicallyInvokable]
		void IDictionary.Add(object key, object value)
		{
			ThrowHelper.ThrowNotSupportedException(ExceptionResource.NotSupported_ReadOnlyCollection);
		}

		// Token: 0x060038DA RID: 14554 RVA: 0x000D89C2 File Offset: 0x000D6BC2
		[__DynamicallyInvokable]
		void IDictionary.Clear()
		{
			ThrowHelper.ThrowNotSupportedException(ExceptionResource.NotSupported_ReadOnlyCollection);
		}

		// Token: 0x060038DB RID: 14555 RVA: 0x000D89CB File Offset: 0x000D6BCB
		[__DynamicallyInvokable]
		bool IDictionary.Contains(object key)
		{
			return ReadOnlyDictionary<!0, !1>.IsCompatibleKey(key) && this.ContainsKey((!0)((object)key));
		}

		// Token: 0x060038DC RID: 14556 RVA: 0x000D89E4 File Offset: 0x000D6BE4
		[__DynamicallyInvokable]
		IDictionaryEnumerator IDictionary.GetEnumerator()
		{
			IDictionary dictionary = this.m_dictionary as IDictionary;
			if (dictionary != null)
			{
				return dictionary.GetEnumerator();
			}
			return new ReadOnlyDictionary<!0, !1>.DictionaryEnumerator(this.m_dictionary);
		}

		// Token: 0x170008AB RID: 2219
		// (get) Token: 0x060038DD RID: 14557 RVA: 0x000D8A17 File Offset: 0x000D6C17
		[__DynamicallyInvokable]
		bool IDictionary.IsFixedSize
		{
			[__DynamicallyInvokable]
			get
			{
				return true;
			}
		}

		// Token: 0x170008AC RID: 2220
		// (get) Token: 0x060038DE RID: 14558 RVA: 0x000D8A1A File Offset: 0x000D6C1A
		[__DynamicallyInvokable]
		bool IDictionary.IsReadOnly
		{
			[__DynamicallyInvokable]
			get
			{
				return true;
			}
		}

		// Token: 0x170008AD RID: 2221
		// (get) Token: 0x060038DF RID: 14559 RVA: 0x000D8A1D File Offset: 0x000D6C1D
		[__DynamicallyInvokable]
		ICollection IDictionary.Keys
		{
			[__DynamicallyInvokable]
			get
			{
				return this.Keys;
			}
		}

		// Token: 0x060038E0 RID: 14560 RVA: 0x000D8A25 File Offset: 0x000D6C25
		[__DynamicallyInvokable]
		void IDictionary.Remove(object key)
		{
			ThrowHelper.ThrowNotSupportedException(ExceptionResource.NotSupported_ReadOnlyCollection);
		}

		// Token: 0x170008AE RID: 2222
		// (get) Token: 0x060038E1 RID: 14561 RVA: 0x000D8A2E File Offset: 0x000D6C2E
		[__DynamicallyInvokable]
		ICollection IDictionary.Values
		{
			[__DynamicallyInvokable]
			get
			{
				return this.Values;
			}
		}

		// Token: 0x170008AF RID: 2223
		[__DynamicallyInvokable]
		object IDictionary.this[object key]
		{
			[__DynamicallyInvokable]
			get
			{
				if (ReadOnlyDictionary<!0, !1>.IsCompatibleKey(key))
				{
					return this[(!0)((object)key)];
				}
				return null;
			}
			[__DynamicallyInvokable]
			set
			{
				ThrowHelper.ThrowNotSupportedException(ExceptionResource.NotSupported_ReadOnlyCollection);
			}
		}

		// Token: 0x060038E4 RID: 14564 RVA: 0x000D8A5C File Offset: 0x000D6C5C
		[__DynamicallyInvokable]
		void ICollection.CopyTo(Array array, int index)
		{
			if (array == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.array);
			}
			if (array.Rank != 1)
			{
				ThrowHelper.ThrowArgumentException(ExceptionResource.Arg_RankMultiDimNotSupported);
			}
			if (array.GetLowerBound(0) != 0)
			{
				ThrowHelper.ThrowArgumentException(ExceptionResource.Arg_NonZeroLowerBound);
			}
			if (index < 0 || index > array.Length)
			{
				ThrowHelper.ThrowArgumentOutOfRangeException(ExceptionArgument.index, ExceptionResource.ArgumentOutOfRange_NeedNonNegNum);
			}
			if (array.Length - index < this.Count)
			{
				ThrowHelper.ThrowArgumentException(ExceptionResource.Arg_ArrayPlusOffTooSmall);
			}
			KeyValuePair<TKey, TValue>[] array2 = array as KeyValuePair<!0, !1>[];
			if (array2 != null)
			{
				this.m_dictionary.CopyTo(array2, index);
				return;
			}
			DictionaryEntry[] array3 = array as DictionaryEntry[];
			if (array3 != null)
			{
				using (IEnumerator<KeyValuePair<TKey, TValue>> enumerator = this.m_dictionary.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						KeyValuePair<TKey, TValue> keyValuePair = enumerator.Current;
						array3[index++] = new DictionaryEntry(keyValuePair.Key, keyValuePair.Value);
					}
					return;
				}
			}
			object[] array4 = array as object[];
			if (array4 == null)
			{
				ThrowHelper.ThrowArgumentException(ExceptionResource.Argument_InvalidArrayType);
			}
			try
			{
				foreach (KeyValuePair<TKey, TValue> keyValuePair2 in this.m_dictionary)
				{
					array4[index++] = new KeyValuePair<!0, !1>(keyValuePair2.Key, keyValuePair2.Value);
				}
			}
			catch (ArrayTypeMismatchException)
			{
				ThrowHelper.ThrowArgumentException(ExceptionResource.Argument_InvalidArrayType);
			}
		}

		// Token: 0x170008B0 RID: 2224
		// (get) Token: 0x060038E5 RID: 14565 RVA: 0x000D8BC8 File Offset: 0x000D6DC8
		[__DynamicallyInvokable]
		bool ICollection.IsSynchronized
		{
			[__DynamicallyInvokable]
			get
			{
				return false;
			}
		}

		// Token: 0x170008B1 RID: 2225
		// (get) Token: 0x060038E6 RID: 14566 RVA: 0x000D8BCC File Offset: 0x000D6DCC
		[__DynamicallyInvokable]
		object ICollection.SyncRoot
		{
			[__DynamicallyInvokable]
			get
			{
				if (this.m_syncRoot == null)
				{
					ICollection collection = this.m_dictionary as ICollection;
					if (collection != null)
					{
						this.m_syncRoot = collection.SyncRoot;
					}
					else
					{
						Interlocked.CompareExchange<object>(ref this.m_syncRoot, new object(), null);
					}
				}
				return this.m_syncRoot;
			}
		}

		// Token: 0x170008B2 RID: 2226
		// (get) Token: 0x060038E7 RID: 14567 RVA: 0x000D8C16 File Offset: 0x000D6E16
		[__DynamicallyInvokable]
		IEnumerable<TKey> IReadOnlyDictionary<!0, !1>.Keys
		{
			[__DynamicallyInvokable]
			get
			{
				return this.Keys;
			}
		}

		// Token: 0x170008B3 RID: 2227
		// (get) Token: 0x060038E8 RID: 14568 RVA: 0x000D8C1E File Offset: 0x000D6E1E
		[__DynamicallyInvokable]
		IEnumerable<TValue> IReadOnlyDictionary<!0, !1>.Values
		{
			[__DynamicallyInvokable]
			get
			{
				return this.Values;
			}
		}

		// Token: 0x0400187C RID: 6268
		private readonly IDictionary<TKey, TValue> m_dictionary;

		// Token: 0x0400187D RID: 6269
		[NonSerialized]
		private object m_syncRoot;

		// Token: 0x0400187E RID: 6270
		[NonSerialized]
		private ReadOnlyDictionary<TKey, TValue>.KeyCollection m_keys;

		// Token: 0x0400187F RID: 6271
		[NonSerialized]
		private ReadOnlyDictionary<TKey, TValue>.ValueCollection m_values;

		// Token: 0x02000BA5 RID: 2981
		[Serializable]
		private struct DictionaryEnumerator : IDictionaryEnumerator, IEnumerator
		{
			// Token: 0x06006DA7 RID: 28071 RVA: 0x0017967F File Offset: 0x0017787F
			public DictionaryEnumerator(IDictionary<TKey, TValue> dictionary)
			{
				this.m_dictionary = dictionary;
				this.m_enumerator = this.m_dictionary.GetEnumerator();
			}

			// Token: 0x170012E2 RID: 4834
			// (get) Token: 0x06006DA8 RID: 28072 RVA: 0x0017969C File Offset: 0x0017789C
			public DictionaryEntry Entry
			{
				get
				{
					KeyValuePair<TKey, TValue> keyValuePair = this.m_enumerator.Current;
					object key = keyValuePair.Key;
					keyValuePair = this.m_enumerator.Current;
					return new DictionaryEntry(key, keyValuePair.Value);
				}
			}

			// Token: 0x170012E3 RID: 4835
			// (get) Token: 0x06006DA9 RID: 28073 RVA: 0x001796E0 File Offset: 0x001778E0
			public object Key
			{
				get
				{
					KeyValuePair<TKey, TValue> keyValuePair = this.m_enumerator.Current;
					return keyValuePair.Key;
				}
			}

			// Token: 0x170012E4 RID: 4836
			// (get) Token: 0x06006DAA RID: 28074 RVA: 0x00179708 File Offset: 0x00177908
			public object Value
			{
				get
				{
					KeyValuePair<TKey, TValue> keyValuePair = this.m_enumerator.Current;
					return keyValuePair.Value;
				}
			}

			// Token: 0x170012E5 RID: 4837
			// (get) Token: 0x06006DAB RID: 28075 RVA: 0x0017972D File Offset: 0x0017792D
			public object Current
			{
				get
				{
					return this.Entry;
				}
			}

			// Token: 0x06006DAC RID: 28076 RVA: 0x0017973A File Offset: 0x0017793A
			public bool MoveNext()
			{
				return this.m_enumerator.MoveNext();
			}

			// Token: 0x06006DAD RID: 28077 RVA: 0x00179747 File Offset: 0x00177947
			public void Reset()
			{
				this.m_enumerator.Reset();
			}

			// Token: 0x040034F0 RID: 13552
			private readonly IDictionary<TKey, TValue> m_dictionary;

			// Token: 0x040034F1 RID: 13553
			private IEnumerator<KeyValuePair<TKey, TValue>> m_enumerator;
		}

		// Token: 0x02000BA6 RID: 2982
		[DebuggerTypeProxy(typeof(Mscorlib_CollectionDebugView<>))]
		[DebuggerDisplay("Count = {Count}")]
		[__DynamicallyInvokable]
		[Serializable]
		public sealed class KeyCollection : ICollection<!0>, IEnumerable<!0>, IEnumerable, ICollection, IReadOnlyCollection<!0>
		{
			// Token: 0x06006DAE RID: 28078 RVA: 0x00179754 File Offset: 0x00177954
			internal KeyCollection(ICollection<TKey> collection)
			{
				if (collection == null)
				{
					ThrowHelper.ThrowArgumentNullException(ExceptionArgument.collection);
				}
				this.m_collection = collection;
			}

			// Token: 0x06006DAF RID: 28079 RVA: 0x0017976C File Offset: 0x0017796C
			[__DynamicallyInvokable]
			void ICollection<!0>.Add(TKey item)
			{
				ThrowHelper.ThrowNotSupportedException(ExceptionResource.NotSupported_ReadOnlyCollection);
			}

			// Token: 0x06006DB0 RID: 28080 RVA: 0x00179775 File Offset: 0x00177975
			[__DynamicallyInvokable]
			void ICollection<!0>.Clear()
			{
				ThrowHelper.ThrowNotSupportedException(ExceptionResource.NotSupported_ReadOnlyCollection);
			}

			// Token: 0x06006DB1 RID: 28081 RVA: 0x0017977E File Offset: 0x0017797E
			[__DynamicallyInvokable]
			bool ICollection<!0>.Contains(TKey item)
			{
				return this.m_collection.Contains(item);
			}

			// Token: 0x06006DB2 RID: 28082 RVA: 0x0017978C File Offset: 0x0017798C
			[__DynamicallyInvokable]
			public void CopyTo(TKey[] array, int arrayIndex)
			{
				this.m_collection.CopyTo(array, arrayIndex);
			}

			// Token: 0x170012E6 RID: 4838
			// (get) Token: 0x06006DB3 RID: 28083 RVA: 0x0017979B File Offset: 0x0017799B
			[__DynamicallyInvokable]
			public int Count
			{
				[__DynamicallyInvokable]
				get
				{
					return this.m_collection.Count;
				}
			}

			// Token: 0x170012E7 RID: 4839
			// (get) Token: 0x06006DB4 RID: 28084 RVA: 0x001797A8 File Offset: 0x001779A8
			[__DynamicallyInvokable]
			bool ICollection<!0>.IsReadOnly
			{
				[__DynamicallyInvokable]
				get
				{
					return true;
				}
			}

			// Token: 0x06006DB5 RID: 28085 RVA: 0x001797AB File Offset: 0x001779AB
			[__DynamicallyInvokable]
			bool ICollection<!0>.Remove(TKey item)
			{
				ThrowHelper.ThrowNotSupportedException(ExceptionResource.NotSupported_ReadOnlyCollection);
				return false;
			}

			// Token: 0x06006DB6 RID: 28086 RVA: 0x001797B5 File Offset: 0x001779B5
			[__DynamicallyInvokable]
			public IEnumerator<TKey> GetEnumerator()
			{
				return this.m_collection.GetEnumerator();
			}

			// Token: 0x06006DB7 RID: 28087 RVA: 0x001797C2 File Offset: 0x001779C2
			[__DynamicallyInvokable]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return this.m_collection.GetEnumerator();
			}

			// Token: 0x06006DB8 RID: 28088 RVA: 0x001797CF File Offset: 0x001779CF
			[__DynamicallyInvokable]
			void ICollection.CopyTo(Array array, int index)
			{
				ReadOnlyDictionaryHelpers.CopyToNonGenericICollectionHelper<TKey>(this.m_collection, array, index);
			}

			// Token: 0x170012E8 RID: 4840
			// (get) Token: 0x06006DB9 RID: 28089 RVA: 0x001797DE File Offset: 0x001779DE
			[__DynamicallyInvokable]
			bool ICollection.IsSynchronized
			{
				[__DynamicallyInvokable]
				get
				{
					return false;
				}
			}

			// Token: 0x170012E9 RID: 4841
			// (get) Token: 0x06006DBA RID: 28090 RVA: 0x001797E4 File Offset: 0x001779E4
			[__DynamicallyInvokable]
			object ICollection.SyncRoot
			{
				[__DynamicallyInvokable]
				get
				{
					if (this.m_syncRoot == null)
					{
						ICollection collection = this.m_collection as ICollection;
						if (collection != null)
						{
							this.m_syncRoot = collection.SyncRoot;
						}
						else
						{
							Interlocked.CompareExchange<object>(ref this.m_syncRoot, new object(), null);
						}
					}
					return this.m_syncRoot;
				}
			}

			// Token: 0x040034F2 RID: 13554
			private readonly ICollection<TKey> m_collection;

			// Token: 0x040034F3 RID: 13555
			[NonSerialized]
			private object m_syncRoot;
		}

		// Token: 0x02000BA7 RID: 2983
		[DebuggerTypeProxy(typeof(Mscorlib_CollectionDebugView<>))]
		[DebuggerDisplay("Count = {Count}")]
		[__DynamicallyInvokable]
		[Serializable]
		public sealed class ValueCollection : ICollection<!1>, IEnumerable<!1>, IEnumerable, ICollection, IReadOnlyCollection<!1>
		{
			// Token: 0x06006DBB RID: 28091 RVA: 0x0017982E File Offset: 0x00177A2E
			internal ValueCollection(ICollection<TValue> collection)
			{
				if (collection == null)
				{
					ThrowHelper.ThrowArgumentNullException(ExceptionArgument.collection);
				}
				this.m_collection = collection;
			}

			// Token: 0x06006DBC RID: 28092 RVA: 0x00179846 File Offset: 0x00177A46
			[__DynamicallyInvokable]
			void ICollection<!1>.Add(TValue item)
			{
				ThrowHelper.ThrowNotSupportedException(ExceptionResource.NotSupported_ReadOnlyCollection);
			}

			// Token: 0x06006DBD RID: 28093 RVA: 0x0017984F File Offset: 0x00177A4F
			[__DynamicallyInvokable]
			void ICollection<!1>.Clear()
			{
				ThrowHelper.ThrowNotSupportedException(ExceptionResource.NotSupported_ReadOnlyCollection);
			}

			// Token: 0x06006DBE RID: 28094 RVA: 0x00179858 File Offset: 0x00177A58
			[__DynamicallyInvokable]
			bool ICollection<!1>.Contains(TValue item)
			{
				return this.m_collection.Contains(item);
			}

			// Token: 0x06006DBF RID: 28095 RVA: 0x00179866 File Offset: 0x00177A66
			[__DynamicallyInvokable]
			public void CopyTo(TValue[] array, int arrayIndex)
			{
				this.m_collection.CopyTo(array, arrayIndex);
			}

			// Token: 0x170012EA RID: 4842
			// (get) Token: 0x06006DC0 RID: 28096 RVA: 0x00179875 File Offset: 0x00177A75
			[__DynamicallyInvokable]
			public int Count
			{
				[__DynamicallyInvokable]
				get
				{
					return this.m_collection.Count;
				}
			}

			// Token: 0x170012EB RID: 4843
			// (get) Token: 0x06006DC1 RID: 28097 RVA: 0x00179882 File Offset: 0x00177A82
			[__DynamicallyInvokable]
			bool ICollection<!1>.IsReadOnly
			{
				[__DynamicallyInvokable]
				get
				{
					return true;
				}
			}

			// Token: 0x06006DC2 RID: 28098 RVA: 0x00179885 File Offset: 0x00177A85
			[__DynamicallyInvokable]
			bool ICollection<!1>.Remove(TValue item)
			{
				ThrowHelper.ThrowNotSupportedException(ExceptionResource.NotSupported_ReadOnlyCollection);
				return false;
			}

			// Token: 0x06006DC3 RID: 28099 RVA: 0x0017988F File Offset: 0x00177A8F
			[__DynamicallyInvokable]
			public IEnumerator<TValue> GetEnumerator()
			{
				return this.m_collection.GetEnumerator();
			}

			// Token: 0x06006DC4 RID: 28100 RVA: 0x0017989C File Offset: 0x00177A9C
			[__DynamicallyInvokable]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return this.m_collection.GetEnumerator();
			}

			// Token: 0x06006DC5 RID: 28101 RVA: 0x001798A9 File Offset: 0x00177AA9
			[__DynamicallyInvokable]
			void ICollection.CopyTo(Array array, int index)
			{
				ReadOnlyDictionaryHelpers.CopyToNonGenericICollectionHelper<TValue>(this.m_collection, array, index);
			}

			// Token: 0x170012EC RID: 4844
			// (get) Token: 0x06006DC6 RID: 28102 RVA: 0x001798B8 File Offset: 0x00177AB8
			[__DynamicallyInvokable]
			bool ICollection.IsSynchronized
			{
				[__DynamicallyInvokable]
				get
				{
					return false;
				}
			}

			// Token: 0x170012ED RID: 4845
			// (get) Token: 0x06006DC7 RID: 28103 RVA: 0x001798BC File Offset: 0x00177ABC
			[__DynamicallyInvokable]
			object ICollection.SyncRoot
			{
				[__DynamicallyInvokable]
				get
				{
					if (this.m_syncRoot == null)
					{
						ICollection collection = this.m_collection as ICollection;
						if (collection != null)
						{
							this.m_syncRoot = collection.SyncRoot;
						}
						else
						{
							Interlocked.CompareExchange<object>(ref this.m_syncRoot, new object(), null);
						}
					}
					return this.m_syncRoot;
				}
			}

			// Token: 0x040034F4 RID: 13556
			private readonly ICollection<TValue> m_collection;

			// Token: 0x040034F5 RID: 13557
			[NonSerialized]
			private object m_syncRoot;
		}
	}
}
