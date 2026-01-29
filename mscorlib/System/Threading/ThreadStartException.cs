using System;
using System.Runtime.Serialization;

namespace System.Threading
{
	// Token: 0x020004FE RID: 1278
	[Serializable]
	public sealed class ThreadStartException : SystemException
	{
		// Token: 0x06003D04 RID: 15620 RVA: 0x000E31B8 File Offset: 0x000E13B8
		private ThreadStartException() : base(Environment.GetResourceString("Arg_ThreadStartException"))
		{
			base.SetErrorCode(-2146233051);
		}

		// Token: 0x06003D05 RID: 15621 RVA: 0x000E31D5 File Offset: 0x000E13D5
		private ThreadStartException(Exception reason) : base(Environment.GetResourceString("Arg_ThreadStartException"), reason)
		{
			base.SetErrorCode(-2146233051);
		}

		// Token: 0x06003D06 RID: 15622 RVA: 0x000E31F3 File Offset: 0x000E13F3
		internal ThreadStartException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
