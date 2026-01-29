using System;

namespace System.Diagnostics.Tracing
{
	// Token: 0x02000438 RID: 1080
	internal sealed class UInt16ArrayTypeInfo : TraceLoggingTypeInfo<ushort[]>
	{
		// Token: 0x06003573 RID: 13683 RVA: 0x000CEAFA File Offset: 0x000CCCFA
		public override void WriteMetadata(TraceLoggingMetadataCollector collector, string name, EventFieldFormat format)
		{
			collector.AddArray(name, Statics.Format16(format, TraceLoggingDataType.UInt16));
		}

		// Token: 0x06003574 RID: 13684 RVA: 0x000CEB0A File Offset: 0x000CCD0A
		public override void WriteData(TraceLoggingDataCollector collector, ref ushort[] value)
		{
			collector.AddArray(value);
		}
	}
}
