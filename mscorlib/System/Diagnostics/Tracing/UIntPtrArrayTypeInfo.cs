using System;

namespace System.Diagnostics.Tracing
{
	// Token: 0x0200043E RID: 1086
	internal sealed class UIntPtrArrayTypeInfo : TraceLoggingTypeInfo<UIntPtr[]>
	{
		// Token: 0x06003585 RID: 13701 RVA: 0x000CEBCC File Offset: 0x000CCDCC
		public override void WriteMetadata(TraceLoggingMetadataCollector collector, string name, EventFieldFormat format)
		{
			collector.AddArray(name, Statics.FormatPtr(format, Statics.UIntPtrType));
		}

		// Token: 0x06003586 RID: 13702 RVA: 0x000CEBE0 File Offset: 0x000CCDE0
		public override void WriteData(TraceLoggingDataCollector collector, ref UIntPtr[] value)
		{
			collector.AddArray(value);
		}
	}
}
