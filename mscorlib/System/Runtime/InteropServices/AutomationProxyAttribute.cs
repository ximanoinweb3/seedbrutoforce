using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x0200090B RID: 2315
	[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class | AttributeTargets.Interface, Inherited = false)]
	[ComVisible(true)]
	public sealed class AutomationProxyAttribute : Attribute
	{
		// Token: 0x06005F22 RID: 24354 RVA: 0x001473E8 File Offset: 0x001455E8
		public AutomationProxyAttribute(bool val)
		{
			this._val = val;
		}

		// Token: 0x170010CF RID: 4303
		// (get) Token: 0x06005F23 RID: 24355 RVA: 0x001473F7 File Offset: 0x001455F7
		public bool Value
		{
			get
			{
				return this._val;
			}
		}

		// Token: 0x04002A67 RID: 10855
		internal bool _val;
	}
}
