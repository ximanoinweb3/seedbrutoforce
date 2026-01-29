using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System
{
	// Token: 0x02000116 RID: 278
	[ComVisible(true)]
	[__DynamicallyInvokable]
	[Serializable]
	public class NotSupportedException : SystemException
	{
		// Token: 0x06001081 RID: 4225 RVA: 0x0003162D File Offset: 0x0002F82D
		[__DynamicallyInvokable]
		public NotSupportedException() : base(Environment.GetResourceString("Arg_NotSupportedException"))
		{
			base.SetErrorCode(-2146233067);
		}

		// Token: 0x06001082 RID: 4226 RVA: 0x0003164A File Offset: 0x0002F84A
		[__DynamicallyInvokable]
		public NotSupportedException(string message) : base(message)
		{
			base.SetErrorCode(-2146233067);
		}

		// Token: 0x06001083 RID: 4227 RVA: 0x0003165E File Offset: 0x0002F85E
		[__DynamicallyInvokable]
		public NotSupportedException(string message, Exception innerException) : base(message, innerException)
		{
			base.SetErrorCode(-2146233067);
		}

		// Token: 0x06001084 RID: 4228 RVA: 0x00031673 File Offset: 0x0002F873
		protected NotSupportedException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
