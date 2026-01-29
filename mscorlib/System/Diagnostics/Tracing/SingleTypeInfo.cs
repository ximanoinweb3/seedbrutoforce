using System;

namespace System.Diagnostics.Tracing
{
	// Token: 0x02000432 RID: 1074
	internal sealed class SingleTypeInfo : TraceLoggingTypeInfo<float>
	{
		// Token: 0x06003561 RID: 13665 RVA: 0x000CE9BC File Offset: 0x000CCBBC
		public override void WriteMetadata(TraceLoggingMetadataCollector collector, string name, EventFieldFormat format)
		{
			collector.AddScalar(name, Statics.Format32(format, TraceLoggingDataType.Float));
		}

		// Token: 0x06003562 RID: 13666 RVA: 0x000CE9CD File Offset: 0x000CCBCD
		public override void WriteData(TraceLoggingDataCollector collector, ref float value)
		{
			collector.AddScalar(value);
		}
	}
}
