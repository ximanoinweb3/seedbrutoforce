using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Reflection;
using System.Security;

namespace System.Diagnostics.Tracing
{
	// Token: 0x020003F8 RID: 1016
	[__DynamicallyInvokable]
	public class EventWrittenEventArgs : EventArgs
	{
		// Token: 0x170007BC RID: 1980
		// (get) Token: 0x060033E9 RID: 13289 RVA: 0x000C9945 File Offset: 0x000C7B45
		// (set) Token: 0x060033EA RID: 13290 RVA: 0x000C997C File Offset: 0x000C7B7C
		[__DynamicallyInvokable]
		public string EventName
		{
			[__DynamicallyInvokable]
			get
			{
				if (this.m_eventName != null || this.EventId < 0)
				{
					return this.m_eventName;
				}
				return this.m_eventSource.m_eventData[this.EventId].Name;
			}
			internal set
			{
				this.m_eventName = value;
			}
		}

		// Token: 0x170007BD RID: 1981
		// (get) Token: 0x060033EB RID: 13291 RVA: 0x000C9985 File Offset: 0x000C7B85
		// (set) Token: 0x060033EC RID: 13292 RVA: 0x000C998D File Offset: 0x000C7B8D
		[__DynamicallyInvokable]
		public int EventId { [__DynamicallyInvokable] get; internal set; }

		// Token: 0x170007BE RID: 1982
		// (get) Token: 0x060033ED RID: 13293 RVA: 0x000C9998 File Offset: 0x000C7B98
		// (set) Token: 0x060033EE RID: 13294 RVA: 0x000C99C0 File Offset: 0x000C7BC0
		[__DynamicallyInvokable]
		public Guid ActivityId
		{
			[SecurityCritical]
			[__DynamicallyInvokable]
			get
			{
				Guid guid = this.m_activityId;
				if (guid == Guid.Empty)
				{
					guid = EventSource.CurrentThreadActivityId;
				}
				return guid;
			}
			internal set
			{
				this.m_activityId = value;
			}
		}

		// Token: 0x170007BF RID: 1983
		// (get) Token: 0x060033EF RID: 13295 RVA: 0x000C99C9 File Offset: 0x000C7BC9
		// (set) Token: 0x060033F0 RID: 13296 RVA: 0x000C99D1 File Offset: 0x000C7BD1
		[__DynamicallyInvokable]
		public Guid RelatedActivityId { [SecurityCritical] [__DynamicallyInvokable] get; internal set; }

		// Token: 0x170007C0 RID: 1984
		// (get) Token: 0x060033F1 RID: 13297 RVA: 0x000C99DA File Offset: 0x000C7BDA
		// (set) Token: 0x060033F2 RID: 13298 RVA: 0x000C99E2 File Offset: 0x000C7BE2
		[__DynamicallyInvokable]
		public ReadOnlyCollection<object> Payload { [__DynamicallyInvokable] get; internal set; }

		// Token: 0x170007C1 RID: 1985
		// (get) Token: 0x060033F3 RID: 13299 RVA: 0x000C99EC File Offset: 0x000C7BEC
		// (set) Token: 0x060033F4 RID: 13300 RVA: 0x000C9A55 File Offset: 0x000C7C55
		[__DynamicallyInvokable]
		public ReadOnlyCollection<string> PayloadNames
		{
			[__DynamicallyInvokable]
			get
			{
				if (this.m_payloadNames == null)
				{
					List<string> list = new List<string>();
					foreach (ParameterInfo parameterInfo in this.m_eventSource.m_eventData[this.EventId].Parameters)
					{
						list.Add(parameterInfo.Name);
					}
					this.m_payloadNames = new ReadOnlyCollection<string>(list);
				}
				return this.m_payloadNames;
			}
			internal set
			{
				this.m_payloadNames = value;
			}
		}

		// Token: 0x170007C2 RID: 1986
		// (get) Token: 0x060033F5 RID: 13301 RVA: 0x000C9A5E File Offset: 0x000C7C5E
		[__DynamicallyInvokable]
		public EventSource EventSource
		{
			[__DynamicallyInvokable]
			get
			{
				return this.m_eventSource;
			}
		}

		// Token: 0x170007C3 RID: 1987
		// (get) Token: 0x060033F6 RID: 13302 RVA: 0x000C9A66 File Offset: 0x000C7C66
		[__DynamicallyInvokable]
		public EventKeywords Keywords
		{
			[__DynamicallyInvokable]
			get
			{
				if (this.EventId < 0)
				{
					return this.m_keywords;
				}
				return (EventKeywords)this.m_eventSource.m_eventData[this.EventId].Descriptor.Keywords;
			}
		}

		// Token: 0x170007C4 RID: 1988
		// (get) Token: 0x060033F7 RID: 13303 RVA: 0x000C9A9A File Offset: 0x000C7C9A
		[__DynamicallyInvokable]
		public EventOpcode Opcode
		{
			[__DynamicallyInvokable]
			get
			{
				if (this.EventId < 0)
				{
					return this.m_opcode;
				}
				return (EventOpcode)this.m_eventSource.m_eventData[this.EventId].Descriptor.Opcode;
			}
		}

		// Token: 0x170007C5 RID: 1989
		// (get) Token: 0x060033F8 RID: 13304 RVA: 0x000C9ACE File Offset: 0x000C7CCE
		[__DynamicallyInvokable]
		public EventTask Task
		{
			[__DynamicallyInvokable]
			get
			{
				if (this.EventId < 0)
				{
					return EventTask.None;
				}
				return (EventTask)this.m_eventSource.m_eventData[this.EventId].Descriptor.Task;
			}
		}

		// Token: 0x170007C6 RID: 1990
		// (get) Token: 0x060033F9 RID: 13305 RVA: 0x000C9AFD File Offset: 0x000C7CFD
		[__DynamicallyInvokable]
		public EventTags Tags
		{
			[__DynamicallyInvokable]
			get
			{
				if (this.EventId < 0)
				{
					return this.m_tags;
				}
				return this.m_eventSource.m_eventData[this.EventId].Tags;
			}
		}

		// Token: 0x170007C7 RID: 1991
		// (get) Token: 0x060033FA RID: 13306 RVA: 0x000C9B2C File Offset: 0x000C7D2C
		// (set) Token: 0x060033FB RID: 13307 RVA: 0x000C9B5B File Offset: 0x000C7D5B
		[__DynamicallyInvokable]
		public string Message
		{
			[__DynamicallyInvokable]
			get
			{
				if (this.EventId < 0)
				{
					return this.m_message;
				}
				return this.m_eventSource.m_eventData[this.EventId].Message;
			}
			internal set
			{
				this.m_message = value;
			}
		}

		// Token: 0x170007C8 RID: 1992
		// (get) Token: 0x060033FC RID: 13308 RVA: 0x000C9B64 File Offset: 0x000C7D64
		[__DynamicallyInvokable]
		public EventChannel Channel
		{
			[__DynamicallyInvokable]
			get
			{
				if (this.EventId < 0)
				{
					return EventChannel.None;
				}
				return (EventChannel)this.m_eventSource.m_eventData[this.EventId].Descriptor.Channel;
			}
		}

		// Token: 0x170007C9 RID: 1993
		// (get) Token: 0x060033FD RID: 13309 RVA: 0x000C9B93 File Offset: 0x000C7D93
		[__DynamicallyInvokable]
		public byte Version
		{
			[__DynamicallyInvokable]
			get
			{
				if (this.EventId < 0)
				{
					return 0;
				}
				return this.m_eventSource.m_eventData[this.EventId].Descriptor.Version;
			}
		}

		// Token: 0x170007CA RID: 1994
		// (get) Token: 0x060033FE RID: 13310 RVA: 0x000C9BC2 File Offset: 0x000C7DC2
		[__DynamicallyInvokable]
		public EventLevel Level
		{
			[__DynamicallyInvokable]
			get
			{
				if (this.EventId < 0)
				{
					return this.m_level;
				}
				return (EventLevel)this.m_eventSource.m_eventData[this.EventId].Descriptor.Level;
			}
		}

		// Token: 0x060033FF RID: 13311 RVA: 0x000C9BF6 File Offset: 0x000C7DF6
		internal EventWrittenEventArgs(EventSource eventSource)
		{
			this.m_eventSource = eventSource;
		}

		// Token: 0x040016D2 RID: 5842
		private string m_message;

		// Token: 0x040016D3 RID: 5843
		private string m_eventName;

		// Token: 0x040016D4 RID: 5844
		private EventSource m_eventSource;

		// Token: 0x040016D5 RID: 5845
		private ReadOnlyCollection<string> m_payloadNames;

		// Token: 0x040016D6 RID: 5846
		private Guid m_activityId;

		// Token: 0x040016D7 RID: 5847
		internal EventTags m_tags;

		// Token: 0x040016D8 RID: 5848
		internal EventOpcode m_opcode;

		// Token: 0x040016D9 RID: 5849
		internal EventKeywords m_keywords;

		// Token: 0x040016DA RID: 5850
		internal EventLevel m_level;
	}
}
