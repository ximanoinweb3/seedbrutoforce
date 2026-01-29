using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System.IO
{
	// Token: 0x02000181 RID: 385
	[ComVisible(true)]
	[__DynamicallyInvokable]
	[Serializable]
	public class EndOfStreamException : IOException
	{
		// Token: 0x06001797 RID: 6039 RVA: 0x0004BB45 File Offset: 0x00049D45
		[__DynamicallyInvokable]
		public EndOfStreamException() : base(Environment.GetResourceString("Arg_EndOfStreamException"))
		{
			base.SetErrorCode(-2147024858);
		}

		// Token: 0x06001798 RID: 6040 RVA: 0x0004BB62 File Offset: 0x00049D62
		[__DynamicallyInvokable]
		public EndOfStreamException(string message) : base(message)
		{
			base.SetErrorCode(-2147024858);
		}

		// Token: 0x06001799 RID: 6041 RVA: 0x0004BB76 File Offset: 0x00049D76
		[__DynamicallyInvokable]
		public EndOfStreamException(string message, Exception innerException) : base(message, innerException)
		{
			base.SetErrorCode(-2147024858);
		}

		// Token: 0x0600179A RID: 6042 RVA: 0x0004BB8B File Offset: 0x00049D8B
		protected EndOfStreamException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
