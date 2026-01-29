using System;
using System.Collections;
using System.Runtime.CompilerServices;

namespace System.Runtime.InteropServices.WindowsRuntime
{
	// Token: 0x020009D5 RID: 2517
	internal sealed class CLRIReferenceArrayImpl<T> : CLRIPropertyValueImpl, IReferenceArray<!0>, IPropertyValue, ICustomPropertyProvider, IList, ICollection, IEnumerable
	{
		// Token: 0x0600640F RID: 25615 RVA: 0x0015421B File Offset: 0x0015241B
		public CLRIReferenceArrayImpl(PropertyType type, T[] obj) : base(type, obj)
		{
			this._value = obj;
			this._list = this._value;
		}

		// Token: 0x1700114C RID: 4428
		// (get) Token: 0x06006410 RID: 25616 RVA: 0x00154238 File Offset: 0x00152438
		public T[] Value
		{
			get
			{
				return this._value;
			}
		}

		// Token: 0x06006411 RID: 25617 RVA: 0x00154240 File Offset: 0x00152440
		public override string ToString()
		{
			if (this._value != null)
			{
				return this._value.ToString();
			}
			return base.ToString();
		}

		// Token: 0x06006412 RID: 25618 RVA: 0x0015425C File Offset: 0x0015245C
		ICustomProperty ICustomPropertyProvider.GetCustomProperty(string name)
		{
			return ICustomPropertyProviderImpl.CreateProperty(this._value, name);
		}

		// Token: 0x06006413 RID: 25619 RVA: 0x0015426A File Offset: 0x0015246A
		ICustomProperty ICustomPropertyProvider.GetIndexedProperty(string name, Type indexParameterType)
		{
			return ICustomPropertyProviderImpl.CreateIndexedProperty(this._value, name, indexParameterType);
		}

		// Token: 0x06006414 RID: 25620 RVA: 0x00154279 File Offset: 0x00152479
		string ICustomPropertyProvider.GetStringRepresentation()
		{
			return this._value.ToString();
		}

		// Token: 0x1700114D RID: 4429
		// (get) Token: 0x06006415 RID: 25621 RVA: 0x00154286 File Offset: 0x00152486
		Type ICustomPropertyProvider.Type
		{
			get
			{
				return this._value.GetType();
			}
		}

		// Token: 0x06006416 RID: 25622 RVA: 0x00154293 File Offset: 0x00152493
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this._value.GetEnumerator();
		}

		// Token: 0x1700114E RID: 4430
		object IList.this[int index]
		{
			get
			{
				return this._list[index];
			}
			set
			{
				this._list[index] = value;
			}
		}

		// Token: 0x06006419 RID: 25625 RVA: 0x001542BD File Offset: 0x001524BD
		int IList.Add(object value)
		{
			return this._list.Add(value);
		}

		// Token: 0x0600641A RID: 25626 RVA: 0x001542CB File Offset: 0x001524CB
		bool IList.Contains(object value)
		{
			return this._list.Contains(value);
		}

		// Token: 0x0600641B RID: 25627 RVA: 0x001542D9 File Offset: 0x001524D9
		void IList.Clear()
		{
			this._list.Clear();
		}

		// Token: 0x1700114F RID: 4431
		// (get) Token: 0x0600641C RID: 25628 RVA: 0x001542E6 File Offset: 0x001524E6
		bool IList.IsReadOnly
		{
			get
			{
				return this._list.IsReadOnly;
			}
		}

		// Token: 0x17001150 RID: 4432
		// (get) Token: 0x0600641D RID: 25629 RVA: 0x001542F3 File Offset: 0x001524F3
		bool IList.IsFixedSize
		{
			get
			{
				return this._list.IsFixedSize;
			}
		}

		// Token: 0x0600641E RID: 25630 RVA: 0x00154300 File Offset: 0x00152500
		int IList.IndexOf(object value)
		{
			return this._list.IndexOf(value);
		}

		// Token: 0x0600641F RID: 25631 RVA: 0x0015430E File Offset: 0x0015250E
		void IList.Insert(int index, object value)
		{
			this._list.Insert(index, value);
		}

		// Token: 0x06006420 RID: 25632 RVA: 0x0015431D File Offset: 0x0015251D
		void IList.Remove(object value)
		{
			this._list.Remove(value);
		}

		// Token: 0x06006421 RID: 25633 RVA: 0x0015432B File Offset: 0x0015252B
		void IList.RemoveAt(int index)
		{
			this._list.RemoveAt(index);
		}

		// Token: 0x06006422 RID: 25634 RVA: 0x00154339 File Offset: 0x00152539
		void ICollection.CopyTo(Array array, int index)
		{
			this._list.CopyTo(array, index);
		}

		// Token: 0x17001151 RID: 4433
		// (get) Token: 0x06006423 RID: 25635 RVA: 0x00154348 File Offset: 0x00152548
		int ICollection.Count
		{
			get
			{
				return this._list.Count;
			}
		}

		// Token: 0x17001152 RID: 4434
		// (get) Token: 0x06006424 RID: 25636 RVA: 0x00154355 File Offset: 0x00152555
		object ICollection.SyncRoot
		{
			get
			{
				return this._list.SyncRoot;
			}
		}

		// Token: 0x17001153 RID: 4435
		// (get) Token: 0x06006425 RID: 25637 RVA: 0x00154362 File Offset: 0x00152562
		bool ICollection.IsSynchronized
		{
			get
			{
				return this._list.IsSynchronized;
			}
		}

		// Token: 0x06006426 RID: 25638 RVA: 0x00154370 File Offset: 0x00152570
		[FriendAccessAllowed]
		internal static object UnboxHelper(object wrapper)
		{
			IReferenceArray<T> referenceArray = (IReferenceArray<!0>)wrapper;
			return referenceArray.Value;
		}

		// Token: 0x04002C7A RID: 11386
		private T[] _value;

		// Token: 0x04002C7B RID: 11387
		private IList _list;
	}
}
