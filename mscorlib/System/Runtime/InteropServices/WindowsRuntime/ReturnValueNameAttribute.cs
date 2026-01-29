using System;

namespace System.Runtime.InteropServices.WindowsRuntime
{
	// Token: 0x0200099E RID: 2462
	[AttributeUsage(AttributeTargets.Delegate | AttributeTargets.ReturnValue, AllowMultiple = false, Inherited = false)]
	[__DynamicallyInvokable]
	public sealed class ReturnValueNameAttribute : Attribute
	{
		// Token: 0x060062A1 RID: 25249 RVA: 0x0014FE79 File Offset: 0x0014E079
		[__DynamicallyInvokable]
		public ReturnValueNameAttribute(string name)
		{
			this.m_Name = name;
		}

		// Token: 0x17001128 RID: 4392
		// (get) Token: 0x060062A2 RID: 25250 RVA: 0x0014FE88 File Offset: 0x0014E088
		[__DynamicallyInvokable]
		public string Name
		{
			[__DynamicallyInvokable]
			get
			{
				return this.m_Name;
			}
		}

		// Token: 0x04002C25 RID: 11301
		private string m_Name;
	}
}
