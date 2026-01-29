using System;
using System.Reflection;

namespace System.Runtime.InteropServices
{
	// Token: 0x02000904 RID: 2308
	[AttributeUsage(AttributeTargets.Parameter, Inherited = false)]
	[ComVisible(true)]
	[__DynamicallyInvokable]
	public sealed class OptionalAttribute : Attribute
	{
		// Token: 0x06005F0C RID: 24332 RVA: 0x0014705B File Offset: 0x0014525B
		internal static Attribute GetCustomAttribute(RuntimeParameterInfo parameter)
		{
			if (!parameter.IsOptional)
			{
				return null;
			}
			return new OptionalAttribute();
		}

		// Token: 0x06005F0D RID: 24333 RVA: 0x0014706C File Offset: 0x0014526C
		internal static bool IsDefined(RuntimeParameterInfo parameter)
		{
			return parameter.IsOptional;
		}

		// Token: 0x06005F0E RID: 24334 RVA: 0x00147074 File Offset: 0x00145274
		[__DynamicallyInvokable]
		public OptionalAttribute()
		{
		}
	}
}
