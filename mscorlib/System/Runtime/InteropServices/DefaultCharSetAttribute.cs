using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x02000912 RID: 2322
	[AttributeUsage(AttributeTargets.Module, Inherited = false)]
	[ComVisible(true)]
	[__DynamicallyInvokable]
	public sealed class DefaultCharSetAttribute : Attribute
	{
		// Token: 0x06005F36 RID: 24374 RVA: 0x001474E4 File Offset: 0x001456E4
		[__DynamicallyInvokable]
		public DefaultCharSetAttribute(CharSet charSet)
		{
			this._CharSet = charSet;
		}

		// Token: 0x170010DC RID: 4316
		// (get) Token: 0x06005F37 RID: 24375 RVA: 0x001474F3 File Offset: 0x001456F3
		[__DynamicallyInvokable]
		public CharSet CharSet
		{
			[__DynamicallyInvokable]
			get
			{
				return this._CharSet;
			}
		}

		// Token: 0x04002A75 RID: 10869
		internal CharSet _CharSet;
	}
}
