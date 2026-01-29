using System;

namespace System.Diagnostics.Tracing
{
	// Token: 0x02000439 RID: 1081
	internal sealed class Int32ArrayTypeInfo : TraceLoggingTypeInfo<int[]>
	{
		// Token: 0x06003576 RID: 13686 RVA: 0x000CEB1C File Offset: 0x000CCD1C
		public override void WriteMetadata(TraceLoggingMetadataCollector collector, string name, EventFieldFormat format)
		{
			collector.AddArray(name, Statics.Format32(format, TraceLoggingDataType.Int32));
		}

		// Token: 0x06003577 RID: 13687 RVA: 0x000CEB2C File Offset: 0x000CCD2C
		public override void WriteData(TraceLoggingDataCollector collector, ref int[] value)
		{
			collector.AddArray(value);
		}
	}
}
