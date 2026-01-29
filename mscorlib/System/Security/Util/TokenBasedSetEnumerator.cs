using System;

namespace System.Security.Util
{
	// Token: 0x02000352 RID: 850
	internal struct TokenBasedSetEnumerator
	{
		// Token: 0x06002B4D RID: 11085 RVA: 0x000A153F File Offset: 0x0009F73F
		public bool MoveNext()
		{
			return this._tb != null && this._tb.MoveNext(ref this);
		}

		// Token: 0x06002B4E RID: 11086 RVA: 0x000A1557 File Offset: 0x0009F757
		public void Reset()
		{
			this.Index = -1;
			this.Current = null;
		}

		// Token: 0x06002B4F RID: 11087 RVA: 0x000A1567 File Offset: 0x0009F767
		public TokenBasedSetEnumerator(TokenBasedSet tb)
		{
			this.Index = -1;
			this.Current = null;
			this._tb = tb;
		}

		// Token: 0x0400111D RID: 4381
		public object Current;

		// Token: 0x0400111E RID: 4382
		public int Index;

		// Token: 0x0400111F RID: 4383
		private TokenBasedSet _tb;
	}
}
