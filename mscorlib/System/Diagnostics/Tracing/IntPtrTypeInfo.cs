using System;

namespace System.Diagnostics.Tracing
{
	// Token: 0x0200042F RID: 1071
	internal sealed class IntPtrTypeInfo : TraceLoggingTypeInfo<IntPtr>
	{
		// Token: 0x06003558 RID: 13656 RVA: 0x000CE94D File Offset: 0x000CCB4D
		public override void WriteMetadata(TraceLoggingMetadataCollector collector, string name, EventFieldFormat format)
		{
			collector.AddScalar(name, Statics.FormatPtr(format, Statics.IntPtrType));
		}

		// Token: 0x06003559 RID: 13657 RVA: 0x000CE961 File Offset: 0x000CCB61
		public override void WriteData(TraceLoggingDataCollector collector, ref IntPtr value)
		{
			collector.AddScalar(value);
		}
	}
}
