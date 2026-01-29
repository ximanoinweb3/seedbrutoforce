using System;
using System.Runtime.InteropServices;

namespace System.Reflection
{
	// Token: 0x02000591 RID: 1425
	[AttributeUsage(AttributeTargets.Assembly, Inherited = false)]
	[ComVisible(true)]
	[__DynamicallyInvokable]
	public sealed class AssemblyCultureAttribute : Attribute
	{
		// Token: 0x0600433D RID: 17213 RVA: 0x000F79E4 File Offset: 0x000F5BE4
		[__DynamicallyInvokable]
		public AssemblyCultureAttribute(string culture)
		{
			this.m_culture = culture;
		}

		// Token: 0x17000A02 RID: 2562
		// (get) Token: 0x0600433E RID: 17214 RVA: 0x000F79F3 File Offset: 0x000F5BF3
		[__DynamicallyInvokable]
		public string Culture
		{
			[__DynamicallyInvokable]
			get
			{
				return this.m_culture;
			}
		}

		// Token: 0x04001B4C RID: 6988
		private string m_culture;
	}
}
