using System;
using System.Collections;

namespace System.Runtime.Remoting.Channels
{
	// Token: 0x02000825 RID: 2085
	internal class DictionaryEnumeratorByKeys : IDictionaryEnumerator, IEnumerator
	{
		// Token: 0x06005925 RID: 22821 RVA: 0x00138F19 File Offset: 0x00137119
		public DictionaryEnumeratorByKeys(IDictionary properties)
		{
			this._properties = properties;
			this._keyEnum = properties.Keys.GetEnumerator();
		}

		// Token: 0x06005926 RID: 22822 RVA: 0x00138F39 File Offset: 0x00137139
		public bool MoveNext()
		{
			return this._keyEnum.MoveNext();
		}

		// Token: 0x06005927 RID: 22823 RVA: 0x00138F46 File Offset: 0x00137146
		public void Reset()
		{
			this._keyEnum.Reset();
		}

		// Token: 0x17000EF7 RID: 3831
		// (get) Token: 0x06005928 RID: 22824 RVA: 0x00138F53 File Offset: 0x00137153
		public object Current
		{
			get
			{
				return this.Entry;
			}
		}

		// Token: 0x17000EF8 RID: 3832
		// (get) Token: 0x06005929 RID: 22825 RVA: 0x00138F60 File Offset: 0x00137160
		public DictionaryEntry Entry
		{
			get
			{
				return new DictionaryEntry(this.Key, this.Value);
			}
		}

		// Token: 0x17000EF9 RID: 3833
		// (get) Token: 0x0600592A RID: 22826 RVA: 0x00138F73 File Offset: 0x00137173
		public object Key
		{
			get
			{
				return this._keyEnum.Current;
			}
		}

		// Token: 0x17000EFA RID: 3834
		// (get) Token: 0x0600592B RID: 22827 RVA: 0x00138F80 File Offset: 0x00137180
		public object Value
		{
			get
			{
				return this._properties[this.Key];
			}
		}

		// Token: 0x04002847 RID: 10311
		private IDictionary _properties;

		// Token: 0x04002848 RID: 10312
		private IEnumerator _keyEnum;
	}
}
