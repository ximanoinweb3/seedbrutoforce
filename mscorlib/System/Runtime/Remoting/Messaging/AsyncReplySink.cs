using System;
using System.Runtime.Remoting.Contexts;
using System.Security;
using System.Threading;

namespace System.Runtime.Remoting.Messaging
{
	// Token: 0x02000857 RID: 2135
	internal class AsyncReplySink : IMessageSink
	{
		// Token: 0x06005B64 RID: 23396 RVA: 0x001400EE File Offset: 0x0013E2EE
		internal AsyncReplySink(IMessageSink replySink, Context cliCtx)
		{
			this._replySink = replySink;
			this._cliCtx = cliCtx;
		}

		// Token: 0x06005B65 RID: 23397 RVA: 0x00140104 File Offset: 0x0013E304
		[SecurityCritical]
		internal static object SyncProcessMessageCallback(object[] args)
		{
			IMessage msg = (IMessage)args[0];
			IMessageSink messageSink = (IMessageSink)args[1];
			Thread.CurrentContext.NotifyDynamicSinks(msg, true, false, true, true);
			return messageSink.SyncProcessMessage(msg);
		}

		// Token: 0x06005B66 RID: 23398 RVA: 0x0014013C File Offset: 0x0013E33C
		[SecurityCritical]
		public virtual IMessage SyncProcessMessage(IMessage reqMsg)
		{
			IMessage result = null;
			if (this._replySink != null)
			{
				object[] args = new object[]
				{
					reqMsg,
					this._replySink
				};
				InternalCrossContextDelegate ftnToCall = new InternalCrossContextDelegate(AsyncReplySink.SyncProcessMessageCallback);
				result = (IMessage)Thread.CurrentThread.InternalCrossContextCallback(this._cliCtx, ftnToCall, args);
			}
			return result;
		}

		// Token: 0x06005B67 RID: 23399 RVA: 0x0014018D File Offset: 0x0013E38D
		[SecurityCritical]
		public virtual IMessageCtrl AsyncProcessMessage(IMessage reqMsg, IMessageSink replySink)
		{
			throw new NotSupportedException();
		}

		// Token: 0x17000FCE RID: 4046
		// (get) Token: 0x06005B68 RID: 23400 RVA: 0x00140194 File Offset: 0x0013E394
		public IMessageSink NextSink
		{
			[SecurityCritical]
			get
			{
				return this._replySink;
			}
		}

		// Token: 0x04002910 RID: 10512
		private IMessageSink _replySink;

		// Token: 0x04002911 RID: 10513
		private Context _cliCtx;
	}
}
