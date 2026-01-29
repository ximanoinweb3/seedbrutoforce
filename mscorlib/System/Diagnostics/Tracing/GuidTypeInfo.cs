using System;

namespace System.Diagnostics.Tracing
{
	// Token: 0x0200044B RID: 1099
	internal sealed class GuidTypeInfo : TraceLoggingTypeInfo<Guid>
	{
		// Token: 0x060035B5 RID: 13749 RVA: 0x000CEE13 File Offset: 0x000CD013
		public override void WriteMetadata(TraceLoggingMetadataCollector collector, string name, EventFieldFormat format)
		{
			collector.AddScalar(name, Statics.MakeDataType(TraceLoggingDataType.Guid, format));
		}

		// Token: 0x060035B6 RID: 13750 RVA: 0x000CEE24 File Offset: 0x000CD024
		public override void WriteData(TraceLoggingDataCollector collector, ref Guid value)
		{
			collector.AddScalar(value);
		}
	}
}
