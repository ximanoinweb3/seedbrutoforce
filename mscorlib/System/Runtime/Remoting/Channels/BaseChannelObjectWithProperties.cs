using System;
using System.Collections;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;

namespace System.Runtime.Remoting.Channels
{
	// Token: 0x02000824 RID: 2084
	[SecurityCritical]
	[ComVisible(true)]
	[SecurityPermission(SecurityAction.InheritanceDemand, Flags = SecurityPermissionFlag.Infrastructure)]
	public abstract class BaseChannelObjectWithProperties : IDictionary, ICollection, IEnumerable
	{
		// Token: 0x17000EEE RID: 3822
		// (get) Token: 0x06005914 RID: 22804 RVA: 0x00138DAD File Offset: 0x00136FAD
		public virtual IDictionary Properties
		{
			[SecurityCritical]
			get
			{
				return this;
			}
		}

		// Token: 0x17000EEF RID: 3823
		public virtual object this[object key]
		{
			[SecuritySafeCritical]
			get
			{
				return null;
			}
			[SecuritySafeCritical]
			set
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17000EF0 RID: 3824
		// (get) Token: 0x06005917 RID: 22807 RVA: 0x00138DBA File Offset: 0x00136FBA
		public virtual ICollection Keys
		{
			[SecuritySafeCritical]
			get
			{
				return null;
			}
		}

		// Token: 0x17000EF1 RID: 3825
		// (get) Token: 0x06005918 RID: 22808 RVA: 0x00138DC0 File Offset: 0x00136FC0
		public virtual ICollection Values
		{
			[SecuritySafeCritical]
			get
			{
				ICollection keys = this.Keys;
				if (keys == null)
				{
					return null;
				}
				ArrayList arrayList = new ArrayList();
				foreach (object key in keys)
				{
					arrayList.Add(this[key]);
				}
				return arrayList;
			}
		}

		// Token: 0x06005919 RID: 22809 RVA: 0x00138E2C File Offset: 0x0013702C
		[SecuritySafeCritical]
		public virtual bool Contains(object key)
		{
			if (key == null)
			{
				return false;
			}
			ICollection keys = this.Keys;
			if (keys == null)
			{
				return false;
			}
			string text = key as string;
			foreach (object obj in keys)
			{
				if (text != null)
				{
					string text2 = obj as string;
					if (text2 != null)
					{
						if (string.Compare(text, text2, StringComparison.OrdinalIgnoreCase) == 0)
						{
							return true;
						}
						continue;
					}
				}
				if (key.Equals(obj))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x17000EF2 RID: 3826
		// (get) Token: 0x0600591A RID: 22810 RVA: 0x00138EC0 File Offset: 0x001370C0
		public virtual bool IsReadOnly
		{
			[SecuritySafeCritical]
			get
			{
				return false;
			}
		}

		// Token: 0x17000EF3 RID: 3827
		// (get) Token: 0x0600591B RID: 22811 RVA: 0x00138EC3 File Offset: 0x001370C3
		public virtual bool IsFixedSize
		{
			[SecuritySafeCritical]
			get
			{
				return true;
			}
		}

		// Token: 0x0600591C RID: 22812 RVA: 0x00138EC6 File Offset: 0x001370C6
		[SecuritySafeCritical]
		public virtual void Add(object key, object value)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600591D RID: 22813 RVA: 0x00138ECD File Offset: 0x001370CD
		[SecuritySafeCritical]
		public virtual void Clear()
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600591E RID: 22814 RVA: 0x00138ED4 File Offset: 0x001370D4
		[SecuritySafeCritical]
		public virtual void Remove(object key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600591F RID: 22815 RVA: 0x00138EDB File Offset: 0x001370DB
		[SecuritySafeCritical]
		public virtual IDictionaryEnumerator GetEnumerator()
		{
			return new DictionaryEnumeratorByKeys(this);
		}

		// Token: 0x06005920 RID: 22816 RVA: 0x00138EE3 File Offset: 0x001370E3
		[SecuritySafeCritical]
		public virtual void CopyTo(Array array, int index)
		{
			throw new NotSupportedException();
		}

		// Token: 0x17000EF4 RID: 3828
		// (get) Token: 0x06005921 RID: 22817 RVA: 0x00138EEC File Offset: 0x001370EC
		public virtual int Count
		{
			[SecuritySafeCritical]
			get
			{
				ICollection keys = this.Keys;
				if (keys == null)
				{
					return 0;
				}
				return keys.Count;
			}
		}

		// Token: 0x17000EF5 RID: 3829
		// (get) Token: 0x06005922 RID: 22818 RVA: 0x00138F0B File Offset: 0x0013710B
		public virtual object SyncRoot
		{
			[SecuritySafeCritical]
			get
			{
				return this;
			}
		}

		// Token: 0x17000EF6 RID: 3830
		// (get) Token: 0x06005923 RID: 22819 RVA: 0x00138F0E File Offset: 0x0013710E
		public virtual bool IsSynchronized
		{
			[SecuritySafeCritical]
			get
			{
				return false;
			}
		}

		// Token: 0x06005924 RID: 22820 RVA: 0x00138F11 File Offset: 0x00137111
		[SecuritySafeCritical]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return new DictionaryEnumeratorByKeys(this);
		}
	}
}
