using System;
using System.Reflection;
using System.Runtime.InteropServices;

namespace System.Runtime.CompilerServices
{
	// Token: 0x02000881 RID: 2177
	[AttributeUsage(AttributeTargets.Field | AttributeTargets.Parameter, Inherited = false)]
	[ComVisible(true)]
	[__DynamicallyInvokable]
	[Serializable]
	public abstract class CustomConstantAttribute : Attribute
	{
		// Token: 0x17000FF9 RID: 4089
		// (get) Token: 0x06005C70 RID: 23664
		[__DynamicallyInvokable]
		public abstract object Value { [__DynamicallyInvokable] get; }

		// Token: 0x06005C71 RID: 23665 RVA: 0x0014496C File Offset: 0x00142B6C
		internal static object GetRawConstant(CustomAttributeData attr)
		{
			foreach (CustomAttributeNamedArgument customAttributeNamedArgument in attr.NamedArguments)
			{
				if (customAttributeNamedArgument.MemberInfo.Name.Equals("Value"))
				{
					return customAttributeNamedArgument.TypedValue.Value;
				}
			}
			return DBNull.Value;
		}

		// Token: 0x06005C72 RID: 23666 RVA: 0x001449E4 File Offset: 0x00142BE4
		[__DynamicallyInvokable]
		protected CustomConstantAttribute()
		{
		}
	}
}
