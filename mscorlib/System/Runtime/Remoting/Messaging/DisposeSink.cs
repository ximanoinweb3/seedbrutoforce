using System;
using System.Security;

namespace System.Runtime.Remoting.Messaging
{
	// Token: 0x02000859 RID: 2137
	internal class DisposeSink : IMessageSink
	{
		// Token: 0x06005B70 RID: 23408 RVA: 0x00140327 File Offset: 0x0013E527
		internal DisposeSink(IDisposable iDis, IMessageSink replySink)
		{
			this._iDis = iDis;
			this._replySink = replySink;
		}

		// Token: 0x06005B71 RID: 23409 RVA: 0x00140340 File Offset: 0x0013E540
		[SecurityCritical]
		public virtual IMessage SyncProcessMessage(IMessage reqMsg)
		{
			IMessage result = null;
			try
			{
				if (this._replySink != null)
				{
					result = this._replySink.SyncProcessMessage(reqMsg);
				}
			}
			finally
			{
				this._iDis.Dispose();
			}
			return result;
		}

		// Token: 0x06005B72 RID: 23410 RVA: 0x00140384 File Offset: 0x0013E584
		[SecurityCritical]
		public virtual IMessageCtrl AsyncProcessMessage(IMessage reqMsg, IMessageSink replySink)
		{
			throw new NotSupportedException();
		}

		// Token: 0x17000FD1 RID: 4049
		// (get) Token: 0x06005B73 RID: 23411 RVA: 0x0014038B File Offset: 0x0013E58B
		public IMessageSink NextSink
		{
			[SecurityCritical]
			get
			{
				return this._replySink;
			}
		}

		// Token: 0x04002914 RID: 10516
		private IDisposable _iDis;

		// Token: 0x04002915 RID: 10517
		private IMessageSink _replySink;
	}
}
