using System;
using System.Collections;

namespace System.Runtime.Remoting.Channels
{
	// Token: 0x02000826 RID: 2086
	internal class AggregateDictionary : IDictionary, ICollection, IEnumerable
	{
		// Token: 0x0600592C RID: 22828 RVA: 0x00138F93 File Offset: 0x00137193
		public AggregateDictionary(ICollection dictionaries)
		{
			this._dictionaries = dictionaries;
		}

		// Token: 0x17000EFB RID: 3835
		public virtual object this[object key]
		{
			get
			{
				foreach (object obj in this._dictionaries)
				{
					IDictionary dictionary = (IDictionary)obj;
					if (dictionary.Contains(key))
					{
						return dictionary[key];
					}
				}
				return null;
			}
			set
			{
				foreach (object obj in this._dictionaries)
				{
					IDictionary dictionary = (IDictionary)obj;
					if (dictionary.Contains(key))
					{
						dictionary[key] = value;
					}
				}
			}
		}

		// Token: 0x17000EFC RID: 3836
		// (get) Token: 0x0600592F RID: 22831 RVA: 0x00139070 File Offset: 0x00137270
		public virtual ICollection Keys
		{
			get
			{
				ArrayList arrayList = new ArrayList();
				foreach (object obj in this._dictionaries)
				{
					IDictionary dictionary = (IDictionary)obj;
					ICollection keys = dictionary.Keys;
					if (keys != null)
					{
						foreach (object value in keys)
						{
							arrayList.Add(value);
						}
					}
				}
				return arrayList;
			}
		}

		// Token: 0x17000EFD RID: 3837
		// (get) Token: 0x06005930 RID: 22832 RVA: 0x00139120 File Offset: 0x00137320
		public virtual ICollection Values
		{
			get
			{
				ArrayList arrayList = new ArrayList();
				foreach (object obj in this._dictionaries)
				{
					IDictionary dictionary = (IDictionary)obj;
					ICollection values = dictionary.Values;
					if (values != null)
					{
						foreach (object value in values)
						{
							arrayList.Add(value);
						}
					}
				}
				return arrayList;
			}
		}

		// Token: 0x06005931 RID: 22833 RVA: 0x001391D0 File Offset: 0x001373D0
		public virtual bool Contains(object key)
		{
			foreach (object obj in this._dictionaries)
			{
				IDictionary dictionary = (IDictionary)obj;
				if (dictionary.Contains(key))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x17000EFE RID: 3838
		// (get) Token: 0x06005932 RID: 22834 RVA: 0x00139234 File Offset: 0x00137434
		public virtual bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000EFF RID: 3839
		// (get) Token: 0x06005933 RID: 22835 RVA: 0x00139237 File Offset: 0x00137437
		public virtual bool IsFixedSize
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06005934 RID: 22836 RVA: 0x0013923A File Offset: 0x0013743A
		public virtual void Add(object key, object value)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06005935 RID: 22837 RVA: 0x00139241 File Offset: 0x00137441
		public virtual void Clear()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06005936 RID: 22838 RVA: 0x00139248 File Offset: 0x00137448
		public virtual void Remove(object key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06005937 RID: 22839 RVA: 0x0013924F File Offset: 0x0013744F
		public virtual IDictionaryEnumerator GetEnumerator()
		{
			return new DictionaryEnumeratorByKeys(this);
		}

		// Token: 0x06005938 RID: 22840 RVA: 0x00139257 File Offset: 0x00137457
		public virtual void CopyTo(Array array, int index)
		{
			throw new NotSupportedException();
		}

		// Token: 0x17000F00 RID: 3840
		// (get) Token: 0x06005939 RID: 22841 RVA: 0x00139260 File Offset: 0x00137460
		public virtual int Count
		{
			get
			{
				int num = 0;
				foreach (object obj in this._dictionaries)
				{
					IDictionary dictionary = (IDictionary)obj;
					num += dictionary.Count;
				}
				return num;
			}
		}

		// Token: 0x17000F01 RID: 3841
		// (get) Token: 0x0600593A RID: 22842 RVA: 0x001392C0 File Offset: 0x001374C0
		public virtual object SyncRoot
		{
			get
			{
				return this;
			}
		}

		// Token: 0x17000F02 RID: 3842
		// (get) Token: 0x0600593B RID: 22843 RVA: 0x001392C3 File Offset: 0x001374C3
		public virtual bool IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600593C RID: 22844 RVA: 0x001392C6 File Offset: 0x001374C6
		IEnumerator IEnumerable.GetEnumerator()
		{
			return new DictionaryEnumeratorByKeys(this);
		}

		// Token: 0x04002849 RID: 10313
		private ICollection _dictionaries;
	}
}
