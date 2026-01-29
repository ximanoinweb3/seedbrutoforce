using System;

namespace System.Diagnostics.Tracing
{
	// Token: 0x0200042C RID: 1068
	internal sealed class UInt32TypeInfo : TraceLoggingTypeInfo<uint>
	{
		// Token: 0x0600354F RID: 13647 RVA: 0x000CE8E5 File Offset: 0x000CCAE5
		public override void WriteMetadata(TraceLoggingMetadataCollector collector, string name, EventFieldFormat format)
		{
			collector.AddScalar(name, Statics.Format32(format, TraceLoggingDataType.UInt32));
		}

		// Token: 0x06003550 RID: 13648 RVA: 0x000CE8F5 File Offset: 0x000CCAF5
		public override void WriteData(TraceLoggingDataCollector collector, ref uint value)
		{
			collector.AddScalar(value);
		}
	}
}
