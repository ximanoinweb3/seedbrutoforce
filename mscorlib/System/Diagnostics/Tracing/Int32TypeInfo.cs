using System;

namespace System.Diagnostics.Tracing
{
	// Token: 0x0200042B RID: 1067
	internal sealed class Int32TypeInfo : TraceLoggingTypeInfo<int>
	{
		// Token: 0x0600354C RID: 13644 RVA: 0x000CE8C3 File Offset: 0x000CCAC3
		public override void WriteMetadata(TraceLoggingMetadataCollector collector, string name, EventFieldFormat format)
		{
			collector.AddScalar(name, Statics.Format32(format, TraceLoggingDataType.Int32));
		}

		// Token: 0x0600354D RID: 13645 RVA: 0x000CE8D3 File Offset: 0x000CCAD3
		public override void WriteData(TraceLoggingDataCollector collector, ref int value)
		{
			collector.AddScalar(value);
		}
	}
}
