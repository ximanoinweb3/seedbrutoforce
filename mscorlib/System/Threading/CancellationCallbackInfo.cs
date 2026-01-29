using System;
using System.Security;

namespace System.Threading
{
	// Token: 0x0200051A RID: 1306
	internal class CancellationCallbackInfo
	{
		// Token: 0x06003E41 RID: 15937 RVA: 0x000E7648 File Offset: 0x000E5848
		internal CancellationCallbackInfo(Action<object> callback, object stateForCallback, SynchronizationContext targetSyncContext, ExecutionContext targetExecutionContext, CancellationTokenSource cancellationTokenSource)
		{
			this.Callback = callback;
			this.StateForCallback = stateForCallback;
			this.TargetSyncContext = targetSyncContext;
			this.TargetExecutionContext = targetExecutionContext;
			this.CancellationTokenSource = cancellationTokenSource;
		}

		// Token: 0x06003E42 RID: 15938 RVA: 0x000E7678 File Offset: 0x000E5878
		[SecuritySafeCritical]
		internal void ExecuteCallback()
		{
			if (this.TargetExecutionContext != null)
			{
				ContextCallback contextCallback = CancellationCallbackInfo.s_executionContextCallback;
				if (contextCallback == null)
				{
					contextCallback = (CancellationCallbackInfo.s_executionContextCallback = new ContextCallback(CancellationCallbackInfo.ExecutionContextCallback));
				}
				ExecutionContext.Run(this.TargetExecutionContext, contextCallback, this);
				return;
			}
			CancellationCallbackInfo.ExecutionContextCallback(this);
		}

		// Token: 0x06003E43 RID: 15939 RVA: 0x000E76C0 File Offset: 0x000E58C0
		[SecurityCritical]
		private static void ExecutionContextCallback(object obj)
		{
			CancellationCallbackInfo cancellationCallbackInfo = obj as CancellationCallbackInfo;
			cancellationCallbackInfo.Callback(cancellationCallbackInfo.StateForCallback);
		}

		// Token: 0x040019F3 RID: 6643
		internal readonly Action<object> Callback;

		// Token: 0x040019F4 RID: 6644
		internal readonly object StateForCallback;

		// Token: 0x040019F5 RID: 6645
		internal readonly SynchronizationContext TargetSyncContext;

		// Token: 0x040019F6 RID: 6646
		internal readonly ExecutionContext TargetExecutionContext;

		// Token: 0x040019F7 RID: 6647
		internal readonly CancellationTokenSource CancellationTokenSource;

		// Token: 0x040019F8 RID: 6648
		[SecurityCritical]
		private static ContextCallback s_executionContextCallback;
	}
}
