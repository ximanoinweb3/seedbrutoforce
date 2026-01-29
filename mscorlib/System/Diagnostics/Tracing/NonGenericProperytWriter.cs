using System;
using System.Reflection;

namespace System.Diagnostics.Tracing
{
	// Token: 0x02000420 RID: 1056
	internal class NonGenericProperytWriter<ContainerType> : PropertyAccessor<!0>
	{
		// Token: 0x0600352C RID: 13612 RVA: 0x000CE597 File Offset: 0x000CC797
		public NonGenericProperytWriter(PropertyAnalysis property)
		{
			this.getterInfo = property.getterInfo;
			this.typeInfo = property.typeInfo;
		}

		// Token: 0x0600352D RID: 13613 RVA: 0x000CE5B8 File Offset: 0x000CC7B8
		public override void Write(TraceLoggingDataCollector collector, ref ContainerType container)
		{
			object value = (container == null) ? null : this.getterInfo.Invoke(container, null);
			this.typeInfo.WriteObjectData(collector, value);
		}

		// Token: 0x0600352E RID: 13614 RVA: 0x000CE5FA File Offset: 0x000CC7FA
		public override object GetData(ContainerType container)
		{
			if (container != null)
			{
				return this.getterInfo.Invoke(container, null);
			}
			return null;
		}

		// Token: 0x04001795 RID: 6037
		private readonly TraceLoggingTypeInfo typeInfo;

		// Token: 0x04001796 RID: 6038
		private readonly MethodInfo getterInfo;
	}
}
