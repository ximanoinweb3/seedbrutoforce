using System;
using System.Security;

namespace System.Threading
{
	// Token: 0x020004CE RID: 1230
	public class HostExecutionContext : IDisposable
	{
		// Token: 0x17000901 RID: 2305
		// (get) Token: 0x06003B15 RID: 15125 RVA: 0x000DF4D9 File Offset: 0x000DD6D9
		// (set) Token: 0x06003B16 RID: 15126 RVA: 0x000DF4E1 File Offset: 0x000DD6E1
		protected internal object State
		{
			get
			{
				return this.state;
			}
			set
			{
				this.state = value;
			}
		}

		// Token: 0x06003B17 RID: 15127 RVA: 0x000DF4EA File Offset: 0x000DD6EA
		public HostExecutionContext()
		{
		}

		// Token: 0x06003B18 RID: 15128 RVA: 0x000DF4F2 File Offset: 0x000DD6F2
		public HostExecutionContext(object state)
		{
			this.state = state;
		}

		// Token: 0x06003B19 RID: 15129 RVA: 0x000DF504 File Offset: 0x000DD704
		[SecuritySafeCritical]
		public virtual HostExecutionContext CreateCopy()
		{
			object obj = this.state;
			if (this.state is IUnknownSafeHandle)
			{
				obj = ((IUnknownSafeHandle)this.state).Clone();
			}
			return new HostExecutionContext(this.state);
		}

		// Token: 0x06003B1A RID: 15130 RVA: 0x000DF541 File Offset: 0x000DD741
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06003B1B RID: 15131 RVA: 0x000DF550 File Offset: 0x000DD750
		public virtual void Dispose(bool disposing)
		{
		}

		// Token: 0x040018E0 RID: 6368
		private object state;
	}
}
