using System;
using System.Runtime.Remoting.Messaging;
using System.Security;
using System.Threading;

namespace System.Runtime.Remoting.Contexts
{
	// Token: 0x020007EE RID: 2030
	internal class WorkItem
	{
		// Token: 0x060057D9 RID: 22489 RVA: 0x00134ED4 File Offset: 0x001330D4
		[SecurityCritical]
		internal WorkItem(IMessage reqMsg, IMessageSink nextSink, IMessageSink replySink)
		{
			this._reqMsg = reqMsg;
			this._replyMsg = null;
			this._nextSink = nextSink;
			this._replySink = replySink;
			this._ctx = Thread.CurrentContext;
			this._callCtx = Thread.CurrentThread.GetMutableExecutionContext().LogicalCallContext;
		}

		// Token: 0x060057DA RID: 22490 RVA: 0x00134F23 File Offset: 0x00133123
		internal virtual void SetWaiting()
		{
			this._flags |= 1;
		}

		// Token: 0x060057DB RID: 22491 RVA: 0x00134F33 File Offset: 0x00133133
		internal virtual bool IsWaiting()
		{
			return (this._flags & 1) == 1;
		}

		// Token: 0x060057DC RID: 22492 RVA: 0x00134F40 File Offset: 0x00133140
		internal virtual void SetSignaled()
		{
			this._flags |= 2;
		}

		// Token: 0x060057DD RID: 22493 RVA: 0x00134F50 File Offset: 0x00133150
		internal virtual bool IsSignaled()
		{
			return (this._flags & 2) == 2;
		}

		// Token: 0x060057DE RID: 22494 RVA: 0x00134F5D File Offset: 0x0013315D
		internal virtual void SetAsync()
		{
			this._flags |= 4;
		}

		// Token: 0x060057DF RID: 22495 RVA: 0x00134F6D File Offset: 0x0013316D
		internal virtual bool IsAsync()
		{
			return (this._flags & 4) == 4;
		}

		// Token: 0x060057E0 RID: 22496 RVA: 0x00134F7A File Offset: 0x0013317A
		internal virtual void SetDummy()
		{
			this._flags |= 8;
		}

		// Token: 0x060057E1 RID: 22497 RVA: 0x00134F8A File Offset: 0x0013318A
		internal virtual bool IsDummy()
		{
			return (this._flags & 8) == 8;
		}

		// Token: 0x060057E2 RID: 22498 RVA: 0x00134F98 File Offset: 0x00133198
		[SecurityCritical]
		internal static object ExecuteCallback(object[] args)
		{
			WorkItem workItem = (WorkItem)args[0];
			if (workItem.IsAsync())
			{
				workItem._nextSink.AsyncProcessMessage(workItem._reqMsg, workItem._replySink);
			}
			else if (workItem._nextSink != null)
			{
				workItem._replyMsg = workItem._nextSink.SyncProcessMessage(workItem._reqMsg);
			}
			return null;
		}

		// Token: 0x060057E3 RID: 22499 RVA: 0x00134FF0 File Offset: 0x001331F0
		[SecurityCritical]
		internal virtual void Execute()
		{
			Thread.CurrentThread.InternalCrossContextCallback(this._ctx, WorkItem._xctxDel, new object[]
			{
				this
			});
		}

		// Token: 0x17000EAB RID: 3755
		// (get) Token: 0x060057E4 RID: 22500 RVA: 0x00135012 File Offset: 0x00133212
		internal virtual IMessage ReplyMessage
		{
			get
			{
				return this._replyMsg;
			}
		}

		// Token: 0x040027D1 RID: 10193
		private const int FLG_WAITING = 1;

		// Token: 0x040027D2 RID: 10194
		private const int FLG_SIGNALED = 2;

		// Token: 0x040027D3 RID: 10195
		private const int FLG_ASYNC = 4;

		// Token: 0x040027D4 RID: 10196
		private const int FLG_DUMMY = 8;

		// Token: 0x040027D5 RID: 10197
		internal int _flags;

		// Token: 0x040027D6 RID: 10198
		internal IMessage _reqMsg;

		// Token: 0x040027D7 RID: 10199
		internal IMessageSink _nextSink;

		// Token: 0x040027D8 RID: 10200
		internal IMessageSink _replySink;

		// Token: 0x040027D9 RID: 10201
		internal IMessage _replyMsg;

		// Token: 0x040027DA RID: 10202
		internal Context _ctx;

		// Token: 0x040027DB RID: 10203
		[SecurityCritical]
		internal LogicalCallContext _callCtx;

		// Token: 0x040027DC RID: 10204
		internal static InternalCrossContextDelegate _xctxDel = new InternalCrossContextDelegate(WorkItem.ExecuteCallback);
	}
}
