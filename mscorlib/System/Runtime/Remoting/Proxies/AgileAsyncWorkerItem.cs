using System;
using System.Runtime.Remoting.Messaging;
using System.Security;

namespace System.Runtime.Remoting.Proxies
{
	// Token: 0x020007D6 RID: 2006
	internal class AgileAsyncWorkerItem
	{
		// Token: 0x06005742 RID: 22338 RVA: 0x001333A3 File Offset: 0x001315A3
		[SecurityCritical]
		public AgileAsyncWorkerItem(IMethodCallMessage message, AsyncResult ar, object target)
		{
			this._message = new MethodCall(message);
			this._ar = ar;
			this._target = target;
		}

		// Token: 0x06005743 RID: 22339 RVA: 0x001333C5 File Offset: 0x001315C5
		[SecurityCritical]
		public static void ThreadPoolCallBack(object o)
		{
			((AgileAsyncWorkerItem)o).DoAsyncCall();
		}

		// Token: 0x06005744 RID: 22340 RVA: 0x001333D2 File Offset: 0x001315D2
		[SecurityCritical]
		public void DoAsyncCall()
		{
			new StackBuilderSink(this._target).AsyncProcessMessage(this._message, this._ar);
		}

		// Token: 0x04002793 RID: 10131
		private IMethodCallMessage _message;

		// Token: 0x04002794 RID: 10132
		private AsyncResult _ar;

		// Token: 0x04002795 RID: 10133
		private object _target;
	}
}
