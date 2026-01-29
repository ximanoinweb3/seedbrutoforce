using System;
using System.Runtime.CompilerServices;
using System.Threading;

namespace System
{
	// Token: 0x02000124 RID: 292
	[__DynamicallyInvokable]
	public class Progress<T> : IProgress<!0>
	{
		// Token: 0x060010EE RID: 4334 RVA: 0x00032E73 File Offset: 0x00031073
		[__DynamicallyInvokable]
		public Progress()
		{
			this.m_synchronizationContext = (SynchronizationContext.CurrentNoFlow ?? ProgressStatics.DefaultContext);
			this.m_invokeHandlers = new SendOrPostCallback(this.InvokeHandlers);
		}

		// Token: 0x060010EF RID: 4335 RVA: 0x00032EA1 File Offset: 0x000310A1
		[__DynamicallyInvokable]
		public Progress(Action<T> handler) : this()
		{
			if (handler == null)
			{
				throw new ArgumentNullException("handler");
			}
			this.m_handler = handler;
		}

		// Token: 0x14000013 RID: 19
		// (add) Token: 0x060010F0 RID: 4336 RVA: 0x00032EC0 File Offset: 0x000310C0
		// (remove) Token: 0x060010F1 RID: 4337 RVA: 0x00032EF8 File Offset: 0x000310F8
		[__DynamicallyInvokable]
		public event EventHandler<!0> ProgressChanged
		{
			[CompilerGenerated]
			[__DynamicallyInvokable]
			add
			{
				EventHandler<T> eventHandler = this.ProgressChanged;
				EventHandler<T> eventHandler2;
				do
				{
					eventHandler2 = eventHandler;
					EventHandler<T> value2 = (EventHandler<!0>)Delegate.Combine(eventHandler2, value);
					eventHandler = Interlocked.CompareExchange<EventHandler<T>>(ref this.ProgressChanged, value2, eventHandler2);
				}
				while (eventHandler != eventHandler2);
			}
			[CompilerGenerated]
			[__DynamicallyInvokable]
			remove
			{
				EventHandler<T> eventHandler = this.ProgressChanged;
				EventHandler<T> eventHandler2;
				do
				{
					eventHandler2 = eventHandler;
					EventHandler<T> value2 = (EventHandler<!0>)Delegate.Remove(eventHandler2, value);
					eventHandler = Interlocked.CompareExchange<EventHandler<T>>(ref this.ProgressChanged, value2, eventHandler2);
				}
				while (eventHandler != eventHandler2);
			}
		}

		// Token: 0x060010F2 RID: 4338 RVA: 0x00032F30 File Offset: 0x00031130
		[__DynamicallyInvokable]
		protected virtual void OnReport(T value)
		{
			Action<T> handler = this.m_handler;
			EventHandler<T> progressChanged = this.ProgressChanged;
			if (handler != null || progressChanged != null)
			{
				this.m_synchronizationContext.Post(this.m_invokeHandlers, value);
			}
		}

		// Token: 0x060010F3 RID: 4339 RVA: 0x00032F68 File Offset: 0x00031168
		[__DynamicallyInvokable]
		void IProgress<!0>.Report(T value)
		{
			this.OnReport(value);
		}

		// Token: 0x060010F4 RID: 4340 RVA: 0x00032F74 File Offset: 0x00031174
		private void InvokeHandlers(object state)
		{
			T t = (!0)((object)state);
			Action<T> handler = this.m_handler;
			EventHandler<T> progressChanged = this.ProgressChanged;
			if (handler != null)
			{
				handler(t);
			}
			if (progressChanged != null)
			{
				progressChanged(this, t);
			}
		}

		// Token: 0x040005EB RID: 1515
		private readonly SynchronizationContext m_synchronizationContext;

		// Token: 0x040005EC RID: 1516
		private readonly Action<T> m_handler;

		// Token: 0x040005ED RID: 1517
		private readonly SendOrPostCallback m_invokeHandlers;
	}
}
