using System;

namespace System.Diagnostics.Tracing
{
	// Token: 0x0200041A RID: 1050
	internal sealed class EventSourceActivity : IDisposable
	{
		// Token: 0x060034F7 RID: 13559 RVA: 0x000CDBE0 File Offset: 0x000CBDE0
		public EventSourceActivity(EventSource eventSource)
		{
			if (eventSource == null)
			{
				throw new ArgumentNullException("eventSource");
			}
			this.eventSource = eventSource;
		}

		// Token: 0x060034F8 RID: 13560 RVA: 0x000CDBFD File Offset: 0x000CBDFD
		public static implicit operator EventSourceActivity(EventSource eventSource)
		{
			return new EventSourceActivity(eventSource);
		}

		// Token: 0x170007EC RID: 2028
		// (get) Token: 0x060034F9 RID: 13561 RVA: 0x000CDC05 File Offset: 0x000CBE05
		public EventSource EventSource
		{
			get
			{
				return this.eventSource;
			}
		}

		// Token: 0x170007ED RID: 2029
		// (get) Token: 0x060034FA RID: 13562 RVA: 0x000CDC0D File Offset: 0x000CBE0D
		public Guid Id
		{
			get
			{
				return this.activityId;
			}
		}

		// Token: 0x060034FB RID: 13563 RVA: 0x000CDC15 File Offset: 0x000CBE15
		public EventSourceActivity Start<T>(string eventName, EventSourceOptions options, T data)
		{
			return this.Start<T>(eventName, ref options, ref data);
		}

		// Token: 0x060034FC RID: 13564 RVA: 0x000CDC24 File Offset: 0x000CBE24
		public EventSourceActivity Start(string eventName)
		{
			EventSourceOptions eventSourceOptions = default(EventSourceOptions);
			EmptyStruct emptyStruct = default(EmptyStruct);
			return this.Start<EmptyStruct>(eventName, ref eventSourceOptions, ref emptyStruct);
		}

		// Token: 0x060034FD RID: 13565 RVA: 0x000CDC4C File Offset: 0x000CBE4C
		public EventSourceActivity Start(string eventName, EventSourceOptions options)
		{
			EmptyStruct emptyStruct = default(EmptyStruct);
			return this.Start<EmptyStruct>(eventName, ref options, ref emptyStruct);
		}

		// Token: 0x060034FE RID: 13566 RVA: 0x000CDC6C File Offset: 0x000CBE6C
		public EventSourceActivity Start<T>(string eventName, T data)
		{
			EventSourceOptions eventSourceOptions = default(EventSourceOptions);
			return this.Start<T>(eventName, ref eventSourceOptions, ref data);
		}

		// Token: 0x060034FF RID: 13567 RVA: 0x000CDC8C File Offset: 0x000CBE8C
		public void Stop<T>(T data)
		{
			this.Stop<T>(null, ref data);
		}

		// Token: 0x06003500 RID: 13568 RVA: 0x000CDC98 File Offset: 0x000CBE98
		public void Stop<T>(string eventName)
		{
			EmptyStruct emptyStruct = default(EmptyStruct);
			this.Stop<EmptyStruct>(eventName, ref emptyStruct);
		}

		// Token: 0x06003501 RID: 13569 RVA: 0x000CDCB6 File Offset: 0x000CBEB6
		public void Stop<T>(string eventName, T data)
		{
			this.Stop<T>(eventName, ref data);
		}

		// Token: 0x06003502 RID: 13570 RVA: 0x000CDCC1 File Offset: 0x000CBEC1
		public void Write<T>(string eventName, EventSourceOptions options, T data)
		{
			this.Write<T>(this.eventSource, eventName, ref options, ref data);
		}

		// Token: 0x06003503 RID: 13571 RVA: 0x000CDCD4 File Offset: 0x000CBED4
		public void Write<T>(string eventName, T data)
		{
			EventSourceOptions eventSourceOptions = default(EventSourceOptions);
			this.Write<T>(this.eventSource, eventName, ref eventSourceOptions, ref data);
		}

		// Token: 0x06003504 RID: 13572 RVA: 0x000CDCFC File Offset: 0x000CBEFC
		public void Write(string eventName, EventSourceOptions options)
		{
			EmptyStruct emptyStruct = default(EmptyStruct);
			this.Write<EmptyStruct>(this.eventSource, eventName, ref options, ref emptyStruct);
		}

		// Token: 0x06003505 RID: 13573 RVA: 0x000CDD24 File Offset: 0x000CBF24
		public void Write(string eventName)
		{
			EventSourceOptions eventSourceOptions = default(EventSourceOptions);
			EmptyStruct emptyStruct = default(EmptyStruct);
			this.Write<EmptyStruct>(this.eventSource, eventName, ref eventSourceOptions, ref emptyStruct);
		}

		// Token: 0x06003506 RID: 13574 RVA: 0x000CDD52 File Offset: 0x000CBF52
		public void Write<T>(EventSource source, string eventName, EventSourceOptions options, T data)
		{
			this.Write<T>(source, eventName, ref options, ref data);
		}

		// Token: 0x06003507 RID: 13575 RVA: 0x000CDD60 File Offset: 0x000CBF60
		public void Dispose()
		{
			if (this.state == EventSourceActivity.State.Started)
			{
				EmptyStruct emptyStruct = default(EmptyStruct);
				this.Stop<EmptyStruct>(null, ref emptyStruct);
			}
		}

		// Token: 0x06003508 RID: 13576 RVA: 0x000CDD88 File Offset: 0x000CBF88
		private EventSourceActivity Start<T>(string eventName, ref EventSourceOptions options, ref T data)
		{
			if (this.state != EventSourceActivity.State.Started)
			{
				throw new InvalidOperationException();
			}
			if (!this.eventSource.IsEnabled())
			{
				return this;
			}
			EventSourceActivity eventSourceActivity = new EventSourceActivity(this.eventSource);
			if (!this.eventSource.IsEnabled(options.Level, options.Keywords))
			{
				Guid id = this.Id;
				eventSourceActivity.activityId = Guid.NewGuid();
				eventSourceActivity.startStopOptions = options;
				eventSourceActivity.eventName = eventName;
				eventSourceActivity.startStopOptions.Opcode = EventOpcode.Start;
				this.eventSource.Write<T>(eventName, ref eventSourceActivity.startStopOptions, ref eventSourceActivity.activityId, ref id, ref data);
			}
			else
			{
				eventSourceActivity.activityId = this.Id;
			}
			return eventSourceActivity;
		}

		// Token: 0x06003509 RID: 13577 RVA: 0x000CDE32 File Offset: 0x000CC032
		private void Write<T>(EventSource eventSource, string eventName, ref EventSourceOptions options, ref T data)
		{
			if (this.state != EventSourceActivity.State.Started)
			{
				throw new InvalidOperationException();
			}
			if (eventName == null)
			{
				throw new ArgumentNullException();
			}
			eventSource.Write<T>(eventName, ref options, ref this.activityId, ref EventSourceActivity.s_empty, ref data);
		}

		// Token: 0x0600350A RID: 13578 RVA: 0x000CDE60 File Offset: 0x000CC060
		private void Stop<T>(string eventName, ref T data)
		{
			if (this.state != EventSourceActivity.State.Started)
			{
				throw new InvalidOperationException();
			}
			if (!this.StartEventWasFired)
			{
				return;
			}
			this.state = EventSourceActivity.State.Stopped;
			if (eventName == null)
			{
				eventName = this.eventName;
				if (eventName.EndsWith("Start"))
				{
					eventName = eventName.Substring(0, eventName.Length - 5);
				}
				eventName += "Stop";
			}
			this.startStopOptions.Opcode = EventOpcode.Stop;
			this.eventSource.Write<T>(eventName, ref this.startStopOptions, ref this.activityId, ref EventSourceActivity.s_empty, ref data);
		}

		// Token: 0x170007EE RID: 2030
		// (get) Token: 0x0600350B RID: 13579 RVA: 0x000CDEEB File Offset: 0x000CC0EB
		private bool StartEventWasFired
		{
			get
			{
				return this.eventName != null;
			}
		}

		// Token: 0x04001776 RID: 6006
		private readonly EventSource eventSource;

		// Token: 0x04001777 RID: 6007
		private EventSourceOptions startStopOptions;

		// Token: 0x04001778 RID: 6008
		internal Guid activityId;

		// Token: 0x04001779 RID: 6009
		private EventSourceActivity.State state;

		// Token: 0x0400177A RID: 6010
		private string eventName;

		// Token: 0x0400177B RID: 6011
		internal static Guid s_empty;

		// Token: 0x02000B65 RID: 2917
		private enum State
		{
			// Token: 0x0400343D RID: 13373
			Started,
			// Token: 0x0400343E RID: 13374
			Stopped
		}
	}
}
