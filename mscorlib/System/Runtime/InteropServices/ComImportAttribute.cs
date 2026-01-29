using System;
using System.Reflection;

namespace System.Runtime.InteropServices
{
	// Token: 0x020008FF RID: 2303
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Interface, Inherited = false)]
	[ComVisible(true)]
	[__DynamicallyInvokable]
	public sealed class ComImportAttribute : Attribute
	{
		// Token: 0x06005EFE RID: 24318 RVA: 0x00146FA2 File Offset: 0x001451A2
		internal static Attribute GetCustomAttribute(RuntimeType type)
		{
			if ((type.Attributes & TypeAttributes.Import) == TypeAttributes.NotPublic)
			{
				return null;
			}
			return new ComImportAttribute();
		}

		// Token: 0x06005EFF RID: 24319 RVA: 0x00146FB9 File Offset: 0x001451B9
		internal static bool IsDefined(RuntimeType type)
		{
			return (type.Attributes & TypeAttributes.Import) > TypeAttributes.NotPublic;
		}

		// Token: 0x06005F00 RID: 24320 RVA: 0x00146FCA File Offset: 0x001451CA
		[__DynamicallyInvokable]
		public ComImportAttribute()
		{
		}
	}
}
