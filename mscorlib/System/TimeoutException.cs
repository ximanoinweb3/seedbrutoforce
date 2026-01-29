using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System
{
	// Token: 0x02000142 RID: 322
	[ComVisible(true)]
	[__DynamicallyInvokable]
	[Serializable]
	public class TimeoutException : SystemException
	{
		// Token: 0x06001340 RID: 4928 RVA: 0x000387C6 File Offset: 0x000369C6
		[__DynamicallyInvokable]
		public TimeoutException() : base(Environment.GetResourceString("Arg_TimeoutException"))
		{
			base.SetErrorCode(-2146233083);
		}

		// Token: 0x06001341 RID: 4929 RVA: 0x000387E3 File Offset: 0x000369E3
		[__DynamicallyInvokable]
		public TimeoutException(string message) : base(message)
		{
			base.SetErrorCode(-2146233083);
		}

		// Token: 0x06001342 RID: 4930 RVA: 0x000387F7 File Offset: 0x000369F7
		[__DynamicallyInvokable]
		public TimeoutException(string message, Exception innerException) : base(message, innerException)
		{
			base.SetErrorCode(-2146233083);
		}

		// Token: 0x06001343 RID: 4931 RVA: 0x0003880C File Offset: 0x00036A0C
		protected TimeoutException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
