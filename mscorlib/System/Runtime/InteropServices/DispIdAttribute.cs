using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x020008E5 RID: 2277
	[AttributeUsage(AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Event, Inherited = false)]
	[ComVisible(true)]
	[__DynamicallyInvokable]
	public sealed class DispIdAttribute : Attribute
	{
		// Token: 0x06005ECC RID: 24268 RVA: 0x00146B87 File Offset: 0x00144D87
		[__DynamicallyInvokable]
		public DispIdAttribute(int dispId)
		{
			this._val = dispId;
		}

		// Token: 0x170010BA RID: 4282
		// (get) Token: 0x06005ECD RID: 24269 RVA: 0x00146B96 File Offset: 0x00144D96
		[__DynamicallyInvokable]
		public int Value
		{
			[__DynamicallyInvokable]
			get
			{
				return this._val;
			}
		}

		// Token: 0x040029A9 RID: 10665
		internal int _val;
	}
}
