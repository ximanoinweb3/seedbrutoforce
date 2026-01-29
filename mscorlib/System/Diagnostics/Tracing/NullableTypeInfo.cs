using System;
using System.Collections.Generic;

namespace System.Diagnostics.Tracing
{
	// Token: 0x02000452 RID: 1106
	internal sealed class NullableTypeInfo<T> : TraceLoggingTypeInfo<!0?> where T : struct
	{
		// Token: 0x060035CB RID: 13771 RVA: 0x000CF083 File Offset: 0x000CD283
		public NullableTypeInfo(List<Type> recursionCheck)
		{
			this.valueInfo = TraceLoggingTypeInfo<!0>.GetInstance(recursionCheck);
		}

		// Token: 0x060035CC RID: 13772 RVA: 0x000CF098 File Offset: 0x000CD298
		public override void WriteMetadata(TraceLoggingMetadataCollector collector, string name, EventFieldFormat format)
		{
			TraceLoggingMetadataCollector traceLoggingMetadataCollector = collector.AddGroup(name);
			traceLoggingMetadataCollector.AddScalar("HasValue", TraceLoggingDataType.Boolean8);
			this.valueInfo.WriteMetadata(traceLoggingMetadataCollector, "Value", format);
		}

		// Token: 0x060035CD RID: 13773 RVA: 0x000CF0D0 File Offset: 0x000CD2D0
		public override void WriteData(TraceLoggingDataCollector collector, ref T? value)
		{
			bool flag = value != null;
			collector.AddScalar(flag);
			T t = flag ? value.Value : default(!0);
			this.valueInfo.WriteData(collector, ref t);
		}

		// Token: 0x040017A3 RID: 6051
		private readonly TraceLoggingTypeInfo<T> valueInfo;
	}
}
