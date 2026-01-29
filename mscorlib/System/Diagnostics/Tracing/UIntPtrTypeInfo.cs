using System;

namespace System.Diagnostics.Tracing
{
	// Token: 0x02000430 RID: 1072
	internal sealed class UIntPtrTypeInfo : TraceLoggingTypeInfo<UIntPtr>
	{
		// Token: 0x0600355B RID: 13659 RVA: 0x000CE973 File Offset: 0x000CCB73
		public override void WriteMetadata(TraceLoggingMetadataCollector collector, string name, EventFieldFormat format)
		{
			collector.AddScalar(name, Statics.FormatPtr(format, Statics.UIntPtrType));
		}

		// Token: 0x0600355C RID: 13660 RVA: 0x000CE987 File Offset: 0x000CCB87
		public override void WriteData(TraceLoggingDataCollector collector, ref UIntPtr value)
		{
			collector.AddScalar(value);
		}
	}
}
