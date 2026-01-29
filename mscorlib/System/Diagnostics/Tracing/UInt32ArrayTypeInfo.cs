using System;

namespace System.Diagnostics.Tracing
{
	// Token: 0x0200043A RID: 1082
	internal sealed class UInt32ArrayTypeInfo : TraceLoggingTypeInfo<uint[]>
	{
		// Token: 0x06003579 RID: 13689 RVA: 0x000CEB3E File Offset: 0x000CCD3E
		public override void WriteMetadata(TraceLoggingMetadataCollector collector, string name, EventFieldFormat format)
		{
			collector.AddArray(name, Statics.Format32(format, TraceLoggingDataType.UInt32));
		}

		// Token: 0x0600357A RID: 13690 RVA: 0x000CEB4E File Offset: 0x000CCD4E
		public override void WriteData(TraceLoggingDataCollector collector, ref uint[] value)
		{
			collector.AddArray(value);
		}
	}
}
