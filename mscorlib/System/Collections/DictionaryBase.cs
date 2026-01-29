using System;
using System.Runtime.InteropServices;

namespace System.Collections
{
	// Token: 0x02000460 RID: 1120
	[ComVisible(true)]
	[Serializable]
	public abstract class DictionaryBase : IDictionary, ICollection, IEnumerable
	{
		// Token: 0x17000815 RID: 2069
		// (get) Token: 0x0600366E RID: 13934 RVA: 0x000D0F99 File Offset: 0x000CF199
		protected Hashtable InnerHashtable
		{
			get
			{
				if (this.hashtable == null)
				{
					this.hashtable = new Hashtable();
				}
				return this.hashtable;
			}
		}

		// Token: 0x17000816 RID: 2070
		// (get) Token: 0x0600366F RID: 13935 RVA: 0x000D0FB4 File Offset: 0x000CF1B4
		protected IDictionary Dictionary
		{
			get
			{
				return this;
			}
		}

		// Token: 0x17000817 RID: 2071
		// (get) Token: 0x06003670 RID: 13936 RVA: 0x000D0FB7 File Offset: 0x000CF1B7
		public int Count
		{
			get
			{
				if (this.hashtable != null)
				{
					return this.hashtable.Count;
				}
				return 0;
			}
		}

		// Token: 0x17000818 RID: 2072
		// (get) Token: 0x06003671 RID: 13937 RVA: 0x000D0FCE File Offset: 0x000CF1CE
		bool IDictionary.IsReadOnly
		{
			get
			{
				return this.InnerHashtable.IsReadOnly;
			}
		}

		// Token: 0x17000819 RID: 2073
		// (get) Token: 0x06003672 RID: 13938 RVA: 0x000D0FDB File Offset: 0x000CF1DB
		bool IDictionary.IsFixedSize
		{
			get
			{
				return this.InnerHashtable.IsFixedSize;
			}
		}

		// Token: 0x1700081A RID: 2074
		// (get) Token: 0x06003673 RID: 13939 RVA: 0x000D0FE8 File Offset: 0x000CF1E8
		bool ICollection.IsSynchronized
		{
			get
			{
				return this.InnerHashtable.IsSynchronized;
			}
		}

		// Token: 0x1700081B RID: 2075
		// (get) Token: 0x06003674 RID: 13940 RVA: 0x000D0FF5 File Offset: 0x000CF1F5
		ICollection IDictionary.Keys
		{
			get
			{
				return this.InnerHashtable.Keys;
			}
		}

		// Token: 0x1700081C RID: 2076
		// (get) Token: 0x06003675 RID: 13941 RVA: 0x000D1002 File Offset: 0x000CF202
		object ICollection.SyncRoot
		{
			get
			{
				return this.InnerHashtable.SyncRoot;
			}
		}

		// Token: 0x1700081D RID: 2077
		// (get) Token: 0x06003676 RID: 13942 RVA: 0x000D100F File Offset: 0x000CF20F
		ICollection IDictionary.Values
		{
			get
			{
				return this.InnerHashtable.Values;
			}
		}

		// Token: 0x06003677 RID: 13943 RVA: 0x000D101C File Offset: 0x000CF21C
		public void CopyTo(Array array, int index)
		{
			this.InnerHashtable.CopyTo(array, index);
		}

		// Token: 0x1700081E RID: 2078
		object IDictionary.this[object key]
		{
			get
			{
				object obj = this.InnerHashtable[key];
				this.OnGet(key, obj);
				return obj;
			}
			set
			{
				this.OnValidate(key, value);
				bool flag = true;
				object obj = this.InnerHashtable[key];
				if (obj == null)
				{
					flag = this.InnerHashtable.Contains(key);
				}
				this.OnSet(key, obj, value);
				this.InnerHashtable[key] = value;
				try
				{
					this.OnSetComplete(key, obj, value);
				}
				catch
				{
					if (flag)
					{
						this.InnerHashtable[key] = obj;
					}
					else
					{
						this.InnerHashtable.Remove(key);
					}
					throw;
				}
			}
		}

		// Token: 0x0600367A RID: 13946 RVA: 0x000D10D8 File Offset: 0x000CF2D8
		bool IDictionary.Contains(object key)
		{
			return this.InnerHashtable.Contains(key);
		}

		// Token: 0x0600367B RID: 13947 RVA: 0x000D10E8 File Offset: 0x000CF2E8
		void IDictionary.Add(object key, object value)
		{
			this.OnValidate(key, value);
			this.OnInsert(key, value);
			this.InnerHashtable.Add(key, value);
			try
			{
				this.OnInsertComplete(key, value);
			}
			catch
			{
				this.InnerHashtable.Remove(key);
				throw;
			}
		}

		// Token: 0x0600367C RID: 13948 RVA: 0x000D113C File Offset: 0x000CF33C
		public void Clear()
		{
			this.OnClear();
			this.InnerHashtable.Clear();
			this.OnClearComplete();
		}

		// Token: 0x0600367D RID: 13949 RVA: 0x000D1158 File Offset: 0x000CF358
		void IDictionary.Remove(object key)
		{
			if (this.InnerHashtable.Contains(key))
			{
				object value = this.InnerHashtable[key];
				this.OnValidate(key, value);
				this.OnRemove(key, value);
				this.InnerHashtable.Remove(key);
				try
				{
					this.OnRemoveComplete(key, value);
				}
				catch
				{
					this.InnerHashtable.Add(key, value);
					throw;
				}
			}
		}

		// Token: 0x0600367E RID: 13950 RVA: 0x000D11C8 File Offset: 0x000CF3C8
		public IDictionaryEnumerator GetEnumerator()
		{
			return this.InnerHashtable.GetEnumerator();
		}

		// Token: 0x0600367F RID: 13951 RVA: 0x000D11D5 File Offset: 0x000CF3D5
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.InnerHashtable.GetEnumerator();
		}

		// Token: 0x06003680 RID: 13952 RVA: 0x000D11E2 File Offset: 0x000CF3E2
		protected virtual object OnGet(object key, object currentValue)
		{
			return currentValue;
		}

		// Token: 0x06003681 RID: 13953 RVA: 0x000D11E5 File Offset: 0x000CF3E5
		protected virtual void OnSet(object key, object oldValue, object newValue)
		{
		}

		// Token: 0x06003682 RID: 13954 RVA: 0x000D11E7 File Offset: 0x000CF3E7
		protected virtual void OnInsert(object key, object value)
		{
		}

		// Token: 0x06003683 RID: 13955 RVA: 0x000D11E9 File Offset: 0x000CF3E9
		protected virtual void OnClear()
		{
		}

		// Token: 0x06003684 RID: 13956 RVA: 0x000D11EB File Offset: 0x000CF3EB
		protected virtual void OnRemove(object key, object value)
		{
		}

		// Token: 0x06003685 RID: 13957 RVA: 0x000D11ED File Offset: 0x000CF3ED
		protected virtual void OnValidate(object key, object value)
		{
		}

		// Token: 0x06003686 RID: 13958 RVA: 0x000D11EF File Offset: 0x000CF3EF
		protected virtual void OnSetComplete(object key, object oldValue, object newValue)
		{
		}

		// Token: 0x06003687 RID: 13959 RVA: 0x000D11F1 File Offset: 0x000CF3F1
		protected virtual void OnInsertComplete(object key, object value)
		{
		}

		// Token: 0x06003688 RID: 13960 RVA: 0x000D11F3 File Offset: 0x000CF3F3
		protected virtual void OnClearComplete()
		{
		}

		// Token: 0x06003689 RID: 13961 RVA: 0x000D11F5 File Offset: 0x000CF3F5
		protected virtual void OnRemoveComplete(object key, object value)
		{
		}

		// Token: 0x040017FE RID: 6142
		private Hashtable hashtable;
	}
}
