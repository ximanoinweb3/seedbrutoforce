using System;
using System.Collections.Generic;

namespace System.Diagnostics.Tracing
{
	// Token: 0x02000451 RID: 1105
	internal sealed class KeyValuePairTypeInfo<K, V> : TraceLoggingTypeInfo<KeyValuePair<!0, !1>>
	{
		// Token: 0x060035C7 RID: 13767 RVA: 0x000CEF8D File Offset: 0x000CD18D
		public KeyValuePairTypeInfo(List<Type> recursionCheck)
		{
			this.keyInfo = TraceLoggingTypeInfo<!0>.GetInstance(recursionCheck);
			this.valueInfo = TraceLoggingTypeInfo<!1>.GetInstance(recursionCheck);
		}

		// Token: 0x060035C8 RID: 13768 RVA: 0x000CEFB0 File Offset: 0x000CD1B0
		public override void WriteMetadata(TraceLoggingMetadataCollector collector, string name, EventFieldFormat format)
		{
			TraceLoggingMetadataCollector collector2 = collector.AddGroup(name);
			this.keyInfo.WriteMetadata(collector2, "Key", EventFieldFormat.Default);
			this.valueInfo.WriteMetadata(collector2, "Value", format);
		}

		// Token: 0x060035C9 RID: 13769 RVA: 0x000CEFEC File Offset: 0x000CD1EC
		public override void WriteData(TraceLoggingDataCollector collector, ref KeyValuePair<K, V> value)
		{
			K key = value.Key;
			V value2 = value.Value;
			this.keyInfo.WriteData(collector, ref key);
			this.valueInfo.WriteData(collector, ref value2);
		}

		// Token: 0x060035CA RID: 13770 RVA: 0x000CF024 File Offset: 0x000CD224
		public override object GetData(object value)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			KeyValuePair<K, V> keyValuePair = (KeyValuePair<!0, !1>)value;
			dictionary.Add("Key", this.keyInfo.GetData(keyValuePair.Key));
			dictionary.Add("Value", this.valueInfo.GetData(keyValuePair.Value));
			return dictionary;
		}

		// Token: 0x040017A1 RID: 6049
		private readonly TraceLoggingTypeInfo<K> keyInfo;

		// Token: 0x040017A2 RID: 6050
		private readonly TraceLoggingTypeInfo<V> valueInfo;
	}
}
