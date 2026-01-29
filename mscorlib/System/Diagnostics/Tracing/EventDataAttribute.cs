using System;

namespace System.Diagnostics.Tracing
{
	// Token: 0x02000414 RID: 1044
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct, Inherited = false)]
	[__DynamicallyInvokable]
	public class EventDataAttribute : Attribute
	{
		// Token: 0x170007DF RID: 2015
		// (get) Token: 0x060034D2 RID: 13522 RVA: 0x000CD923 File Offset: 0x000CBB23
		// (set) Token: 0x060034D3 RID: 13523 RVA: 0x000CD92B File Offset: 0x000CBB2B
		[__DynamicallyInvokable]
		public string Name { [__DynamicallyInvokable] get; [__DynamicallyInvokable] set; }

		// Token: 0x170007E0 RID: 2016
		// (get) Token: 0x060034D4 RID: 13524 RVA: 0x000CD934 File Offset: 0x000CBB34
		// (set) Token: 0x060034D5 RID: 13525 RVA: 0x000CD93C File Offset: 0x000CBB3C
		internal EventLevel Level
		{
			get
			{
				return this.level;
			}
			set
			{
				this.level = value;
			}
		}

		// Token: 0x170007E1 RID: 2017
		// (get) Token: 0x060034D6 RID: 13526 RVA: 0x000CD945 File Offset: 0x000CBB45
		// (set) Token: 0x060034D7 RID: 13527 RVA: 0x000CD94D File Offset: 0x000CBB4D
		internal EventOpcode Opcode
		{
			get
			{
				return this.opcode;
			}
			set
			{
				this.opcode = value;
			}
		}

		// Token: 0x170007E2 RID: 2018
		// (get) Token: 0x060034D8 RID: 13528 RVA: 0x000CD956 File Offset: 0x000CBB56
		// (set) Token: 0x060034D9 RID: 13529 RVA: 0x000CD95E File Offset: 0x000CBB5E
		internal EventKeywords Keywords { get; set; }

		// Token: 0x170007E3 RID: 2019
		// (get) Token: 0x060034DA RID: 13530 RVA: 0x000CD967 File Offset: 0x000CBB67
		// (set) Token: 0x060034DB RID: 13531 RVA: 0x000CD96F File Offset: 0x000CBB6F
		internal EventTags Tags { get; set; }

		// Token: 0x060034DC RID: 13532 RVA: 0x000CD978 File Offset: 0x000CBB78
		[__DynamicallyInvokable]
		public EventDataAttribute()
		{
		}

		// Token: 0x04001762 RID: 5986
		private EventLevel level = (EventLevel)(-1);

		// Token: 0x04001763 RID: 5987
		private EventOpcode opcode = (EventOpcode)(-1);
	}
}
