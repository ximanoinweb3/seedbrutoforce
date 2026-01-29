using System;

namespace System.Diagnostics.Tracing
{
	// Token: 0x0200043C RID: 1084
	internal sealed class UInt64ArrayTypeInfo : TraceLoggingTypeInfo<ulong[]>
	{
		// Token: 0x0600357F RID: 13695 RVA: 0x000CEB83 File Offset: 0x000CCD83
		public override void WriteMetadata(TraceLoggingMetadataCollector collector, string name, EventFieldFormat format)
		{
			collector.AddArray(name, Statics.Format64(format, TraceLoggingDataType.UInt64));
		}

		// Token: 0x06003580 RID: 13696 RVA: 0x000CEB94 File Offset: 0x000CCD94
		public override void WriteData(TraceLoggingDataCollector collector, ref ulong[] value)
		{
			collector.AddArray(value);
		}
	}
}
