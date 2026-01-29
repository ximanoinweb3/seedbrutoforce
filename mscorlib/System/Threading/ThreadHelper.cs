using System;
using System.Security;

namespace System.Threading
{
	// Token: 0x020004E7 RID: 1255
	internal class ThreadHelper
	{
		// Token: 0x06003BF4 RID: 15348 RVA: 0x000E16E5 File Offset: 0x000DF8E5
		internal ThreadHelper(Delegate start)
		{
			this._start = start;
		}

		// Token: 0x06003BF5 RID: 15349 RVA: 0x000E16F4 File Offset: 0x000DF8F4
		internal void SetExecutionContextHelper(ExecutionContext ec)
		{
			this._executionContext = ec;
		}

		// Token: 0x06003BF6 RID: 15350 RVA: 0x000E1700 File Offset: 0x000DF900
		[SecurityCritical]
		private static void ThreadStart_Context(object state)
		{
			ThreadHelper threadHelper = (ThreadHelper)state;
			if (threadHelper._start is ThreadStart)
			{
				((ThreadStart)threadHelper._start)();
				return;
			}
			((ParameterizedThreadStart)threadHelper._start)(threadHelper._startArg);
		}

		// Token: 0x06003BF7 RID: 15351 RVA: 0x000E1748 File Offset: 0x000DF948
		[SecurityCritical]
		internal void ThreadStart(object obj)
		{
			this._startArg = obj;
			if (this._executionContext != null)
			{
				ExecutionContext.Run(this._executionContext, ThreadHelper._ccb, this);
				return;
			}
			((ParameterizedThreadStart)this._start)(obj);
		}

		// Token: 0x06003BF8 RID: 15352 RVA: 0x000E177C File Offset: 0x000DF97C
		[SecurityCritical]
		internal void ThreadStart()
		{
			if (this._executionContext != null)
			{
				ExecutionContext.Run(this._executionContext, ThreadHelper._ccb, this);
				return;
			}
			((ThreadStart)this._start)();
		}

		// Token: 0x04001928 RID: 6440
		private Delegate _start;

		// Token: 0x04001929 RID: 6441
		private object _startArg;

		// Token: 0x0400192A RID: 6442
		private ExecutionContext _executionContext;

		// Token: 0x0400192B RID: 6443
		[SecurityCritical]
		internal static ContextCallback _ccb = new ContextCallback(ThreadHelper.ThreadStart_Context);
	}
}
