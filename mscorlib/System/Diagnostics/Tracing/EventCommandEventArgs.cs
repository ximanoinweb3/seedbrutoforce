using System;
using System.Collections.Generic;

namespace System.Diagnostics.Tracing
{
	// Token: 0x020003F6 RID: 1014
	[__DynamicallyInvokable]
	public class EventCommandEventArgs : EventArgs
	{
		// Token: 0x170007B9 RID: 1977
		// (get) Token: 0x060033DF RID: 13279 RVA: 0x000C9852 File Offset: 0x000C7A52
		// (set) Token: 0x060033E0 RID: 13280 RVA: 0x000C985A File Offset: 0x000C7A5A
		[__DynamicallyInvokable]
		public EventCommand Command { [__DynamicallyInvokable] get; internal set; }

		// Token: 0x170007BA RID: 1978
		// (get) Token: 0x060033E1 RID: 13281 RVA: 0x000C9863 File Offset: 0x000C7A63
		// (set) Token: 0x060033E2 RID: 13282 RVA: 0x000C986B File Offset: 0x000C7A6B
		[__DynamicallyInvokable]
		public IDictionary<string, string> Arguments { [__DynamicallyInvokable] get; internal set; }

		// Token: 0x060033E3 RID: 13283 RVA: 0x000C9874 File Offset: 0x000C7A74
		[__DynamicallyInvokable]
		public bool EnableEvent(int eventId)
		{
			if (this.Command != EventCommand.Enable && this.Command != EventCommand.Disable)
			{
				throw new InvalidOperationException();
			}
			return this.eventSource.EnableEventForDispatcher(this.dispatcher, eventId, true);
		}

		// Token: 0x060033E4 RID: 13284 RVA: 0x000C98A3 File Offset: 0x000C7AA3
		[__DynamicallyInvokable]
		public bool DisableEvent(int eventId)
		{
			if (this.Command != EventCommand.Enable && this.Command != EventCommand.Disable)
			{
				throw new InvalidOperationException();
			}
			return this.eventSource.EnableEventForDispatcher(this.dispatcher, eventId, false);
		}

		// Token: 0x060033E5 RID: 13285 RVA: 0x000C98D4 File Offset: 0x000C7AD4
		internal EventCommandEventArgs(EventCommand command, IDictionary<string, string> arguments, EventSource eventSource, EventListener listener, int perEventSourceSessionId, int etwSessionId, bool enable, EventLevel level, EventKeywords matchAnyKeyword)
		{
			this.Command = command;
			this.Arguments = arguments;
			this.eventSource = eventSource;
			this.listener = listener;
			this.perEventSourceSessionId = perEventSourceSessionId;
			this.etwSessionId = etwSessionId;
			this.enable = enable;
			this.level = level;
			this.matchAnyKeyword = matchAnyKeyword;
		}

		// Token: 0x040016C5 RID: 5829
		internal EventSource eventSource;

		// Token: 0x040016C6 RID: 5830
		internal EventDispatcher dispatcher;

		// Token: 0x040016C7 RID: 5831
		internal EventListener listener;

		// Token: 0x040016C8 RID: 5832
		internal int perEventSourceSessionId;

		// Token: 0x040016C9 RID: 5833
		internal int etwSessionId;

		// Token: 0x040016CA RID: 5834
		internal bool enable;

		// Token: 0x040016CB RID: 5835
		internal EventLevel level;

		// Token: 0x040016CC RID: 5836
		internal EventKeywords matchAnyKeyword;

		// Token: 0x040016CD RID: 5837
		internal EventCommandEventArgs nextCommand;
	}
}
