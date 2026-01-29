using System;
using System.Collections;
using System.Runtime.InteropServices;

namespace System.Security.Policy
{
	// Token: 0x0200031B RID: 795
	[ComVisible(true)]
	public sealed class ApplicationTrustEnumerator : IEnumerator
	{
		// Token: 0x06002899 RID: 10393 RVA: 0x00095B35 File Offset: 0x00093D35
		private ApplicationTrustEnumerator()
		{
		}

		// Token: 0x0600289A RID: 10394 RVA: 0x00095B3D File Offset: 0x00093D3D
		[SecurityCritical]
		internal ApplicationTrustEnumerator(ApplicationTrustCollection trusts)
		{
			this.m_trusts = trusts;
			this.m_current = -1;
		}

		// Token: 0x17000565 RID: 1381
		// (get) Token: 0x0600289B RID: 10395 RVA: 0x00095B53 File Offset: 0x00093D53
		public ApplicationTrust Current
		{
			[SecuritySafeCritical]
			get
			{
				return this.m_trusts[this.m_current];
			}
		}

		// Token: 0x17000566 RID: 1382
		// (get) Token: 0x0600289C RID: 10396 RVA: 0x00095B66 File Offset: 0x00093D66
		object IEnumerator.Current
		{
			[SecuritySafeCritical]
			get
			{
				return this.m_trusts[this.m_current];
			}
		}

		// Token: 0x0600289D RID: 10397 RVA: 0x00095B79 File Offset: 0x00093D79
		[SecuritySafeCritical]
		public bool MoveNext()
		{
			if (this.m_current == this.m_trusts.Count - 1)
			{
				return false;
			}
			this.m_current++;
			return true;
		}

		// Token: 0x0600289E RID: 10398 RVA: 0x00095BA1 File Offset: 0x00093DA1
		public void Reset()
		{
			this.m_current = -1;
		}

		// Token: 0x04001068 RID: 4200
		[SecurityCritical]
		private ApplicationTrustCollection m_trusts;

		// Token: 0x04001069 RID: 4201
		private int m_current;
	}
}
