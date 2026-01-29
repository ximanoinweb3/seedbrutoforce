using System;
using System.Runtime.InteropServices;

namespace System.Diagnostics
{
	// Token: 0x020003B8 RID: 952
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
	[ComVisible(true)]
	[__DynamicallyInvokable]
	[Serializable]
	public sealed class ConditionalAttribute : Attribute
	{
		// Token: 0x060031D1 RID: 12753 RVA: 0x000C007E File Offset: 0x000BE27E
		[__DynamicallyInvokable]
		public ConditionalAttribute(string conditionString)
		{
			this.m_conditionString = conditionString;
		}

		// Token: 0x17000759 RID: 1881
		// (get) Token: 0x060031D2 RID: 12754 RVA: 0x000C008D File Offset: 0x000BE28D
		[__DynamicallyInvokable]
		public string ConditionString
		{
			[__DynamicallyInvokable]
			get
			{
				return this.m_conditionString;
			}
		}

		// Token: 0x040015E4 RID: 5604
		private string m_conditionString;
	}
}
