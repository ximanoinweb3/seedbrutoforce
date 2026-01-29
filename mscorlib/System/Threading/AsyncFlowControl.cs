using System;
using System.Security;

namespace System.Threading
{
	// Token: 0x020004CA RID: 1226
	public struct AsyncFlowControl : IDisposable
	{
		// Token: 0x06003AC4 RID: 15044 RVA: 0x000DE838 File Offset: 0x000DCA38
		[SecurityCritical]
		internal void Setup(SecurityContextDisableFlow flags)
		{
			this.useEC = false;
			Thread currentThread = Thread.CurrentThread;
			this._sc = currentThread.GetMutableExecutionContext().SecurityContext;
			this._sc._disableFlow = flags;
			this._thread = currentThread;
		}

		// Token: 0x06003AC5 RID: 15045 RVA: 0x000DE878 File Offset: 0x000DCA78
		[SecurityCritical]
		internal void Setup()
		{
			this.useEC = true;
			Thread currentThread = Thread.CurrentThread;
			this._ec = currentThread.GetMutableExecutionContext();
			this._ec.isFlowSuppressed = true;
			this._thread = currentThread;
		}

		// Token: 0x06003AC6 RID: 15046 RVA: 0x000DE8B1 File Offset: 0x000DCAB1
		public void Dispose()
		{
			this.Undo();
		}

		// Token: 0x06003AC7 RID: 15047 RVA: 0x000DE8BC File Offset: 0x000DCABC
		[SecuritySafeCritical]
		public void Undo()
		{
			if (this._thread == null)
			{
				throw new InvalidOperationException(Environment.GetResourceString("InvalidOperation_CannotUseAFCMultiple"));
			}
			if (this._thread != Thread.CurrentThread)
			{
				throw new InvalidOperationException(Environment.GetResourceString("InvalidOperation_CannotUseAFCOtherThread"));
			}
			if (this.useEC)
			{
				if (Thread.CurrentThread.GetMutableExecutionContext() != this._ec)
				{
					throw new InvalidOperationException(Environment.GetResourceString("InvalidOperation_AsyncFlowCtrlCtxMismatch"));
				}
				ExecutionContext.RestoreFlow();
			}
			else
			{
				if (!Thread.CurrentThread.GetExecutionContextReader().SecurityContext.IsSame(this._sc))
				{
					throw new InvalidOperationException(Environment.GetResourceString("InvalidOperation_AsyncFlowCtrlCtxMismatch"));
				}
				SecurityContext.RestoreFlow();
			}
			this._thread = null;
		}

		// Token: 0x06003AC8 RID: 15048 RVA: 0x000DE96D File Offset: 0x000DCB6D
		public override int GetHashCode()
		{
			if (this._thread != null)
			{
				return this._thread.GetHashCode();
			}
			return this.ToString().GetHashCode();
		}

		// Token: 0x06003AC9 RID: 15049 RVA: 0x000DE994 File Offset: 0x000DCB94
		public override bool Equals(object obj)
		{
			return obj is AsyncFlowControl && this.Equals((AsyncFlowControl)obj);
		}

		// Token: 0x06003ACA RID: 15050 RVA: 0x000DE9AC File Offset: 0x000DCBAC
		public bool Equals(AsyncFlowControl obj)
		{
			return obj.useEC == this.useEC && obj._ec == this._ec && obj._sc == this._sc && obj._thread == this._thread;
		}

		// Token: 0x06003ACB RID: 15051 RVA: 0x000DE9E8 File Offset: 0x000DCBE8
		public static bool operator ==(AsyncFlowControl a, AsyncFlowControl b)
		{
			return a.Equals(b);
		}

		// Token: 0x06003ACC RID: 15052 RVA: 0x000DE9F2 File Offset: 0x000DCBF2
		public static bool operator !=(AsyncFlowControl a, AsyncFlowControl b)
		{
			return !(a == b);
		}

		// Token: 0x040018CF RID: 6351
		private bool useEC;

		// Token: 0x040018D0 RID: 6352
		private ExecutionContext _ec;

		// Token: 0x040018D1 RID: 6353
		private SecurityContext _sc;

		// Token: 0x040018D2 RID: 6354
		private Thread _thread;
	}
}
