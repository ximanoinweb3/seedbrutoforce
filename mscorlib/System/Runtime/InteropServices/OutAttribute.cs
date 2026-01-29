using System;
using System.Reflection;

namespace System.Runtime.InteropServices
{
	// Token: 0x02000903 RID: 2307
	[AttributeUsage(AttributeTargets.Parameter, Inherited = false)]
	[ComVisible(true)]
	[__DynamicallyInvokable]
	public sealed class OutAttribute : Attribute
	{
		// Token: 0x06005F09 RID: 24329 RVA: 0x0014703A File Offset: 0x0014523A
		internal static Attribute GetCustomAttribute(RuntimeParameterInfo parameter)
		{
			if (!parameter.IsOut)
			{
				return null;
			}
			return new OutAttribute();
		}

		// Token: 0x06005F0A RID: 24330 RVA: 0x0014704B File Offset: 0x0014524B
		internal static bool IsDefined(RuntimeParameterInfo parameter)
		{
			return parameter.IsOut;
		}

		// Token: 0x06005F0B RID: 24331 RVA: 0x00147053 File Offset: 0x00145253
		[__DynamicallyInvokable]
		public OutAttribute()
		{
		}
	}
}
