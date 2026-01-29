using System;
using System.Reflection;

namespace System.Runtime.InteropServices
{
	// Token: 0x02000902 RID: 2306
	[AttributeUsage(AttributeTargets.Parameter, Inherited = false)]
	[ComVisible(true)]
	[__DynamicallyInvokable]
	public sealed class InAttribute : Attribute
	{
		// Token: 0x06005F06 RID: 24326 RVA: 0x00147019 File Offset: 0x00145219
		internal static Attribute GetCustomAttribute(RuntimeParameterInfo parameter)
		{
			if (!parameter.IsIn)
			{
				return null;
			}
			return new InAttribute();
		}

		// Token: 0x06005F07 RID: 24327 RVA: 0x0014702A File Offset: 0x0014522A
		internal static bool IsDefined(RuntimeParameterInfo parameter)
		{
			return parameter.IsIn;
		}

		// Token: 0x06005F08 RID: 24328 RVA: 0x00147032 File Offset: 0x00145232
		[__DynamicallyInvokable]
		public InAttribute()
		{
		}
	}
}
