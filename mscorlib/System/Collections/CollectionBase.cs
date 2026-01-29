using System;
using System.Runtime.InteropServices;

namespace System.Collections
{
	// Token: 0x0200045F RID: 1119
	[ComVisible(true)]
	[__DynamicallyInvokable]
	[Serializable]
	public abstract class CollectionBase : IList, ICollection, IEnumerable
	{
		// Token: 0x0600364F RID: 13903 RVA: 0x000D0BF8 File Offset: 0x000CEDF8
		protected CollectionBase()
		{
			this.list = new ArrayList();
		}

		// Token: 0x06003650 RID: 13904 RVA: 0x000D0C0B File Offset: 0x000CEE0B
		protected CollectionBase(int capacity)
		{
			this.list = new ArrayList(capacity);
		}

		// Token: 0x1700080C RID: 2060
		// (get) Token: 0x06003651 RID: 13905 RVA: 0x000D0C1F File Offset: 0x000CEE1F
		protected ArrayList InnerList
		{
			get
			{
				if (this.list == null)
				{
					this.list = new ArrayList();
				}
				return this.list;
			}
		}

		// Token: 0x1700080D RID: 2061
		// (get) Token: 0x06003652 RID: 13906 RVA: 0x000D0C3A File Offset: 0x000CEE3A
		protected IList List
		{
			get
			{
				return this;
			}
		}

		// Token: 0x1700080E RID: 2062
		// (get) Token: 0x06003653 RID: 13907 RVA: 0x000D0C3D File Offset: 0x000CEE3D
		// (set) Token: 0x06003654 RID: 13908 RVA: 0x000D0C4A File Offset: 0x000CEE4A
		[ComVisible(false)]
		public int Capacity
		{
			get
			{
				return this.InnerList.Capacity;
			}
			set
			{
				this.InnerList.Capacity = value;
			}
		}

		// Token: 0x1700080F RID: 2063
		// (get) Token: 0x06003655 RID: 13909 RVA: 0x000D0C58 File Offset: 0x000CEE58
		public int Count
		{
			[__DynamicallyInvokable]
			get
			{
				if (this.list != null)
				{
					return this.list.Count;
				}
				return 0;
			}
		}

		// Token: 0x06003656 RID: 13910 RVA: 0x000D0C6F File Offset: 0x000CEE6F
		[__DynamicallyInvokable]
		public void Clear()
		{
			this.OnClear();
			this.InnerList.Clear();
			this.OnClearComplete();
		}

		// Token: 0x06003657 RID: 13911 RVA: 0x000D0C88 File Offset: 0x000CEE88
		[__DynamicallyInvokable]
		public void RemoveAt(int index)
		{
			if (index < 0 || index >= this.Count)
			{
				throw new ArgumentOutOfRangeException("index", Environment.GetResourceString("ArgumentOutOfRange_Index"));
			}
			object value = this.InnerList[index];
			this.OnValidate(value);
			this.OnRemove(index, value);
			this.InnerList.RemoveAt(index);
			try
			{
				this.OnRemoveComplete(index, value);
			}
			catch
			{
				this.InnerList.Insert(index, value);
				throw;
			}
		}

		// Token: 0x17000810 RID: 2064
		// (get) Token: 0x06003658 RID: 13912 RVA: 0x000D0D0C File Offset: 0x000CEF0C
		bool IList.IsReadOnly
		{
			get
			{
				return this.InnerList.IsReadOnly;
			}
		}

		// Token: 0x17000811 RID: 2065
		// (get) Token: 0x06003659 RID: 13913 RVA: 0x000D0D19 File Offset: 0x000CEF19
		bool IList.IsFixedSize
		{
			get
			{
				return this.InnerList.IsFixedSize;
			}
		}

		// Token: 0x17000812 RID: 2066
		// (get) Token: 0x0600365A RID: 13914 RVA: 0x000D0D26 File Offset: 0x000CEF26
		bool ICollection.IsSynchronized
		{
			get
			{
				return this.InnerList.IsSynchronized;
			}
		}

		// Token: 0x17000813 RID: 2067
		// (get) Token: 0x0600365B RID: 13915 RVA: 0x000D0D33 File Offset: 0x000CEF33
		object ICollection.SyncRoot
		{
			get
			{
				return this.InnerList.SyncRoot;
			}
		}

		// Token: 0x0600365C RID: 13916 RVA: 0x000D0D40 File Offset: 0x000CEF40
		void ICollection.CopyTo(Array array, int index)
		{
			this.InnerList.CopyTo(array, index);
		}

		// Token: 0x17000814 RID: 2068
		object IList.this[int index]
		{
			get
			{
				if (index < 0 || index >= this.Count)
				{
					throw new ArgumentOutOfRangeException("index", Environment.GetResourceString("ArgumentOutOfRange_Index"));
				}
				return this.InnerList[index];
			}
			set
			{
				if (index < 0 || index >= this.Count)
				{
					throw new ArgumentOutOfRangeException("index", Environment.GetResourceString("ArgumentOutOfRange_Index"));
				}
				this.OnValidate(value);
				object obj = this.InnerList[index];
				this.OnSet(index, obj, value);
				this.InnerList[index] = value;
				try
				{
					this.OnSetComplete(index, obj, value);
				}
				catch
				{
					this.InnerList[index] = obj;
					throw;
				}
			}
		}

		// Token: 0x0600365F RID: 13919 RVA: 0x000D0E04 File Offset: 0x000CF004
		bool IList.Contains(object value)
		{
			return this.InnerList.Contains(value);
		}

		// Token: 0x06003660 RID: 13920 RVA: 0x000D0E14 File Offset: 0x000CF014
		int IList.Add(object value)
		{
			this.OnValidate(value);
			this.OnInsert(this.InnerList.Count, value);
			int num = this.InnerList.Add(value);
			try
			{
				this.OnInsertComplete(num, value);
			}
			catch
			{
				this.InnerList.RemoveAt(num);
				throw;
			}
			return num;
		}

		// Token: 0x06003661 RID: 13921 RVA: 0x000D0E74 File Offset: 0x000CF074
		void IList.Remove(object value)
		{
			this.OnValidate(value);
			int num = this.InnerList.IndexOf(value);
			if (num < 0)
			{
				throw new ArgumentException(Environment.GetResourceString("Arg_RemoveArgNotFound"));
			}
			this.OnRemove(num, value);
			this.InnerList.RemoveAt(num);
			try
			{
				this.OnRemoveComplete(num, value);
			}
			catch
			{
				this.InnerList.Insert(num, value);
				throw;
			}
		}

		// Token: 0x06003662 RID: 13922 RVA: 0x000D0EE8 File Offset: 0x000CF0E8
		int IList.IndexOf(object value)
		{
			return this.InnerList.IndexOf(value);
		}

		// Token: 0x06003663 RID: 13923 RVA: 0x000D0EF8 File Offset: 0x000CF0F8
		void IList.Insert(int index, object value)
		{
			if (index < 0 || index > this.Count)
			{
				throw new ArgumentOutOfRangeException("index", Environment.GetResourceString("ArgumentOutOfRange_Index"));
			}
			this.OnValidate(value);
			this.OnInsert(index, value);
			this.InnerList.Insert(index, value);
			try
			{
				this.OnInsertComplete(index, value);
			}
			catch
			{
				this.InnerList.RemoveAt(index);
				throw;
			}
		}

		// Token: 0x06003664 RID: 13924 RVA: 0x000D0F6C File Offset: 0x000CF16C
		[__DynamicallyInvokable]
		public IEnumerator GetEnumerator()
		{
			return this.InnerList.GetEnumerator();
		}

		// Token: 0x06003665 RID: 13925 RVA: 0x000D0F79 File Offset: 0x000CF179
		protected virtual void OnSet(int index, object oldValue, object newValue)
		{
		}

		// Token: 0x06003666 RID: 13926 RVA: 0x000D0F7B File Offset: 0x000CF17B
		protected virtual void OnInsert(int index, object value)
		{
		}

		// Token: 0x06003667 RID: 13927 RVA: 0x000D0F7D File Offset: 0x000CF17D
		protected virtual void OnClear()
		{
		}

		// Token: 0x06003668 RID: 13928 RVA: 0x000D0F7F File Offset: 0x000CF17F
		protected virtual void OnRemove(int index, object value)
		{
		}

		// Token: 0x06003669 RID: 13929 RVA: 0x000D0F81 File Offset: 0x000CF181
		protected virtual void OnValidate(object value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
		}

		// Token: 0x0600366A RID: 13930 RVA: 0x000D0F91 File Offset: 0x000CF191
		protected virtual void OnSetComplete(int index, object oldValue, object newValue)
		{
		}

		// Token: 0x0600366B RID: 13931 RVA: 0x000D0F93 File Offset: 0x000CF193
		protected virtual void OnInsertComplete(int index, object value)
		{
		}

		// Token: 0x0600366C RID: 13932 RVA: 0x000D0F95 File Offset: 0x000CF195
		protected virtual void OnClearComplete()
		{
		}

		// Token: 0x0600366D RID: 13933 RVA: 0x000D0F97 File Offset: 0x000CF197
		protected virtual void OnRemoveComplete(int index, object value)
		{
		}

		// Token: 0x040017FD RID: 6141
		private ArrayList list;
	}
}
