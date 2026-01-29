using System;
using System.Collections;

namespace System.Security
{
	// Token: 0x020001DB RID: 475
	internal class PermissionSetEnumerator : IEnumerator
	{
		// Token: 0x1700033C RID: 828
		// (get) Token: 0x06001CB9 RID: 7353 RVA: 0x0006246C File Offset: 0x0006066C
		public object Current
		{
			get
			{
				return this.enm.Current;
			}
		}

		// Token: 0x06001CBA RID: 7354 RVA: 0x00062479 File Offset: 0x00060679
		public bool MoveNext()
		{
			return this.enm.MoveNext();
		}

		// Token: 0x06001CBB RID: 7355 RVA: 0x00062486 File Offset: 0x00060686
		public void Reset()
		{
			this.enm.Reset();
		}

		// Token: 0x06001CBC RID: 7356 RVA: 0x00062493 File Offset: 0x00060693
		internal PermissionSetEnumerator(PermissionSet permSet)
		{
			this.enm = new PermissionSetEnumeratorInternal(permSet);
		}

		// Token: 0x04000A08 RID: 2568
		private PermissionSetEnumeratorInternal enm;
	}
}
