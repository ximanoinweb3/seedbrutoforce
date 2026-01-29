using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace System.Security.Principal
{
	// Token: 0x02000309 RID: 777
	[ComVisible(false)]
	internal class IdentityReferenceEnumerator : IEnumerator<IdentityReference>, IDisposable, IEnumerator
	{
		// Token: 0x060027E8 RID: 10216 RVA: 0x00092AEC File Offset: 0x00090CEC
		internal IdentityReferenceEnumerator(IdentityReferenceCollection collection)
		{
			if (collection == null)
			{
				throw new ArgumentNullException("collection");
			}
			this._Collection = collection;
			this._Current = -1;
		}

		// Token: 0x17000543 RID: 1347
		// (get) Token: 0x060027E9 RID: 10217 RVA: 0x00092B10 File Offset: 0x00090D10
		object IEnumerator.Current
		{
			get
			{
				return this._Collection.Identities[this._Current];
			}
		}

		// Token: 0x17000544 RID: 1348
		// (get) Token: 0x060027EA RID: 10218 RVA: 0x00092B28 File Offset: 0x00090D28
		public IdentityReference Current
		{
			get
			{
				return ((IEnumerator)this).Current as IdentityReference;
			}
		}

		// Token: 0x060027EB RID: 10219 RVA: 0x00092B35 File Offset: 0x00090D35
		public bool MoveNext()
		{
			this._Current++;
			return this._Current < this._Collection.Count;
		}

		// Token: 0x060027EC RID: 10220 RVA: 0x00092B58 File Offset: 0x00090D58
		public void Reset()
		{
			this._Current = -1;
		}

		// Token: 0x060027ED RID: 10221 RVA: 0x00092B61 File Offset: 0x00090D61
		public void Dispose()
		{
		}

		// Token: 0x04000FD6 RID: 4054
		private int _Current;

		// Token: 0x04000FD7 RID: 4055
		private readonly IdentityReferenceCollection _Collection;
	}
}
