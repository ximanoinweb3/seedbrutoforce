using System;

namespace System.Diagnostics.Tracing
{
	// Token: 0x02000437 RID: 1079
	internal sealed class Int16ArrayTypeInfo : TraceLoggingTypeInfo<short[]>
	{
		// Token: 0x06003570 RID: 13680 RVA: 0x000CEAD8 File Offset: 0x000CCCD8
		public override void WriteMetadata(TraceLoggingMetadataCollector collector, string name, EventFieldFormat format)
		{
			collector.AddArray(name, Statics.Format16(format, TraceLoggingDataType.Int16));
		}

		// Token: 0x06003571 RID: 13681 RVA: 0x000CEAE8 File Offset: 0x000CCCE8
		public override void WriteData(TraceLoggingDataCollector collector, ref short[] value)
		{
			collector.AddArray(value);
		}
	}
}
