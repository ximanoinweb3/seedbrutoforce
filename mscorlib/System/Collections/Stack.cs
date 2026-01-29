using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Threading;

namespace System.Collections
{
	// Token: 0x02000465 RID: 1125
	[DebuggerTypeProxy(typeof(Stack.StackDebugView))]
	[DebuggerDisplay("Count = {Count}")]
	[ComVisible(true)]
	[Serializable]
	public class Stack : ICollection, IEnumerable, ICloneable
	{
		// Token: 0x060036F9 RID: 14073 RVA: 0x000D2DED File Offset: 0x000D0FED
		public Stack()
		{
			this._array = new object[10];
			this._size = 0;
			this._version = 0;
		}

		// Token: 0x060036FA RID: 14074 RVA: 0x000D2E10 File Offset: 0x000D1010
		public Stack(int initialCapacity)
		{
			if (initialCapacity < 0)
			{
				throw new ArgumentOutOfRangeException("initialCapacity", Environment.GetResourceString("ArgumentOutOfRange_NeedNonNegNum"));
			}
			if (initialCapacity < 10)
			{
				initialCapacity = 10;
			}
			this._array = new object[initialCapacity];
			this._size = 0;
			this._version = 0;
		}

		// Token: 0x060036FB RID: 14075 RVA: 0x000D2E60 File Offset: 0x000D1060
		public Stack(ICollection col) : this((col == null) ? 32 : col.Count)
		{
			if (col == null)
			{
				throw new ArgumentNullException("col");
			}
			foreach (object obj in col)
			{
				this.Push(obj);
			}
		}

		// Token: 0x17000833 RID: 2099
		// (get) Token: 0x060036FC RID: 14076 RVA: 0x000D2EAB File Offset: 0x000D10AB
		public virtual int Count
		{
			get
			{
				return this._size;
			}
		}

		// Token: 0x17000834 RID: 2100
		// (get) Token: 0x060036FD RID: 14077 RVA: 0x000D2EB3 File Offset: 0x000D10B3
		public virtual bool IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000835 RID: 2101
		// (get) Token: 0x060036FE RID: 14078 RVA: 0x000D2EB6 File Offset: 0x000D10B6
		public virtual object SyncRoot
		{
			get
			{
				if (this._syncRoot == null)
				{
					Interlocked.CompareExchange<object>(ref this._syncRoot, new object(), null);
				}
				return this._syncRoot;
			}
		}

		// Token: 0x060036FF RID: 14079 RVA: 0x000D2ED8 File Offset: 0x000D10D8
		public virtual void Clear()
		{
			Array.Clear(this._array, 0, this._size);
			this._size = 0;
			this._version++;
		}

		// Token: 0x06003700 RID: 14080 RVA: 0x000D2F04 File Offset: 0x000D1104
		public virtual object Clone()
		{
			Stack stack = new Stack(this._size);
			stack._size = this._size;
			Array.Copy(this._array, 0, stack._array, 0, this._size);
			stack._version = this._version;
			return stack;
		}

		// Token: 0x06003701 RID: 14081 RVA: 0x000D2F50 File Offset: 0x000D1150
		public virtual bool Contains(object obj)
		{
			int size = this._size;
			while (size-- > 0)
			{
				if (obj == null)
				{
					if (this._array[size] == null)
					{
						return true;
					}
				}
				else if (this._array[size] != null && this._array[size].Equals(obj))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06003702 RID: 14082 RVA: 0x000D2F9C File Offset: 0x000D119C
		public virtual void CopyTo(Array array, int index)
		{
			if (array == null)
			{
				throw new ArgumentNullException("array");
			}
			if (array.Rank != 1)
			{
				throw new ArgumentException(Environment.GetResourceString("Arg_RankMultiDimNotSupported"));
			}
			if (index < 0)
			{
				throw new ArgumentOutOfRangeException("index", Environment.GetResourceString("ArgumentOutOfRange_NeedNonNegNum"));
			}
			if (array.Length - index < this._size)
			{
				throw new ArgumentException(Environment.GetResourceString("Argument_InvalidOffLen"));
			}
			int i = 0;
			if (array is object[])
			{
				object[] array2 = (object[])array;
				while (i < this._size)
				{
					array2[i + index] = this._array[this._size - i - 1];
					i++;
				}
				return;
			}
			while (i < this._size)
			{
				array.SetValue(this._array[this._size - i - 1], i + index);
				i++;
			}
		}

		// Token: 0x06003703 RID: 14083 RVA: 0x000D3067 File Offset: 0x000D1267
		public virtual IEnumerator GetEnumerator()
		{
			return new Stack.StackEnumerator(this);
		}

		// Token: 0x06003704 RID: 14084 RVA: 0x000D306F File Offset: 0x000D126F
		public virtual object Peek()
		{
			if (this._size == 0)
			{
				throw new InvalidOperationException(Environment.GetResourceString("InvalidOperation_EmptyStack"));
			}
			return this._array[this._size - 1];
		}

		// Token: 0x06003705 RID: 14085 RVA: 0x000D3098 File Offset: 0x000D1298
		public virtual object Pop()
		{
			if (this._size == 0)
			{
				throw new InvalidOperationException(Environment.GetResourceString("InvalidOperation_EmptyStack"));
			}
			this._version++;
			object[] array = this._array;
			int num = this._size - 1;
			this._size = num;
			object result = array[num];
			this._array[this._size] = null;
			return result;
		}

		// Token: 0x06003706 RID: 14086 RVA: 0x000D30F4 File Offset: 0x000D12F4
		public virtual void Push(object obj)
		{
			if (this._size == this._array.Length)
			{
				object[] array = new object[2 * this._array.Length];
				Array.Copy(this._array, 0, array, 0, this._size);
				this._array = array;
			}
			object[] array2 = this._array;
			int size = this._size;
			this._size = size + 1;
			array2[size] = obj;
			this._version++;
		}

		// Token: 0x06003707 RID: 14087 RVA: 0x000D3163 File Offset: 0x000D1363
		[HostProtection(SecurityAction.LinkDemand, Synchronization = true)]
		public static Stack Synchronized(Stack stack)
		{
			if (stack == null)
			{
				throw new ArgumentNullException("stack");
			}
			return new Stack.SyncStack(stack);
		}

		// Token: 0x06003708 RID: 14088 RVA: 0x000D317C File Offset: 0x000D137C
		public virtual object[] ToArray()
		{
			object[] array = new object[this._size];
			for (int i = 0; i < this._size; i++)
			{
				array[i] = this._array[this._size - i - 1];
			}
			return array;
		}

		// Token: 0x04001817 RID: 6167
		private object[] _array;

		// Token: 0x04001818 RID: 6168
		private int _size;

		// Token: 0x04001819 RID: 6169
		private int _version;

		// Token: 0x0400181A RID: 6170
		[NonSerialized]
		private object _syncRoot;

		// Token: 0x0400181B RID: 6171
		private const int _defaultCapacity = 10;

		// Token: 0x02000B78 RID: 2936
		[Serializable]
		private class SyncStack : Stack
		{
			// Token: 0x06006C90 RID: 27792 RVA: 0x0017686C File Offset: 0x00174A6C
			internal SyncStack(Stack stack)
			{
				this._s = stack;
				this._root = stack.SyncRoot;
			}

			// Token: 0x17001285 RID: 4741
			// (get) Token: 0x06006C91 RID: 27793 RVA: 0x00176887 File Offset: 0x00174A87
			public override bool IsSynchronized
			{
				get
				{
					return true;
				}
			}

			// Token: 0x17001286 RID: 4742
			// (get) Token: 0x06006C92 RID: 27794 RVA: 0x0017688A File Offset: 0x00174A8A
			public override object SyncRoot
			{
				get
				{
					return this._root;
				}
			}

			// Token: 0x17001287 RID: 4743
			// (get) Token: 0x06006C93 RID: 27795 RVA: 0x00176894 File Offset: 0x00174A94
			public override int Count
			{
				get
				{
					object root = this._root;
					int count;
					lock (root)
					{
						count = this._s.Count;
					}
					return count;
				}
			}

			// Token: 0x06006C94 RID: 27796 RVA: 0x001768DC File Offset: 0x00174ADC
			public override bool Contains(object obj)
			{
				object root = this._root;
				bool result;
				lock (root)
				{
					result = this._s.Contains(obj);
				}
				return result;
			}

			// Token: 0x06006C95 RID: 27797 RVA: 0x00176924 File Offset: 0x00174B24
			public override object Clone()
			{
				object root = this._root;
				object result;
				lock (root)
				{
					result = new Stack.SyncStack((Stack)this._s.Clone());
				}
				return result;
			}

			// Token: 0x06006C96 RID: 27798 RVA: 0x00176978 File Offset: 0x00174B78
			public override void Clear()
			{
				object root = this._root;
				lock (root)
				{
					this._s.Clear();
				}
			}

			// Token: 0x06006C97 RID: 27799 RVA: 0x001769C0 File Offset: 0x00174BC0
			public override void CopyTo(Array array, int arrayIndex)
			{
				object root = this._root;
				lock (root)
				{
					this._s.CopyTo(array, arrayIndex);
				}
			}

			// Token: 0x06006C98 RID: 27800 RVA: 0x00176A08 File Offset: 0x00174C08
			public override void Push(object value)
			{
				object root = this._root;
				lock (root)
				{
					this._s.Push(value);
				}
			}

			// Token: 0x06006C99 RID: 27801 RVA: 0x00176A50 File Offset: 0x00174C50
			public override object Pop()
			{
				object root = this._root;
				object result;
				lock (root)
				{
					result = this._s.Pop();
				}
				return result;
			}

			// Token: 0x06006C9A RID: 27802 RVA: 0x00176A98 File Offset: 0x00174C98
			public override IEnumerator GetEnumerator()
			{
				object root = this._root;
				IEnumerator enumerator;
				lock (root)
				{
					enumerator = this._s.GetEnumerator();
				}
				return enumerator;
			}

			// Token: 0x06006C9B RID: 27803 RVA: 0x00176AE0 File Offset: 0x00174CE0
			public override object Peek()
			{
				object root = this._root;
				object result;
				lock (root)
				{
					result = this._s.Peek();
				}
				return result;
			}

			// Token: 0x06006C9C RID: 27804 RVA: 0x00176B28 File Offset: 0x00174D28
			public override object[] ToArray()
			{
				object root = this._root;
				object[] result;
				lock (root)
				{
					result = this._s.ToArray();
				}
				return result;
			}

			// Token: 0x0400346A RID: 13418
			private Stack _s;

			// Token: 0x0400346B RID: 13419
			private object _root;
		}

		// Token: 0x02000B79 RID: 2937
		[Serializable]
		private class StackEnumerator : IEnumerator, ICloneable
		{
			// Token: 0x06006C9D RID: 27805 RVA: 0x00176B70 File Offset: 0x00174D70
			internal StackEnumerator(Stack stack)
			{
				this._stack = stack;
				this._version = this._stack._version;
				this._index = -2;
				this.currentElement = null;
			}

			// Token: 0x06006C9E RID: 27806 RVA: 0x00176B9F File Offset: 0x00174D9F
			public object Clone()
			{
				return base.MemberwiseClone();
			}

			// Token: 0x06006C9F RID: 27807 RVA: 0x00176BA8 File Offset: 0x00174DA8
			public virtual bool MoveNext()
			{
				if (this._version != this._stack._version)
				{
					throw new InvalidOperationException(Environment.GetResourceString("InvalidOperation_EnumFailedVersion"));
				}
				bool flag;
				if (this._index == -2)
				{
					this._index = this._stack._size - 1;
					flag = (this._index >= 0);
					if (flag)
					{
						this.currentElement = this._stack._array[this._index];
					}
					return flag;
				}
				if (this._index == -1)
				{
					return false;
				}
				int num = this._index - 1;
				this._index = num;
				flag = (num >= 0);
				if (flag)
				{
					this.currentElement = this._stack._array[this._index];
				}
				else
				{
					this.currentElement = null;
				}
				return flag;
			}

			// Token: 0x17001288 RID: 4744
			// (get) Token: 0x06006CA0 RID: 27808 RVA: 0x00176C67 File Offset: 0x00174E67
			public virtual object Current
			{
				get
				{
					if (this._index == -2)
					{
						throw new InvalidOperationException(Environment.GetResourceString("InvalidOperation_EnumNotStarted"));
					}
					if (this._index == -1)
					{
						throw new InvalidOperationException(Environment.GetResourceString("InvalidOperation_EnumEnded"));
					}
					return this.currentElement;
				}
			}

			// Token: 0x06006CA1 RID: 27809 RVA: 0x00176CA2 File Offset: 0x00174EA2
			public virtual void Reset()
			{
				if (this._version != this._stack._version)
				{
					throw new InvalidOperationException(Environment.GetResourceString("InvalidOperation_EnumFailedVersion"));
				}
				this._index = -2;
				this.currentElement = null;
			}

			// Token: 0x0400346C RID: 13420
			private Stack _stack;

			// Token: 0x0400346D RID: 13421
			private int _index;

			// Token: 0x0400346E RID: 13422
			private int _version;

			// Token: 0x0400346F RID: 13423
			private object currentElement;
		}

		// Token: 0x02000B7A RID: 2938
		internal class StackDebugView
		{
			// Token: 0x06006CA2 RID: 27810 RVA: 0x00176CD6 File Offset: 0x00174ED6
			public StackDebugView(Stack stack)
			{
				if (stack == null)
				{
					throw new ArgumentNullException("stack");
				}
				this.stack = stack;
			}

			// Token: 0x17001289 RID: 4745
			// (get) Token: 0x06006CA3 RID: 27811 RVA: 0x00176CF3 File Offset: 0x00174EF3
			[DebuggerBrowsable(DebuggerBrowsableState.RootHidden)]
			public object[] Items
			{
				get
				{
					return this.stack.ToArray();
				}
			}

			// Token: 0x04003470 RID: 13424
			private Stack stack;
		}
	}
}
