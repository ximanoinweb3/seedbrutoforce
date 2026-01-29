using System;
using System.Runtime.InteropServices;

namespace System.Collections
{
	// Token: 0x0200046C RID: 1132
	[ComVisible(true)]
	[__DynamicallyInvokable]
	[Serializable]
	public struct DictionaryEntry
	{
		// Token: 0x0600377A RID: 14202 RVA: 0x000D51CF File Offset: 0x000D33CF
		[__DynamicallyInvokable]
		public DictionaryEntry(object key, object value)
		{
			this._key = key;
			this._value = value;
		}

		// Token: 0x17000854 RID: 2132
		// (get) Token: 0x0600377B RID: 14203 RVA: 0x000D51DF File Offset: 0x000D33DF
		// (set) Token: 0x0600377C RID: 14204 RVA: 0x000D51E7 File Offset: 0x000D33E7
		[__DynamicallyInvokable]
		public object Key
		{
			[__DynamicallyInvokable]
			get
			{
				return this._key;
			}
			[__DynamicallyInvokable]
			set
			{
				this._key = value;
			}
		}

		// Token: 0x17000855 RID: 2133
		// (get) Token: 0x0600377D RID: 14205 RVA: 0x000D51F0 File Offset: 0x000D33F0
		// (set) Token: 0x0600377E RID: 14206 RVA: 0x000D51F8 File Offset: 0x000D33F8
		[__DynamicallyInvokable]
		public object Value
		{
			[__DynamicallyInvokable]
			get
			{
				return this._value;
			}
			[__DynamicallyInvokable]
			set
			{
				this._value = value;
			}
		}

		// Token: 0x04001845 RID: 6213
		private object _key;

		// Token: 0x04001846 RID: 6214
		private object _value;
	}
}
