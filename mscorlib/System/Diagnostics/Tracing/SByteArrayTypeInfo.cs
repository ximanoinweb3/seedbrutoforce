using System;

namespace System.Diagnostics.Tracing
{
	// Token: 0x02000436 RID: 1078
	internal sealed class SByteArrayTypeInfo : TraceLoggingTypeInfo<sbyte[]>
	{
		// Token: 0x0600356D RID: 13677 RVA: 0x000CEAB6 File Offset: 0x000CCCB6
		public override void WriteMetadata(TraceLoggingMetadataCollector collector, string name, EventFieldFormat format)
		{
			collector.AddArray(name, Statics.Format8(format, TraceLoggingDataType.Int8));
		}

		// Token: 0x0600356E RID: 13678 RVA: 0x000CEAC6 File Offset: 0x000CCCC6
		public override void WriteData(TraceLoggingDataCollector collector, ref sbyte[] value)
		{
			collector.AddArray(value);
		}
	}
}
