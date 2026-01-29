using System;

namespace System.Diagnostics.Tracing
{
	// Token: 0x0200041F RID: 1055
	internal abstract class PropertyAccessor<ContainerType>
	{
		// Token: 0x06003528 RID: 13608
		public abstract void Write(TraceLoggingDataCollector collector, ref ContainerType value);

		// Token: 0x06003529 RID: 13609
		public abstract object GetData(ContainerType value);

		// Token: 0x0600352A RID: 13610 RVA: 0x000CE514 File Offset: 0x000CC714
		public static PropertyAccessor<ContainerType> Create(PropertyAnalysis property)
		{
			Type returnType = property.getterInfo.ReturnType;
			if (!Statics.IsValueType(typeof(!0)))
			{
				if (returnType == typeof(int))
				{
					return new ClassPropertyWriter<!0, int>(property);
				}
				if (returnType == typeof(long))
				{
					return new ClassPropertyWriter<!0, long>(property);
				}
				if (returnType == typeof(string))
				{
					return new ClassPropertyWriter<!0, string>(property);
				}
			}
			return new NonGenericProperytWriter<!0>(property);
		}
	}
}
