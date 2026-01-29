using System;

namespace System.Runtime.InteropServices.WindowsRuntime
{
	// Token: 0x02000999 RID: 2457
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Interface, AllowMultiple = false, Inherited = false)]
	[__DynamicallyInvokable]
	public sealed class DefaultInterfaceAttribute : Attribute
	{
		// Token: 0x06006296 RID: 25238 RVA: 0x0014FDF5 File Offset: 0x0014DFF5
		[__DynamicallyInvokable]
		public DefaultInterfaceAttribute(Type defaultInterface)
		{
			this.m_defaultInterface = defaultInterface;
		}

		// Token: 0x17001122 RID: 4386
		// (get) Token: 0x06006297 RID: 25239 RVA: 0x0014FE04 File Offset: 0x0014E004
		[__DynamicallyInvokable]
		public Type DefaultInterface
		{
			[__DynamicallyInvokable]
			get
			{
				return this.m_defaultInterface;
			}
		}

		// Token: 0x04002C1F RID: 11295
		private Type m_defaultInterface;
	}
}
