using System;
using System.Reflection;

namespace System.Runtime.InteropServices
{
	// Token: 0x02000901 RID: 2305
	[AttributeUsage(AttributeTargets.Method, Inherited = false)]
	[ComVisible(true)]
	[__DynamicallyInvokable]
	public sealed class PreserveSigAttribute : Attribute
	{
		// Token: 0x06005F03 RID: 24323 RVA: 0x00146FE9 File Offset: 0x001451E9
		internal static Attribute GetCustomAttribute(RuntimeMethodInfo method)
		{
			if ((method.GetMethodImplementationFlags() & MethodImplAttributes.PreserveSig) == MethodImplAttributes.IL)
			{
				return null;
			}
			return new PreserveSigAttribute();
		}

		// Token: 0x06005F04 RID: 24324 RVA: 0x00147000 File Offset: 0x00145200
		internal static bool IsDefined(RuntimeMethodInfo method)
		{
			return (method.GetMethodImplementationFlags() & MethodImplAttributes.PreserveSig) > MethodImplAttributes.IL;
		}

		// Token: 0x06005F05 RID: 24325 RVA: 0x00147011 File Offset: 0x00145211
		[__DynamicallyInvokable]
		public PreserveSigAttribute()
		{
		}
	}
}
