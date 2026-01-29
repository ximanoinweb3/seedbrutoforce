using System;

namespace System.Diagnostics.Tracing
{
	// Token: 0x0200044F RID: 1103
	internal sealed class TimeSpanTypeInfo : TraceLoggingTypeInfo<TimeSpan>
	{
		// Token: 0x060035C1 RID: 13761 RVA: 0x000CEF39 File Offset: 0x000CD139
		public override void WriteMetadata(TraceLoggingMetadataCollector collector, string name, EventFieldFormat format)
		{
			collector.AddScalar(name, Statics.MakeDataType(TraceLoggingDataType.Int64, format));
		}

		// Token: 0x060035C2 RID: 13762 RVA: 0x000CEF4A File Offset: 0x000CD14A
		public override void WriteData(TraceLoggingDataCollector collector, ref TimeSpan value)
		{
			collector.AddScalar(value.Ticks);
		}
	}
}
