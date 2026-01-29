using System;

namespace System.Diagnostics.Tracing
{
	// Token: 0x0200042A RID: 1066
	internal sealed class UInt16TypeInfo : TraceLoggingTypeInfo<ushort>
	{
		// Token: 0x06003549 RID: 13641 RVA: 0x000CE8A1 File Offset: 0x000CCAA1
		public override void WriteMetadata(TraceLoggingMetadataCollector collector, string name, EventFieldFormat format)
		{
			collector.AddScalar(name, Statics.Format16(format, TraceLoggingDataType.UInt16));
		}

		// Token: 0x0600354A RID: 13642 RVA: 0x000CE8B1 File Offset: 0x000CCAB1
		public override void WriteData(TraceLoggingDataCollector collector, ref ushort value)
		{
			collector.AddScalar(value);
		}
	}
}
