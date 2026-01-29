using System;

namespace System.Diagnostics.Tracing
{
	// Token: 0x0200042D RID: 1069
	internal sealed class Int64TypeInfo : TraceLoggingTypeInfo<long>
	{
		// Token: 0x06003552 RID: 13650 RVA: 0x000CE907 File Offset: 0x000CCB07
		public override void WriteMetadata(TraceLoggingMetadataCollector collector, string name, EventFieldFormat format)
		{
			collector.AddScalar(name, Statics.Format64(format, TraceLoggingDataType.Int64));
		}

		// Token: 0x06003553 RID: 13651 RVA: 0x000CE918 File Offset: 0x000CCB18
		public override void WriteData(TraceLoggingDataCollector collector, ref long value)
		{
			collector.AddScalar(value);
		}
	}
}
