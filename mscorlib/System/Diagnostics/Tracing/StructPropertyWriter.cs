using System;

namespace System.Diagnostics.Tracing
{
	// Token: 0x02000421 RID: 1057
	internal class StructPropertyWriter<ContainerType, ValueType> : PropertyAccessor<!0>
	{
		// Token: 0x0600352F RID: 13615 RVA: 0x000CE618 File Offset: 0x000CC818
		public StructPropertyWriter(PropertyAnalysis property)
		{
			this.valueTypeInfo = (TraceLoggingTypeInfo<!1>)property.typeInfo;
			this.getter = (StructPropertyWriter<!0, !1>.Getter)Statics.CreateDelegate(typeof(StructPropertyWriter<!0, !1>.Getter), property.getterInfo);
		}

		// Token: 0x06003530 RID: 13616 RVA: 0x000CE654 File Offset: 0x000CC854
		public override void Write(TraceLoggingDataCollector collector, ref ContainerType container)
		{
			ValueType valueType = (container == null) ? default(!1) : this.getter(ref container);
			this.valueTypeInfo.WriteData(collector, ref valueType);
		}

		// Token: 0x06003531 RID: 13617 RVA: 0x000CE694 File Offset: 0x000CC894
		public override object GetData(ContainerType container)
		{
			return (container == null) ? default(!1) : this.getter(ref container);
		}

		// Token: 0x04001797 RID: 6039
		private readonly TraceLoggingTypeInfo<ValueType> valueTypeInfo;

		// Token: 0x04001798 RID: 6040
		private readonly StructPropertyWriter<ContainerType, ValueType>.Getter getter;

		// Token: 0x02000B66 RID: 2918
		// (Invoke) Token: 0x06006B65 RID: 27493
		private delegate ValueType Getter(ref ContainerType container);
	}
}
