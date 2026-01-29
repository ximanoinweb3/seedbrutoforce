using System;
using System.Collections;

namespace System.Security.AccessControl
{
	// Token: 0x0200020A RID: 522
	public sealed class AceEnumerator : IEnumerator
	{
		// Token: 0x06001E83 RID: 7811 RVA: 0x0006AC53 File Offset: 0x00068E53
		internal AceEnumerator(GenericAcl collection)
		{
			if (collection == null)
			{
				throw new ArgumentNullException("collection");
			}
			this._acl = collection;
			this.Reset();
		}

		// Token: 0x1700037A RID: 890
		// (get) Token: 0x06001E84 RID: 7812 RVA: 0x0006AC76 File Offset: 0x00068E76
		object IEnumerator.Current
		{
			get
			{
				if (this._current == -1 || this._current >= this._acl.Count)
				{
					throw new InvalidOperationException(Environment.GetResourceString("Arg_InvalidOperationException"));
				}
				return this._acl[this._current];
			}
		}

		// Token: 0x1700037B RID: 891
		// (get) Token: 0x06001E85 RID: 7813 RVA: 0x0006ACB5 File Offset: 0x00068EB5
		public GenericAce Current
		{
			get
			{
				return ((IEnumerator)this).Current as GenericAce;
			}
		}

		// Token: 0x06001E86 RID: 7814 RVA: 0x0006ACC2 File Offset: 0x00068EC2
		public bool MoveNext()
		{
			this._current++;
			return this._current < this._acl.Count;
		}

		// Token: 0x06001E87 RID: 7815 RVA: 0x0006ACE5 File Offset: 0x00068EE5
		public void Reset()
		{
			this._current = -1;
		}

		// Token: 0x04000B03 RID: 2819
		private int _current;

		// Token: 0x04000B04 RID: 2820
		private readonly GenericAcl _acl;
	}
}
