using System;
using System.Runtime.InteropServices;

namespace System.Runtime.CompilerServices
{
	// Token: 0x02000875 RID: 2165
	[AttributeUsage(AttributeTargets.Field)]
	[ComVisible(true)]
	[__DynamicallyInvokable]
	public sealed class AccessedThroughPropertyAttribute : Attribute
	{
		// Token: 0x06005C4F RID: 23631 RVA: 0x00144862 File Offset: 0x00142A62
		[__DynamicallyInvokable]
		public AccessedThroughPropertyAttribute(string propertyName)
		{
			this.propertyName = propertyName;
		}

		// Token: 0x17000FF7 RID: 4087
		// (get) Token: 0x06005C50 RID: 23632 RVA: 0x00144871 File Offset: 0x00142A71
		[__DynamicallyInvokable]
		public string PropertyName
		{
			[__DynamicallyInvokable]
			get
			{
				return this.propertyName;
			}
		}

		// Token: 0x04002954 RID: 10580
		private readonly string propertyName;
	}
}
