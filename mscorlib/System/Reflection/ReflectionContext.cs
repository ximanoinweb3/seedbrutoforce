using System;

namespace System.Reflection
{
	// Token: 0x020005F0 RID: 1520
	[__DynamicallyInvokable]
	public abstract class ReflectionContext
	{
		// Token: 0x06004775 RID: 18293 RVA: 0x00102A4E File Offset: 0x00100C4E
		[__DynamicallyInvokable]
		protected ReflectionContext()
		{
		}

		// Token: 0x06004776 RID: 18294
		[__DynamicallyInvokable]
		public abstract Assembly MapAssembly(Assembly assembly);

		// Token: 0x06004777 RID: 18295
		[__DynamicallyInvokable]
		public abstract TypeInfo MapType(TypeInfo type);

		// Token: 0x06004778 RID: 18296 RVA: 0x00102A56 File Offset: 0x00100C56
		[__DynamicallyInvokable]
		public virtual TypeInfo GetTypeForObject(object value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			return this.MapType(value.GetType().GetTypeInfo());
		}
	}
}
