using System;

namespace System.Diagnostics.Tracing
{
	// Token: 0x02000459 RID: 1113
	internal abstract class TraceLoggingTypeInfo
	{
		// Token: 0x0600362E RID: 13870 RVA: 0x000D063E File Offset: 0x000CE83E
		internal TraceLoggingTypeInfo(Type dataType)
		{
			if (dataType == null)
			{
				throw new ArgumentNullException("dataType");
			}
			this.name = dataType.Name;
			this.dataType = dataType;
		}

		// Token: 0x0600362F RID: 13871 RVA: 0x000D067C File Offset: 0x000CE87C
		internal TraceLoggingTypeInfo(Type dataType, string name, EventLevel level, EventOpcode opcode, EventKeywords keywords, EventTags tags)
		{
			if (dataType == null)
			{
				throw new ArgumentNullException("dataType");
			}
			if (name == null)
			{
				throw new ArgumentNullException("eventName");
			}
			Statics.CheckName(name);
			this.name = name;
			this.keywords = keywords;
			this.level = level;
			this.opcode = opcode;
			this.tags = tags;
			this.dataType = dataType;
		}

		// Token: 0x17000800 RID: 2048
		// (get) Token: 0x06003630 RID: 13872 RVA: 0x000D06F2 File Offset: 0x000CE8F2
		public string Name
		{
			get
			{
				return this.name;
			}
		}

		// Token: 0x17000801 RID: 2049
		// (get) Token: 0x06003631 RID: 13873 RVA: 0x000D06FA File Offset: 0x000CE8FA
		public EventLevel Level
		{
			get
			{
				return this.level;
			}
		}

		// Token: 0x17000802 RID: 2050
		// (get) Token: 0x06003632 RID: 13874 RVA: 0x000D0702 File Offset: 0x000CE902
		public EventOpcode Opcode
		{
			get
			{
				return this.opcode;
			}
		}

		// Token: 0x17000803 RID: 2051
		// (get) Token: 0x06003633 RID: 13875 RVA: 0x000D070A File Offset: 0x000CE90A
		public EventKeywords Keywords
		{
			get
			{
				return this.keywords;
			}
		}

		// Token: 0x17000804 RID: 2052
		// (get) Token: 0x06003634 RID: 13876 RVA: 0x000D0712 File Offset: 0x000CE912
		public EventTags Tags
		{
			get
			{
				return this.tags;
			}
		}

		// Token: 0x17000805 RID: 2053
		// (get) Token: 0x06003635 RID: 13877 RVA: 0x000D071A File Offset: 0x000CE91A
		internal Type DataType
		{
			get
			{
				return this.dataType;
			}
		}

		// Token: 0x06003636 RID: 13878
		public abstract void WriteMetadata(TraceLoggingMetadataCollector collector, string name, EventFieldFormat format);

		// Token: 0x06003637 RID: 13879
		public abstract void WriteObjectData(TraceLoggingDataCollector collector, object value);

		// Token: 0x06003638 RID: 13880 RVA: 0x000D0722 File Offset: 0x000CE922
		public virtual object GetData(object value)
		{
			return value;
		}

		// Token: 0x040017EA RID: 6122
		private readonly string name;

		// Token: 0x040017EB RID: 6123
		private readonly EventKeywords keywords;

		// Token: 0x040017EC RID: 6124
		private readonly EventLevel level = (EventLevel)(-1);

		// Token: 0x040017ED RID: 6125
		private readonly EventOpcode opcode = (EventOpcode)(-1);

		// Token: 0x040017EE RID: 6126
		private readonly EventTags tags;

		// Token: 0x040017EF RID: 6127
		private readonly Type dataType;
	}
}
