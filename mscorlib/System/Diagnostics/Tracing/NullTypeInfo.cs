using System;

namespace System.Diagnostics.Tracing
{
	// Token: 0x02000425 RID: 1061
	internal sealed class NullTypeInfo<DataType> : TraceLoggingTypeInfo<!0>
	{
		// Token: 0x06003539 RID: 13625 RVA: 0x000CE7FE File Offset: 0x000CC9FE
		public override void WriteMetadata(TraceLoggingMetadataCollector collector, string name, EventFieldFormat format)
		{
			collector.AddGroup(name);
		}

		// Token: 0x0600353A RID: 13626 RVA: 0x000CE808 File Offset: 0x000CCA08
		public override void WriteData(TraceLoggingDataCollector collector, ref DataType value)
		{
		}

		// Token: 0x0600353B RID: 13627 RVA: 0x000CE80A File Offset: 0x000CCA0A
		public override object GetData(object value)
		{
			return null;
		}
	}
}
