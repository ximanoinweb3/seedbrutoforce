using System;
using System.Runtime.InteropServices;

namespace System.Diagnostics
{
	// Token: 0x020003BC RID: 956
	[AttributeUsage(AttributeTargets.Constructor | AttributeTargets.Method | AttributeTargets.Property, Inherited = false)]
	[ComVisible(true)]
	[__DynamicallyInvokable]
	[Serializable]
	public sealed class DebuggerHiddenAttribute : Attribute
	{
		// Token: 0x060031E1 RID: 12769 RVA: 0x000C017C File Offset: 0x000BE37C
		[__DynamicallyInvokable]
		public DebuggerHiddenAttribute()
		{
		}
	}
}
