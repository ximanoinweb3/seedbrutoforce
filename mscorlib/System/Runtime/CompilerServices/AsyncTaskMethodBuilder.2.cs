using System;
using System.Diagnostics;
using System.Security;
using System.Security.Permissions;
using System.Threading;
using System.Threading.Tasks;

namespace System.Runtime.CompilerServices
{
	// Token: 0x020008C3 RID: 2243
	[__DynamicallyInvokable]
	[HostProtection(SecurityAction.LinkDemand, Synchronization = true, ExternalThreading = true)]
	public struct AsyncTaskMethodBuilder<TResult>
	{
		// Token: 0x06005CF7 RID: 23799 RVA: 0x00145F0C File Offset: 0x0014410C
		[__DynamicallyInvokable]
		public static AsyncTaskMethodBuilder<TResult> Create()
		{
			return default(AsyncTaskMethodBuilder<!0>);
		}

		// Token: 0x06005CF8 RID: 23800 RVA: 0x00145F24 File Offset: 0x00144124
		[SecuritySafeCritical]
		[DebuggerStepThrough]
		[__DynamicallyInvokable]
		public void Start<TStateMachine>(ref TStateMachine stateMachine) where TStateMachine : IAsyncStateMachine
		{
			if (stateMachine == null)
			{
				throw new ArgumentNullException("stateMachine");
			}
			ExecutionContextSwitcher executionContextSwitcher = default(ExecutionContextSwitcher);
			RuntimeHelpers.PrepareConstrainedRegions();
			try
			{
				ExecutionContext.EstablishCopyOnWriteScope(ref executionContextSwitcher);
				stateMachine.MoveNext();
			}
			finally
			{
				executionContextSwitcher.Undo();
			}
		}

		// Token: 0x06005CF9 RID: 23801 RVA: 0x00145F84 File Offset: 0x00144184
		[__DynamicallyInvokable]
		public void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			this.m_coreState.SetStateMachine(stateMachine);
		}

		// Token: 0x06005CFA RID: 23802 RVA: 0x00145F94 File Offset: 0x00144194
		[__DynamicallyInvokable]
		public void AwaitOnCompleted<TAwaiter, TStateMachine>(ref TAwaiter awaiter, ref TStateMachine stateMachine) where TAwaiter : INotifyCompletion where TStateMachine : IAsyncStateMachine
		{
			try
			{
				AsyncMethodBuilderCore.MoveNextRunner runner = null;
				Action completionAction = this.m_coreState.GetCompletionAction(AsyncCausalityTracer.LoggingOn ? this.Task : null, ref runner);
				if (this.m_coreState.m_stateMachine == null)
				{
					Task<TResult> task = this.Task;
					this.m_coreState.PostBoxInitialization(stateMachine, runner, task);
				}
				awaiter.OnCompleted(completionAction);
			}
			catch (Exception exception)
			{
				AsyncMethodBuilderCore.ThrowAsync(exception, null);
			}
		}

		// Token: 0x06005CFB RID: 23803 RVA: 0x00146018 File Offset: 0x00144218
		[SecuritySafeCritical]
		[__DynamicallyInvokable]
		public void AwaitUnsafeOnCompleted<TAwaiter, TStateMachine>(ref TAwaiter awaiter, ref TStateMachine stateMachine) where TAwaiter : ICriticalNotifyCompletion where TStateMachine : IAsyncStateMachine
		{
			try
			{
				AsyncMethodBuilderCore.MoveNextRunner runner = null;
				Action completionAction = this.m_coreState.GetCompletionAction(AsyncCausalityTracer.LoggingOn ? this.Task : null, ref runner);
				if (this.m_coreState.m_stateMachine == null)
				{
					Task<TResult> task = this.Task;
					this.m_coreState.PostBoxInitialization(stateMachine, runner, task);
				}
				awaiter.UnsafeOnCompleted(completionAction);
			}
			catch (Exception exception)
			{
				AsyncMethodBuilderCore.ThrowAsync(exception, null);
			}
		}

		// Token: 0x17001015 RID: 4117
		// (get) Token: 0x06005CFC RID: 23804 RVA: 0x0014609C File Offset: 0x0014429C
		[__DynamicallyInvokable]
		public Task<TResult> Task
		{
			[__DynamicallyInvokable]
			get
			{
				Task<TResult> task = this.m_task;
				if (task == null)
				{
					task = (this.m_task = new Task<!0>());
				}
				return task;
			}
		}

		// Token: 0x06005CFD RID: 23805 RVA: 0x001460C4 File Offset: 0x001442C4
		[__DynamicallyInvokable]
		public void SetResult(TResult result)
		{
			Task<TResult> task = this.m_task;
			if (task == null)
			{
				this.m_task = this.GetTaskForResult(result);
				return;
			}
			if (AsyncCausalityTracer.LoggingOn)
			{
				AsyncCausalityTracer.TraceOperationCompletion(CausalityTraceLevel.Required, task.Id, AsyncCausalityStatus.Completed);
			}
			if (System.Threading.Tasks.Task.s_asyncDebuggingEnabled)
			{
				System.Threading.Tasks.Task.RemoveFromActiveTasks(task.Id);
			}
			if (!task.TrySetResult(result))
			{
				throw new InvalidOperationException(Environment.GetResourceString("TaskT_TransitionToFinal_AlreadyCompleted"));
			}
		}

		// Token: 0x06005CFE RID: 23806 RVA: 0x00146128 File Offset: 0x00144328
		internal void SetResult(Task<TResult> completedTask)
		{
			if (this.m_task == null)
			{
				this.m_task = completedTask;
				return;
			}
			this.SetResult(default(!0));
		}

		// Token: 0x06005CFF RID: 23807 RVA: 0x00146158 File Offset: 0x00144358
		[__DynamicallyInvokable]
		public void SetException(Exception exception)
		{
			if (exception == null)
			{
				throw new ArgumentNullException("exception");
			}
			Task<TResult> task = this.m_task;
			if (task == null)
			{
				task = this.Task;
			}
			OperationCanceledException ex = exception as OperationCanceledException;
			if (!((ex != null) ? task.TrySetCanceled(ex.CancellationToken, ex) : task.TrySetException(exception)))
			{
				throw new InvalidOperationException(Environment.GetResourceString("TaskT_TransitionToFinal_AlreadyCompleted"));
			}
		}

		// Token: 0x06005D00 RID: 23808 RVA: 0x001461B8 File Offset: 0x001443B8
		internal void SetNotificationForWaitCompletion(bool enabled)
		{
			this.Task.SetNotificationForWaitCompletion(enabled);
		}

		// Token: 0x17001016 RID: 4118
		// (get) Token: 0x06005D01 RID: 23809 RVA: 0x001461C6 File Offset: 0x001443C6
		private object ObjectIdForDebugger
		{
			get
			{
				return this.Task;
			}
		}

		// Token: 0x06005D02 RID: 23810 RVA: 0x001461D0 File Offset: 0x001443D0
		[SecuritySafeCritical]
		private Task<TResult> GetTaskForResult(TResult result)
		{
			if (default(!0) != null)
			{
				if (typeof(!0) == typeof(bool))
				{
					Task<bool> o = ((bool)((object)result)) ? AsyncTaskCache.TrueTask : AsyncTaskCache.FalseTask;
					return JitHelpers.UnsafeCast<Task<TResult>>(o);
				}
				if (typeof(!0) == typeof(int))
				{
					int num = (int)((object)result);
					if (num < 9 && num >= -1)
					{
						Task<int> o2 = AsyncTaskCache.Int32Tasks[num - -1];
						return JitHelpers.UnsafeCast<Task<TResult>>(o2);
					}
				}
				else if ((typeof(!0) == typeof(uint) && (uint)((object)result) == 0U) || (typeof(!0) == typeof(byte) && (byte)((object)result) == 0) || (typeof(!0) == typeof(sbyte) && (sbyte)((object)result) == 0) || (typeof(!0) == typeof(char) && (char)((object)result) == '\0') || (typeof(!0) == typeof(decimal) && 0m == (decimal)((object)result)) || (typeof(!0) == typeof(long) && (long)((object)result) == 0L) || (typeof(!0) == typeof(ulong) && (ulong)((object)result) == 0UL) || (typeof(!0) == typeof(short) && (short)((object)result) == 0) || (typeof(!0) == typeof(ushort) && (ushort)((object)result) == 0) || (typeof(!0) == typeof(IntPtr) && (IntPtr)0 == (IntPtr)((object)result)) || (typeof(!0) == typeof(UIntPtr) && (UIntPtr)0 == (UIntPtr)((object)result)))
				{
					return AsyncTaskMethodBuilder<!0>.s_defaultResultTask;
				}
			}
			else if (result == null)
			{
				return AsyncTaskMethodBuilder<!0>.s_defaultResultTask;
			}
			return new Task<!0>(result);
		}

		// Token: 0x04002990 RID: 10640
		internal static readonly Task<TResult> s_defaultResultTask = AsyncTaskCache.CreateCacheableTask<TResult>(default(!0));

		// Token: 0x04002991 RID: 10641
		private AsyncMethodBuilderCore m_coreState;

		// Token: 0x04002992 RID: 10642
		private Task<TResult> m_task;
	}
}
