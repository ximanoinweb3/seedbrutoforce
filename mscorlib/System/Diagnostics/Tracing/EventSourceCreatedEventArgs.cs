using System;

namespace System.Diagnostics.Tracing
{
	// Token: 0x020003F7 RID: 1015
	public class EventSourceCreatedEventArgs : EventArgs
	{
		// Token: 0x170007BB RID: 1979
		// (get) Token: 0x060033E6 RID: 13286 RVA: 0x000C992C File Offset: 0x000C7B2C
		// (set) Token: 0x060033E7 RID: 13287 RVA: 0x000C9934 File Offset: 0x000C7B34
		public EventSource EventSource { get; internal set; }
	}
}
