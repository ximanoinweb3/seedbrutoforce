using System;
using System.Collections;

namespace System.Runtime.Remoting.Messaging
{
	// Token: 0x02000839 RID: 2105
	internal class MessageDictionaryEnumerator : IDictionaryEnumerator, IEnumerator
	{
		// Token: 0x060059FD RID: 23037 RVA: 0x0013B0FB File Offset: 0x001392FB
		public MessageDictionaryEnumerator(MessageDictionary md, IDictionary hashtable)
		{
			this._md = md;
			if (hashtable != null)
			{
				this._enumHash = hashtable.GetEnumerator();
				return;
			}
			this._enumHash = null;
		}

		// Token: 0x17000F49 RID: 3913
		// (get) Token: 0x060059FE RID: 23038 RVA: 0x0013B128 File Offset: 0x00139328
		public object Key
		{
			get
			{
				if (this.i < 0)
				{
					throw new InvalidOperationException(Environment.GetResourceString("InvalidOperation_InternalState"));
				}
				if (this.i < this._md._keys.Length)
				{
					return this._md._keys[this.i];
				}
				return this._enumHash.Key;
			}
		}

		// Token: 0x17000F4A RID: 3914
		// (get) Token: 0x060059FF RID: 23039 RVA: 0x0013B184 File Offset: 0x00139384
		public object Value
		{
			get
			{
				if (this.i < 0)
				{
					throw new InvalidOperationException(Environment.GetResourceString("InvalidOperation_InternalState"));
				}
				if (this.i < this._md._keys.Length)
				{
					return this._md.GetMessageValue(this.i);
				}
				return this._enumHash.Value;
			}
		}

		// Token: 0x06005A00 RID: 23040 RVA: 0x0013B1DC File Offset: 0x001393DC
		public bool MoveNext()
		{
			if (this.i == -2)
			{
				throw new InvalidOperationException(Environment.GetResourceString("InvalidOperation_InternalState"));
			}
			this.i++;
			if (this.i < this._md._keys.Length)
			{
				return true;
			}
			if (this._enumHash != null && this._enumHash.MoveNext())
			{
				return true;
			}
			this.i = -2;
			return false;
		}

		// Token: 0x17000F4B RID: 3915
		// (get) Token: 0x06005A01 RID: 23041 RVA: 0x0013B248 File Offset: 0x00139448
		public object Current
		{
			get
			{
				return this.Entry;
			}
		}

		// Token: 0x17000F4C RID: 3916
		// (get) Token: 0x06005A02 RID: 23042 RVA: 0x0013B255 File Offset: 0x00139455
		public DictionaryEntry Entry
		{
			get
			{
				return new DictionaryEntry(this.Key, this.Value);
			}
		}

		// Token: 0x06005A03 RID: 23043 RVA: 0x0013B268 File Offset: 0x00139468
		public void Reset()
		{
			this.i = -1;
			if (this._enumHash != null)
			{
				this._enumHash.Reset();
			}
		}

		// Token: 0x0400288B RID: 10379
		private int i = -1;

		// Token: 0x0400288C RID: 10380
		private IDictionaryEnumerator _enumHash;

		// Token: 0x0400288D RID: 10381
		private MessageDictionary _md;
	}
}
