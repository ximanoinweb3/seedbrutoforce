using System;

namespace System.Diagnostics.Tracing
{
	// Token: 0x02000441 RID: 1089
	internal sealed class SingleArrayTypeInfo : TraceLoggingTypeInfo<float[]>
	{
		// Token: 0x0600358E RID: 13710 RVA: 0x000CEC3B File Offset: 0x000CCE3B
		public override void WriteMetadata(TraceLoggingMetadataCollector collector, string name, EventFieldFormat format)
		{
			collector.AddArray(name, Statics.Format32(format, TraceLoggingDataType.Float));
		}

		// Token: 0x0600358F RID: 13711 RVA: 0x000CEC4C File Offset: 0x000CCE4C
		public override void WriteData(TraceLoggingDataCollector collector, ref float[] value)
		{
			collector.AddArray(value);
		}
	}
}
