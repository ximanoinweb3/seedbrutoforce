using System;
using System.Runtime.InteropServices;

namespace System.Reflection
{
	// Token: 0x02000588 RID: 1416
	[AttributeUsage(AttributeTargets.Assembly, Inherited = false)]
	[ComVisible(true)]
	[__DynamicallyInvokable]
	public sealed class AssemblyTrademarkAttribute : Attribute
	{
		// Token: 0x0600432B RID: 17195 RVA: 0x000F7907 File Offset: 0x000F5B07
		[__DynamicallyInvokable]
		public AssemblyTrademarkAttribute(string trademark)
		{
			this.m_trademark = trademark;
		}

		// Token: 0x170009F9 RID: 2553
		// (get) Token: 0x0600432C RID: 17196 RVA: 0x000F7916 File Offset: 0x000F5B16
		[__DynamicallyInvokable]
		public string Trademark
		{
			[__DynamicallyInvokable]
			get
			{
				return this.m_trademark;
			}
		}

		// Token: 0x04001B43 RID: 6979
		private string m_trademark;
	}
}
