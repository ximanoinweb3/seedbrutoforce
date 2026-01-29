using System;

namespace System.Diagnostics.Tracing
{
	// Token: 0x02000428 RID: 1064
	internal sealed class SByteTypeInfo : TraceLoggingTypeInfo<sbyte>
	{
		// Token: 0x06003543 RID: 13635 RVA: 0x000CE85D File Offset: 0x000CCA5D
		public override void WriteMetadata(TraceLoggingMetadataCollector collector, string name, EventFieldFormat format)
		{
			collector.AddScalar(name, Statics.Format8(format, TraceLoggingDataType.Int8));
		}

		// Token: 0x06003544 RID: 13636 RVA: 0x000CE86D File Offset: 0x000CCA6D
		public override void WriteData(TraceLoggingDataCollector collector, ref sbyte value)
		{
			collector.AddScalar(value);
		}
	}
}
