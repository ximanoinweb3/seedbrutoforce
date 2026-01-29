using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System
{
	// Token: 0x0200011E RID: 286
	[ComVisible(true)]
	[__DynamicallyInvokable]
	[Serializable]
	public class OverflowException : ArithmeticException
	{
		// Token: 0x060010D5 RID: 4309 RVA: 0x00032C6B File Offset: 0x00030E6B
		[__DynamicallyInvokable]
		public OverflowException() : base(Environment.GetResourceString("Arg_OverflowException"))
		{
			base.SetErrorCode(-2146233066);
		}

		// Token: 0x060010D6 RID: 4310 RVA: 0x00032C88 File Offset: 0x00030E88
		[__DynamicallyInvokable]
		public OverflowException(string message) : base(message)
		{
			base.SetErrorCode(-2146233066);
		}

		// Token: 0x060010D7 RID: 4311 RVA: 0x00032C9C File Offset: 0x00030E9C
		[__DynamicallyInvokable]
		public OverflowException(string message, Exception innerException) : base(message, innerException)
		{
			base.SetErrorCode(-2146233066);
		}

		// Token: 0x060010D8 RID: 4312 RVA: 0x00032CB1 File Offset: 0x00030EB1
		protected OverflowException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
