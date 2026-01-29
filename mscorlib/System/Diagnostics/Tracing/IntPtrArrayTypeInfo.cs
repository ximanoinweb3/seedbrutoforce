using System;

namespace System.Diagnostics.Tracing
{
	// Token: 0x0200043D RID: 1085
	internal sealed class IntPtrArrayTypeInfo : TraceLoggingTypeInfo<IntPtr[]>
	{
		// Token: 0x06003582 RID: 13698 RVA: 0x000CEBA6 File Offset: 0x000CCDA6
		public override void WriteMetadata(TraceLoggingMetadataCollector collector, string name, EventFieldFormat format)
		{
			collector.AddArray(name, Statics.FormatPtr(format, Statics.IntPtrType));
		}

		// Token: 0x06003583 RID: 13699 RVA: 0x000CEBBA File Offset: 0x000CCDBA
		public override void WriteData(TraceLoggingDataCollector collector, ref IntPtr[] value)
		{
			collector.AddArray(value);
		}
	}
}
