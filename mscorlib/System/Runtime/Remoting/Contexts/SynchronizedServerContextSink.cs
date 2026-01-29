using System;
using System.Runtime.Remoting.Messaging;
using System.Security;

namespace System.Runtime.Remoting.Contexts
{
	// Token: 0x020007ED RID: 2029
	internal class SynchronizedServerContextSink : InternalSink, IMessageSink
	{
		// Token: 0x060057D3 RID: 22483 RVA: 0x00134E0C File Offset: 0x0013300C
		[SecurityCritical]
		internal SynchronizedServerContextSink(SynchronizationAttribute prop, IMessageSink nextSink)
		{
			this._property = prop;
			this._nextSink = nextSink;
		}

		// Token: 0x060057D4 RID: 22484 RVA: 0x00134E24 File Offset: 0x00133024
		[SecuritySafeCritical]
		~SynchronizedServerContextSink()
		{
			this._property.Dispose();
		}

		// Token: 0x060057D5 RID: 22485 RVA: 0x00134E58 File Offset: 0x00133058
		[SecurityCritical]
		public virtual IMessage SyncProcessMessage(IMessage reqMsg)
		{
			WorkItem workItem = new WorkItem(reqMsg, this._nextSink, null);
			this._property.HandleWorkRequest(workItem);
			return workItem.ReplyMessage;
		}

		// Token: 0x060057D6 RID: 22486 RVA: 0x00134E88 File Offset: 0x00133088
		[SecurityCritical]
		public virtual IMessageCtrl AsyncProcessMessage(IMessage reqMsg, IMessageSink replySink)
		{
			WorkItem workItem = new WorkItem(reqMsg, this._nextSink, replySink);
			workItem.SetAsync();
			this._property.HandleWorkRequest(workItem);
			return null;
		}

		// Token: 0x17000EAA RID: 3754
		// (get) Token: 0x060057D7 RID: 22487 RVA: 0x00134EB6 File Offset: 0x001330B6
		public IMessageSink NextSink
		{
			[SecurityCritical]
			get
			{
				return this._nextSink;
			}
		}

		// Token: 0x040027CF RID: 10191
		internal IMessageSink _nextSink;

		// Token: 0x040027D0 RID: 10192
		[SecurityCritical]
		internal SynchronizationAttribute _property;
	}
}
