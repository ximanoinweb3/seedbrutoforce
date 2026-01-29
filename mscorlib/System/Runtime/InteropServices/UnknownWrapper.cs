using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x02000933 RID: 2355
	[ComVisible(true)]
	[__DynamicallyInvokable]
	[Serializable]
	public sealed class UnknownWrapper
	{
		// Token: 0x060060F7 RID: 24823 RVA: 0x0014AC83 File Offset: 0x00148E83
		[__DynamicallyInvokable]
		public UnknownWrapper(object obj)
		{
			this.m_WrappedObject = obj;
		}

		// Token: 0x170010FD RID: 4349
		// (get) Token: 0x060060F8 RID: 24824 RVA: 0x0014AC92 File Offset: 0x00148E92
		[__DynamicallyInvokable]
		public object WrappedObject
		{
			[__DynamicallyInvokable]
			get
			{
				return this.m_WrappedObject;
			}
		}

		// Token: 0x04002AD4 RID: 10964
		private object m_WrappedObject;
	}
}
