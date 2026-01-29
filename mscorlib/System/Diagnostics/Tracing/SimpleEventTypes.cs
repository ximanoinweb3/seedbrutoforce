using System;
using System.Threading;

namespace System.Diagnostics.Tracing
{
	// Token: 0x02000424 RID: 1060
	internal class SimpleEventTypes<T> : TraceLoggingEventTypes
	{
		// Token: 0x06003536 RID: 13622 RVA: 0x000CE79E File Offset: 0x000CC99E
		private SimpleEventTypes(TraceLoggingTypeInfo<T> typeInfo) : base(typeInfo.Name, typeInfo.Tags, new TraceLoggingTypeInfo[]
		{
			typeInfo
		})
		{
			this.typeInfo = typeInfo;
		}

		// Token: 0x170007F5 RID: 2037
		// (get) Token: 0x06003537 RID: 13623 RVA: 0x000CE7C3 File Offset: 0x000CC9C3
		public static SimpleEventTypes<T> Instance
		{
			get
			{
				return SimpleEventTypes<!0>.instance ?? SimpleEventTypes<!0>.InitInstance();
			}
		}

		// Token: 0x06003538 RID: 13624 RVA: 0x000CE7D4 File Offset: 0x000CC9D4
		private static SimpleEventTypes<T> InitInstance()
		{
			SimpleEventTypes<T> value = new SimpleEventTypes<!0>(TraceLoggingTypeInfo<!0>.Instance);
			Interlocked.CompareExchange<SimpleEventTypes<T>>(ref SimpleEventTypes<!0>.instance, value, null);
			return SimpleEventTypes<!0>.instance;
		}

		// Token: 0x0400179F RID: 6047
		private static SimpleEventTypes<T> instance;

		// Token: 0x040017A0 RID: 6048
		internal readonly TraceLoggingTypeInfo<T> typeInfo;
	}
}
