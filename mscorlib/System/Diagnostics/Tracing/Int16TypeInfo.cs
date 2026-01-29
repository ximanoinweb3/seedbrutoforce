using System;

namespace System.Diagnostics.Tracing
{
	// Token: 0x02000429 RID: 1065
	internal sealed class Int16TypeInfo : TraceLoggingTypeInfo<short>
	{
		// Token: 0x06003546 RID: 13638 RVA: 0x000CE87F File Offset: 0x000CCA7F
		public override void WriteMetadata(TraceLoggingMetadataCollector collector, string name, EventFieldFormat format)
		{
			collector.AddScalar(name, Statics.Format16(format, TraceLoggingDataType.Int16));
		}

		// Token: 0x06003547 RID: 13639 RVA: 0x000CE88F File Offset: 0x000CCA8F
		public override void WriteData(TraceLoggingDataCollector collector, ref short value)
		{
			collector.AddScalar(value);
		}
	}
}
