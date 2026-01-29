using System;

namespace System.Diagnostics.Tracing
{
	// Token: 0x0200044C RID: 1100
	internal sealed class GuidArrayTypeInfo : TraceLoggingTypeInfo<Guid[]>
	{
		// Token: 0x060035B8 RID: 13752 RVA: 0x000CEE3A File Offset: 0x000CD03A
		public override void WriteMetadata(TraceLoggingMetadataCollector collector, string name, EventFieldFormat format)
		{
			collector.AddArray(name, Statics.MakeDataType(TraceLoggingDataType.Guid, format));
		}

		// Token: 0x060035B9 RID: 13753 RVA: 0x000CEE4B File Offset: 0x000CD04B
		public override void WriteData(TraceLoggingDataCollector collector, ref Guid[] value)
		{
			collector.AddArray(value);
		}
	}
}
