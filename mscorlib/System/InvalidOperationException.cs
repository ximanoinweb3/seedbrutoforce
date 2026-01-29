using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System
{
	// Token: 0x02000100 RID: 256
	[ComVisible(true)]
	[__DynamicallyInvokable]
	[Serializable]
	public class InvalidOperationException : SystemException
	{
		// Token: 0x06000FB1 RID: 4017 RVA: 0x0003020D File Offset: 0x0002E40D
		[__DynamicallyInvokable]
		public InvalidOperationException() : base(Environment.GetResourceString("Arg_InvalidOperationException"))
		{
			base.SetErrorCode(-2146233079);
		}

		// Token: 0x06000FB2 RID: 4018 RVA: 0x0003022A File Offset: 0x0002E42A
		[__DynamicallyInvokable]
		public InvalidOperationException(string message) : base(message)
		{
			base.SetErrorCode(-2146233079);
		}

		// Token: 0x06000FB3 RID: 4019 RVA: 0x0003023E File Offset: 0x0002E43E
		[__DynamicallyInvokable]
		public InvalidOperationException(string message, Exception innerException) : base(message, innerException)
		{
			base.SetErrorCode(-2146233079);
		}

		// Token: 0x06000FB4 RID: 4020 RVA: 0x00030253 File Offset: 0x0002E453
		protected InvalidOperationException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
