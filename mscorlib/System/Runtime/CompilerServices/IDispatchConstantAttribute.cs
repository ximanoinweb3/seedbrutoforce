using System;
using System.Runtime.InteropServices;

namespace System.Runtime.CompilerServices
{
	// Token: 0x020008CF RID: 2255
	[AttributeUsage(AttributeTargets.Field | AttributeTargets.Parameter, Inherited = false)]
	[ComVisible(true)]
	[Serializable]
	public sealed class IDispatchConstantAttribute : CustomConstantAttribute
	{
		// Token: 0x17001019 RID: 4121
		// (get) Token: 0x06005D29 RID: 23849 RVA: 0x00146A5F File Offset: 0x00144C5F
		public override object Value
		{
			get
			{
				return new DispatchWrapper(null);
			}
		}
	}
}
