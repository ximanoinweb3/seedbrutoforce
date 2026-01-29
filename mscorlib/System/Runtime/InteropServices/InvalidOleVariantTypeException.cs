using System;
using System.Runtime.Serialization;

namespace System.Runtime.InteropServices
{
	// Token: 0x02000920 RID: 2336
	[ComVisible(true)]
	[__DynamicallyInvokable]
	[Serializable]
	public class InvalidOleVariantTypeException : SystemException
	{
		// Token: 0x06005F95 RID: 24469 RVA: 0x00147FD1 File Offset: 0x001461D1
		[__DynamicallyInvokable]
		public InvalidOleVariantTypeException() : base(Environment.GetResourceString("Arg_InvalidOleVariantTypeException"))
		{
			base.SetErrorCode(-2146233039);
		}

		// Token: 0x06005F96 RID: 24470 RVA: 0x00147FEE File Offset: 0x001461EE
		[__DynamicallyInvokable]
		public InvalidOleVariantTypeException(string message) : base(message)
		{
			base.SetErrorCode(-2146233039);
		}

		// Token: 0x06005F97 RID: 24471 RVA: 0x00148002 File Offset: 0x00146202
		[__DynamicallyInvokable]
		public InvalidOleVariantTypeException(string message, Exception inner) : base(message, inner)
		{
			base.SetErrorCode(-2146233039);
		}

		// Token: 0x06005F98 RID: 24472 RVA: 0x00148017 File Offset: 0x00146217
		protected InvalidOleVariantTypeException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
