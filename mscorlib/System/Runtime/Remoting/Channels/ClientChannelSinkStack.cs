using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Runtime.Remoting.Messaging;
using System.Security;

namespace System.Runtime.Remoting.Channels
{
	// Token: 0x02000802 RID: 2050
	[SecurityCritical]
	[ComVisible(true)]
	public class ClientChannelSinkStack : IClientChannelSinkStack, IClientResponseChannelSinkStack
	{
		// Token: 0x0600587C RID: 22652 RVA: 0x001375E1 File Offset: 0x001357E1
		public ClientChannelSinkStack()
		{
		}

		// Token: 0x0600587D RID: 22653 RVA: 0x001375E9 File Offset: 0x001357E9
		public ClientChannelSinkStack(IMessageSink replySink)
		{
			this._replySink = replySink;
		}

		// Token: 0x0600587E RID: 22654 RVA: 0x001375F8 File Offset: 0x001357F8
		[SecurityCritical]
		public void Push(IClientChannelSink sink, object state)
		{
			this._stack = new ClientChannelSinkStack.SinkStack
			{
				PrevStack = this._stack,
				Sink = sink,
				State = state
			};
		}

		// Token: 0x0600587F RID: 22655 RVA: 0x0013762C File Offset: 0x0013582C
		[SecurityCritical]
		public object Pop(IClientChannelSink sink)
		{
			if (this._stack == null)
			{
				throw new RemotingException(Environment.GetResourceString("Remoting_Channel_PopOnEmptySinkStack"));
			}
			while (this._stack.Sink != sink)
			{
				this._stack = this._stack.PrevStack;
				if (this._stack == null)
				{
					break;
				}
			}
			if (this._stack.Sink == null)
			{
				throw new RemotingException(Environment.GetResourceString("Remoting_Channel_PopFromSinkStackWithoutPush"));
			}
			object state = this._stack.State;
			this._stack = this._stack.PrevStack;
			return state;
		}

		// Token: 0x06005880 RID: 22656 RVA: 0x001376B4 File Offset: 0x001358B4
		[SecurityCritical]
		public void AsyncProcessResponse(ITransportHeaders headers, Stream stream)
		{
			if (this._replySink != null)
			{
				if (this._stack == null)
				{
					throw new RemotingException(Environment.GetResourceString("Remoting_Channel_CantCallAPRWhenStackEmpty"));
				}
				IClientChannelSink sink = this._stack.Sink;
				object state = this._stack.State;
				this._stack = this._stack.PrevStack;
				sink.AsyncProcessResponse(this, state, headers, stream);
			}
		}

		// Token: 0x06005881 RID: 22657 RVA: 0x00137714 File Offset: 0x00135914
		[SecurityCritical]
		public void DispatchReplyMessage(IMessage msg)
		{
			if (this._replySink != null)
			{
				this._replySink.SyncProcessMessage(msg);
			}
		}

		// Token: 0x06005882 RID: 22658 RVA: 0x0013772B File Offset: 0x0013592B
		[SecurityCritical]
		public void DispatchException(Exception e)
		{
			this.DispatchReplyMessage(new ReturnMessage(e, null));
		}

		// Token: 0x04002818 RID: 10264
		private ClientChannelSinkStack.SinkStack _stack;

		// Token: 0x04002819 RID: 10265
		private IMessageSink _replySink;

		// Token: 0x02000C3F RID: 3135
		private class SinkStack
		{
			// Token: 0x0400370C RID: 14092
			public ClientChannelSinkStack.SinkStack PrevStack;

			// Token: 0x0400370D RID: 14093
			public IClientChannelSink Sink;

			// Token: 0x0400370E RID: 14094
			public object State;
		}
	}
}
