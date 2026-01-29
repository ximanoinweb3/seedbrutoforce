using System;

namespace System.Diagnostics.Tracing
{
	// Token: 0x0200043B RID: 1083
	internal sealed class Int64ArrayTypeInfo : TraceLoggingTypeInfo<long[]>
	{
		// Token: 0x0600357C RID: 13692 RVA: 0x000CEB60 File Offset: 0x000CCD60
		public override void WriteMetadata(TraceLoggingMetadataCollector collector, string name, EventFieldFormat format)
		{
			collector.AddArray(name, Statics.Format64(format, TraceLoggingDataType.Int64));
		}

		// Token: 0x0600357D RID: 13693 RVA: 0x000CEB71 File Offset: 0x000CCD71
		public override void WriteData(TraceLoggingDataCollector collector, ref long[] value)
		{
			collector.AddArray(value);
		}
	}
}
