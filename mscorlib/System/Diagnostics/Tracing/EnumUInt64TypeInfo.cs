using System;

namespace System.Diagnostics.Tracing
{
	// Token: 0x02000449 RID: 1097
	internal sealed class EnumUInt64TypeInfo<EnumType> : TraceLoggingTypeInfo<!0>
	{
		// Token: 0x060035AD RID: 13741 RVA: 0x000CEDA1 File Offset: 0x000CCFA1
		public override void WriteMetadata(TraceLoggingMetadataCollector collector, string name, EventFieldFormat format)
		{
			collector.AddScalar(name, Statics.Format64(format, TraceLoggingDataType.UInt64));
		}

		// Token: 0x060035AE RID: 13742 RVA: 0x000CEDB2 File Offset: 0x000CCFB2
		public override void WriteData(TraceLoggingDataCollector collector, ref EnumType value)
		{
			collector.AddScalar(EnumHelper<ulong>.Cast<EnumType>(value));
		}

		// Token: 0x060035AF RID: 13743 RVA: 0x000CEDC5 File Offset: 0x000CCFC5
		public override object GetData(object value)
		{
			return value;
		}
	}
}
