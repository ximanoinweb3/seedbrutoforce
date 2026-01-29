using System;

namespace System.Diagnostics.Tracing
{
	// Token: 0x02000445 RID: 1093
	internal sealed class EnumUInt16TypeInfo<EnumType> : TraceLoggingTypeInfo<!0>
	{
		// Token: 0x0600359D RID: 13725 RVA: 0x000CECE8 File Offset: 0x000CCEE8
		public override void WriteMetadata(TraceLoggingMetadataCollector collector, string name, EventFieldFormat format)
		{
			collector.AddScalar(name, Statics.Format16(format, TraceLoggingDataType.UInt16));
		}

		// Token: 0x0600359E RID: 13726 RVA: 0x000CECF8 File Offset: 0x000CCEF8
		public override void WriteData(TraceLoggingDataCollector collector, ref EnumType value)
		{
			collector.AddScalar(EnumHelper<ushort>.Cast<EnumType>(value));
		}

		// Token: 0x0600359F RID: 13727 RVA: 0x000CED0B File Offset: 0x000CCF0B
		public override object GetData(object value)
		{
			return value;
		}
	}
}
