using System;

namespace System.Diagnostics.Tracing
{
	// Token: 0x020003F9 RID: 1017
	[AttributeUsage(AttributeTargets.Class)]
	[__DynamicallyInvokable]
	public sealed class EventSourceAttribute : Attribute
	{
		// Token: 0x170007CB RID: 1995
		// (get) Token: 0x06003400 RID: 13312 RVA: 0x000C9C05 File Offset: 0x000C7E05
		// (set) Token: 0x06003401 RID: 13313 RVA: 0x000C9C0D File Offset: 0x000C7E0D
		[__DynamicallyInvokable]
		public string Name { [__DynamicallyInvokable] get; [__DynamicallyInvokable] set; }

		// Token: 0x170007CC RID: 1996
		// (get) Token: 0x06003402 RID: 13314 RVA: 0x000C9C16 File Offset: 0x000C7E16
		// (set) Token: 0x06003403 RID: 13315 RVA: 0x000C9C1E File Offset: 0x000C7E1E
		[__DynamicallyInvokable]
		public string Guid { [__DynamicallyInvokable] get; [__DynamicallyInvokable] set; }

		// Token: 0x170007CD RID: 1997
		// (get) Token: 0x06003404 RID: 13316 RVA: 0x000C9C27 File Offset: 0x000C7E27
		// (set) Token: 0x06003405 RID: 13317 RVA: 0x000C9C2F File Offset: 0x000C7E2F
		[__DynamicallyInvokable]
		public string LocalizationResources { [__DynamicallyInvokable] get; [__DynamicallyInvokable] set; }

		// Token: 0x06003406 RID: 13318 RVA: 0x000C9C38 File Offset: 0x000C7E38
		[__DynamicallyInvokable]
		public EventSourceAttribute()
		{
		}
	}
}
