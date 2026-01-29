using System;

namespace System.Diagnostics.Tracing
{
	// Token: 0x0200044A RID: 1098
	internal sealed class StringTypeInfo : TraceLoggingTypeInfo<string>
	{
		// Token: 0x060035B1 RID: 13745 RVA: 0x000CEDD0 File Offset: 0x000CCFD0
		public override void WriteMetadata(TraceLoggingMetadataCollector collector, string name, EventFieldFormat format)
		{
			collector.AddBinary(name, Statics.MakeDataType(TraceLoggingDataType.CountedUtf16String, format));
		}

		// Token: 0x060035B2 RID: 13746 RVA: 0x000CEDE1 File Offset: 0x000CCFE1
		public override void WriteData(TraceLoggingDataCollector collector, ref string value)
		{
			collector.AddBinary(value);
		}

		// Token: 0x060035B3 RID: 13747 RVA: 0x000CEDEC File Offset: 0x000CCFEC
		public override object GetData(object value)
		{
			object obj = base.GetData(value);
			if (obj == null)
			{
				obj = "";
			}
			return obj;
		}
	}
}
