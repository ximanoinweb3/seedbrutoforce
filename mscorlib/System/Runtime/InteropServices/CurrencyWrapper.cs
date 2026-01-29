using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x02000930 RID: 2352
	[ComVisible(true)]
	[__DynamicallyInvokable]
	[Serializable]
	public sealed class CurrencyWrapper
	{
		// Token: 0x060060EE RID: 24814 RVA: 0x0014ABAA File Offset: 0x00148DAA
		[__DynamicallyInvokable]
		public CurrencyWrapper(decimal obj)
		{
			this.m_WrappedObject = obj;
		}

		// Token: 0x060060EF RID: 24815 RVA: 0x0014ABB9 File Offset: 0x00148DB9
		[__DynamicallyInvokable]
		public CurrencyWrapper(object obj)
		{
			if (!(obj is decimal))
			{
				throw new ArgumentException(Environment.GetResourceString("Arg_MustBeDecimal"), "obj");
			}
			this.m_WrappedObject = (decimal)obj;
		}

		// Token: 0x170010FA RID: 4346
		// (get) Token: 0x060060F0 RID: 24816 RVA: 0x0014ABEA File Offset: 0x00148DEA
		[__DynamicallyInvokable]
		public decimal WrappedObject
		{
			[__DynamicallyInvokable]
			get
			{
				return this.m_WrappedObject;
			}
		}

		// Token: 0x04002AD1 RID: 10961
		private decimal m_WrappedObject;
	}
}
