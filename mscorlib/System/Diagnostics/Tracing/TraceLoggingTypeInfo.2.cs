using System;
using System.Collections.Generic;
using System.Threading;

namespace System.Diagnostics.Tracing
{
	// Token: 0x0200045A RID: 1114
	internal abstract class TraceLoggingTypeInfo<DataType> : TraceLoggingTypeInfo
	{
		// Token: 0x06003639 RID: 13881 RVA: 0x000D0725 File Offset: 0x000CE925
		protected TraceLoggingTypeInfo() : base(typeof(!0))
		{
		}

		// Token: 0x0600363A RID: 13882 RVA: 0x000D0737 File Offset: 0x000CE937
		protected TraceLoggingTypeInfo(string name, EventLevel level, EventOpcode opcode, EventKeywords keywords, EventTags tags) : base(typeof(!0), name, level, opcode, keywords, tags)
		{
		}

		// Token: 0x17000806 RID: 2054
		// (get) Token: 0x0600363B RID: 13883 RVA: 0x000D0750 File Offset: 0x000CE950
		public static TraceLoggingTypeInfo<DataType> Instance
		{
			get
			{
				return TraceLoggingTypeInfo<!0>.instance ?? TraceLoggingTypeInfo<!0>.InitInstance();
			}
		}

		// Token: 0x0600363C RID: 13884
		public abstract void WriteData(TraceLoggingDataCollector collector, ref DataType value);

		// Token: 0x0600363D RID: 13885 RVA: 0x000D0760 File Offset: 0x000CE960
		public override void WriteObjectData(TraceLoggingDataCollector collector, object value)
		{
			DataType dataType = (value == null) ? default(!0) : ((!0)((object)value));
			this.WriteData(collector, ref dataType);
		}

		// Token: 0x0600363E RID: 13886 RVA: 0x000D078C File Offset: 0x000CE98C
		internal static TraceLoggingTypeInfo<DataType> GetInstance(List<Type> recursionCheck)
		{
			if (TraceLoggingTypeInfo<!0>.instance == null)
			{
				int count = recursionCheck.Count;
				TraceLoggingTypeInfo<DataType> value = Statics.CreateDefaultTypeInfo<DataType>(recursionCheck);
				Interlocked.CompareExchange<TraceLoggingTypeInfo<DataType>>(ref TraceLoggingTypeInfo<!0>.instance, value, null);
				recursionCheck.RemoveRange(count, recursionCheck.Count - count);
			}
			return TraceLoggingTypeInfo<!0>.instance;
		}

		// Token: 0x0600363F RID: 13887 RVA: 0x000D07CF File Offset: 0x000CE9CF
		private static TraceLoggingTypeInfo<DataType> InitInstance()
		{
			return TraceLoggingTypeInfo<!0>.GetInstance(new List<Type>());
		}

		// Token: 0x040017F0 RID: 6128
		private static TraceLoggingTypeInfo<DataType> instance;
	}
}
