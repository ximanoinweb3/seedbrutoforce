using System;
using System.Collections.Generic;

namespace System.Diagnostics.Tracing
{
	// Token: 0x02000412 RID: 1042
	internal sealed class EnumerableTypeInfo<IterableType, ElementType> : TraceLoggingTypeInfo<!0> where IterableType : IEnumerable<!1>
	{
		// Token: 0x060034CB RID: 13515 RVA: 0x000CD7DD File Offset: 0x000CB9DD
		public EnumerableTypeInfo(TraceLoggingTypeInfo<ElementType> elementInfo)
		{
			this.elementInfo = elementInfo;
		}

		// Token: 0x060034CC RID: 13516 RVA: 0x000CD7EC File Offset: 0x000CB9EC
		public override void WriteMetadata(TraceLoggingMetadataCollector collector, string name, EventFieldFormat format)
		{
			collector.BeginBufferedArray();
			this.elementInfo.WriteMetadata(collector, name, format);
			collector.EndBufferedArray();
		}

		// Token: 0x060034CD RID: 13517 RVA: 0x000CD808 File Offset: 0x000CBA08
		public override void WriteData(TraceLoggingDataCollector collector, ref IterableType value)
		{
			int bookmark = collector.BeginBufferedArray();
			int num = 0;
			if (value != null)
			{
				foreach (ElementType elementType in value)
				{
					ElementType elementType2 = elementType;
					this.elementInfo.WriteData(collector, ref elementType2);
					num++;
				}
			}
			collector.EndBufferedArray(bookmark, num);
		}

		// Token: 0x060034CE RID: 13518 RVA: 0x000CD884 File Offset: 0x000CBA84
		public override object GetData(object value)
		{
			IterableType iterableType = (!0)((object)value);
			List<object> list = new List<object>();
			foreach (ElementType elementType in iterableType)
			{
				list.Add(this.elementInfo.GetData(elementType));
			}
			return list.ToArray();
		}

		// Token: 0x04001760 RID: 5984
		private readonly TraceLoggingTypeInfo<ElementType> elementInfo;
	}
}
