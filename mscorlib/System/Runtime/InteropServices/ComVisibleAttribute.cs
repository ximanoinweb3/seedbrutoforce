using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x020008EB RID: 2283
	[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum | AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Interface | AttributeTargets.Delegate, Inherited = false)]
	[ComVisible(true)]
	[__DynamicallyInvokable]
	public sealed class ComVisibleAttribute : Attribute
	{
		// Token: 0x06005ED6 RID: 24278 RVA: 0x00146C01 File Offset: 0x00144E01
		[__DynamicallyInvokable]
		public ComVisibleAttribute(bool visibility)
		{
			this._val = visibility;
		}

		// Token: 0x170010BE RID: 4286
		// (get) Token: 0x06005ED7 RID: 24279 RVA: 0x00146C10 File Offset: 0x00144E10
		[__DynamicallyInvokable]
		public bool Value
		{
			[__DynamicallyInvokable]
			get
			{
				return this._val;
			}
		}

		// Token: 0x040029B6 RID: 10678
		internal bool _val;
	}
}
