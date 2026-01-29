using System;
using System.Runtime.CompilerServices;
using System.Security;

namespace System.Threading.Tasks
{
	// Token: 0x0200055B RID: 1371
	internal sealed class BeginEndAwaitableAdapter : ICriticalNotifyCompletion, INotifyCompletion
	{
		// Token: 0x06004173 RID: 16755 RVA: 0x000F3976 File Offset: 0x000F1B76
		public BeginEndAwaitableAdapter GetAwaiter()
		{
			return this;
		}

		// Token: 0x170009CE RID: 2510
		// (get) Token: 0x06004174 RID: 16756 RVA: 0x000F3979 File Offset: 0x000F1B79
		public bool IsCompleted
		{
			get
			{
				return this._continuation == BeginEndAwaitableAdapter.CALLBACK_RAN;
			}
		}

		// Token: 0x06004175 RID: 16757 RVA: 0x000F398B File Offset: 0x000F1B8B
		[SecurityCritical]
		public void UnsafeOnCompleted(Action continuation)
		{
			this.OnCompleted(continuation);
		}

		// Token: 0x06004176 RID: 16758 RVA: 0x000F3994 File Offset: 0x000F1B94
		public void OnCompleted(Action continuation)
		{
			if (this._continuation == BeginEndAwaitableAdapter.CALLBACK_RAN || Interlocked.CompareExchange<Action>(ref this._continuation, continuation, null) == BeginEndAwaitableAdapter.CALLBACK_RAN)
			{
				Task.Run(continuation);
			}
		}

		// Token: 0x06004177 RID: 16759 RVA: 0x000F39C8 File Offset: 0x000F1BC8
		public IAsyncResult GetResult()
		{
			IAsyncResult asyncResult = this._asyncResult;
			this._asyncResult = null;
			this._continuation = null;
			return asyncResult;
		}

		// Token: 0x04001AFD RID: 6909
		private static readonly Action CALLBACK_RAN = delegate()
		{
		};

		// Token: 0x04001AFE RID: 6910
		private IAsyncResult _asyncResult;

		// Token: 0x04001AFF RID: 6911
		private Action _continuation;

		// Token: 0x04001B00 RID: 6912
		public static readonly AsyncCallback Callback = delegate(IAsyncResult asyncResult)
		{
			BeginEndAwaitableAdapter beginEndAwaitableAdapter = (BeginEndAwaitableAdapter)asyncResult.AsyncState;
			beginEndAwaitableAdapter._asyncResult = asyncResult;
			Action action = Interlocked.Exchange<Action>(ref beginEndAwaitableAdapter._continuation, BeginEndAwaitableAdapter.CALLBACK_RAN);
			if (action != null)
			{
				action();
			}
		};
	}
}
