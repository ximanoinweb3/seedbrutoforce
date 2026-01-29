using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x02000906 RID: 2310
	[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Method, AllowMultiple = false)]
	[ComVisible(false)]
	[__DynamicallyInvokable]
	public sealed class DefaultDllImportSearchPathsAttribute : Attribute
	{
		// Token: 0x06005F0F RID: 24335 RVA: 0x0014707C File Offset: 0x0014527C
		[__DynamicallyInvokable]
		public DefaultDllImportSearchPathsAttribute(DllImportSearchPath paths)
		{
			this._paths = paths;
		}

		// Token: 0x170010CA RID: 4298
		// (get) Token: 0x06005F10 RID: 24336 RVA: 0x0014708B File Offset: 0x0014528B
		[__DynamicallyInvokable]
		public DllImportSearchPath Paths
		{
			[__DynamicallyInvokable]
			get
			{
				return this._paths;
			}
		}

		// Token: 0x04002A56 RID: 10838
		internal DllImportSearchPath _paths;
	}
}
