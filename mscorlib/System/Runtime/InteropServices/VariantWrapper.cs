using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x02000934 RID: 2356
	[__DynamicallyInvokable]
	[Serializable]
	public sealed class VariantWrapper
	{
		// Token: 0x060060F9 RID: 24825 RVA: 0x0014AC9A File Offset: 0x00148E9A
		[__DynamicallyInvokable]
		public VariantWrapper(object obj)
		{
			this.m_WrappedObject = obj;
		}

		// Token: 0x170010FE RID: 4350
		// (get) Token: 0x060060FA RID: 24826 RVA: 0x0014ACA9 File Offset: 0x00148EA9
		[__DynamicallyInvokable]
		public object WrappedObject
		{
			[__DynamicallyInvokable]
			get
			{
				return this.m_WrappedObject;
			}
		}

		// Token: 0x04002AD5 RID: 10965
		private object m_WrappedObject;
	}
}
