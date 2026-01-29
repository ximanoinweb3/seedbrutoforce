using System;
using System.Runtime.InteropServices;

namespace System.Diagnostics
{
	// Token: 0x020003BE RID: 958
	[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Module, AllowMultiple = false)]
	[ComVisible(true)]
	[__DynamicallyInvokable]
	public sealed class DebuggableAttribute : Attribute
	{
		// Token: 0x060031E3 RID: 12771 RVA: 0x000C018C File Offset: 0x000BE38C
		public DebuggableAttribute(bool isJITTrackingEnabled, bool isJITOptimizerDisabled)
		{
			this.m_debuggingModes = DebuggableAttribute.DebuggingModes.None;
			if (isJITTrackingEnabled)
			{
				this.m_debuggingModes |= DebuggableAttribute.DebuggingModes.Default;
			}
			if (isJITOptimizerDisabled)
			{
				this.m_debuggingModes |= DebuggableAttribute.DebuggingModes.DisableOptimizations;
			}
		}

		// Token: 0x060031E4 RID: 12772 RVA: 0x000C01C1 File Offset: 0x000BE3C1
		[__DynamicallyInvokable]
		public DebuggableAttribute(DebuggableAttribute.DebuggingModes modes)
		{
			this.m_debuggingModes = modes;
		}

		// Token: 0x1700075B RID: 1883
		// (get) Token: 0x060031E5 RID: 12773 RVA: 0x000C01D0 File Offset: 0x000BE3D0
		public bool IsJITTrackingEnabled
		{
			get
			{
				return (this.m_debuggingModes & DebuggableAttribute.DebuggingModes.Default) > DebuggableAttribute.DebuggingModes.None;
			}
		}

		// Token: 0x1700075C RID: 1884
		// (get) Token: 0x060031E6 RID: 12774 RVA: 0x000C01DD File Offset: 0x000BE3DD
		public bool IsJITOptimizerDisabled
		{
			get
			{
				return (this.m_debuggingModes & DebuggableAttribute.DebuggingModes.DisableOptimizations) > DebuggableAttribute.DebuggingModes.None;
			}
		}

		// Token: 0x1700075D RID: 1885
		// (get) Token: 0x060031E7 RID: 12775 RVA: 0x000C01EE File Offset: 0x000BE3EE
		public DebuggableAttribute.DebuggingModes DebuggingFlags
		{
			get
			{
				return this.m_debuggingModes;
			}
		}

		// Token: 0x040015E7 RID: 5607
		private DebuggableAttribute.DebuggingModes m_debuggingModes;

		// Token: 0x02000B4A RID: 2890
		[Flags]
		[ComVisible(true)]
		[__DynamicallyInvokable]
		public enum DebuggingModes
		{
			// Token: 0x040033E4 RID: 13284
			[__DynamicallyInvokable]
			None = 0,
			// Token: 0x040033E5 RID: 13285
			[__DynamicallyInvokable]
			Default = 1,
			// Token: 0x040033E6 RID: 13286
			[__DynamicallyInvokable]
			DisableOptimizations = 256,
			// Token: 0x040033E7 RID: 13287
			[__DynamicallyInvokable]
			IgnoreSymbolStoreSequencePoints = 2,
			// Token: 0x040033E8 RID: 13288
			[__DynamicallyInvokable]
			EnableEditAndContinue = 4
		}
	}
}
