using System;
using System.IO;

namespace System.Threading.Tasks
{
	// Token: 0x0200055C RID: 1372
	internal static class TaskToApm
	{
		// Token: 0x0600417A RID: 16762 RVA: 0x000F3A20 File Offset: 0x000F1C20
		public static IAsyncResult Begin(Task task, AsyncCallback callback, object state)
		{
			IAsyncResult asyncResult;
			if (task.IsCompleted)
			{
				asyncResult = new TaskToApm.TaskWrapperAsyncResult(task, state, true);
				if (callback != null)
				{
					callback(asyncResult);
				}
			}
			else
			{
				IAsyncResult asyncResult3;
				if (task.AsyncState != state)
				{
					IAsyncResult asyncResult2 = new TaskToApm.TaskWrapperAsyncResult(task, state, false);
					asyncResult3 = asyncResult2;
				}
				else
				{
					asyncResult3 = task;
				}
				asyncResult = asyncResult3;
				if (callback != null)
				{
					TaskToApm.InvokeCallbackWhenTaskCompletes(task, callback, asyncResult);
				}
			}
			return asyncResult;
		}

		// Token: 0x0600417B RID: 16763 RVA: 0x000F3A70 File Offset: 0x000F1C70
		public static void End(IAsyncResult asyncResult)
		{
			TaskToApm.TaskWrapperAsyncResult taskWrapperAsyncResult = asyncResult as TaskToApm.TaskWrapperAsyncResult;
			Task task;
			if (taskWrapperAsyncResult != null)
			{
				task = taskWrapperAsyncResult.Task;
			}
			else
			{
				task = (asyncResult as Task);
			}
			if (task == null)
			{
				__Error.WrongAsyncResult();
			}
			task.GetAwaiter().GetResult();
		}

		// Token: 0x0600417C RID: 16764 RVA: 0x000F3AB0 File Offset: 0x000F1CB0
		public static TResult End<TResult>(IAsyncResult asyncResult)
		{
			TaskToApm.TaskWrapperAsyncResult taskWrapperAsyncResult = asyncResult as TaskToApm.TaskWrapperAsyncResult;
			Task<TResult> task;
			if (taskWrapperAsyncResult != null)
			{
				task = (taskWrapperAsyncResult.Task as Task<!!0>);
			}
			else
			{
				task = (asyncResult as Task<!!0>);
			}
			if (task == null)
			{
				__Error.WrongAsyncResult();
			}
			return task.GetAwaiter().GetResult();
		}

		// Token: 0x0600417D RID: 16765 RVA: 0x000F3AF4 File Offset: 0x000F1CF4
		private static void InvokeCallbackWhenTaskCompletes(Task antecedent, AsyncCallback callback, IAsyncResult asyncResult)
		{
			antecedent.ConfigureAwait(false).GetAwaiter().OnCompleted(delegate
			{
				callback(asyncResult);
			});
		}

		// Token: 0x02000BFC RID: 3068
		private sealed class TaskWrapperAsyncResult : IAsyncResult
		{
			// Token: 0x06006EF8 RID: 28408 RVA: 0x0017E062 File Offset: 0x0017C262
			internal TaskWrapperAsyncResult(Task task, object state, bool completedSynchronously)
			{
				this.Task = task;
				this.m_state = state;
				this.m_completedSynchronously = completedSynchronously;
			}

			// Token: 0x1700131F RID: 4895
			// (get) Token: 0x06006EF9 RID: 28409 RVA: 0x0017E07F File Offset: 0x0017C27F
			object IAsyncResult.AsyncState
			{
				get
				{
					return this.m_state;
				}
			}

			// Token: 0x17001320 RID: 4896
			// (get) Token: 0x06006EFA RID: 28410 RVA: 0x0017E087 File Offset: 0x0017C287
			bool IAsyncResult.CompletedSynchronously
			{
				get
				{
					return this.m_completedSynchronously;
				}
			}

			// Token: 0x17001321 RID: 4897
			// (get) Token: 0x06006EFB RID: 28411 RVA: 0x0017E08F File Offset: 0x0017C28F
			bool IAsyncResult.IsCompleted
			{
				get
				{
					return this.Task.IsCompleted;
				}
			}

			// Token: 0x17001322 RID: 4898
			// (get) Token: 0x06006EFC RID: 28412 RVA: 0x0017E09C File Offset: 0x0017C29C
			WaitHandle IAsyncResult.AsyncWaitHandle
			{
				get
				{
					return ((IAsyncResult)this.Task).AsyncWaitHandle;
				}
			}

			// Token: 0x0400362B RID: 13867
			internal readonly Task Task;

			// Token: 0x0400362C RID: 13868
			private readonly object m_state;

			// Token: 0x0400362D RID: 13869
			private readonly bool m_completedSynchronously;
		}
	}
}
