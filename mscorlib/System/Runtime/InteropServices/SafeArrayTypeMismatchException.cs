using System;
using System.Runtime.Serialization;

namespace System.Runtime.InteropServices
{
	// Token: 0x0200094B RID: 2379
	[ComVisible(true)]
	[__DynamicallyInvokable]
	[Serializable]
	public class SafeArrayTypeMismatchException : SystemException
	{
		// Token: 0x0600613A RID: 24890 RVA: 0x0014C52E File Offset: 0x0014A72E
		[__DynamicallyInvokable]
		public SafeArrayTypeMismatchException() : base(Environment.GetResourceString("Arg_SafeArrayTypeMismatchException"))
		{
			base.SetErrorCode(-2146233037);
		}

		// Token: 0x0600613B RID: 24891 RVA: 0x0014C54B File Offset: 0x0014A74B
		[__DynamicallyInvokable]
		public SafeArrayTypeMismatchException(string message) : base(message)
		{
			base.SetErrorCode(-2146233037);
		}

		// Token: 0x0600613C RID: 24892 RVA: 0x0014C55F File Offset: 0x0014A75F
		[__DynamicallyInvokable]
		public SafeArrayTypeMismatchException(string message, Exception inner) : base(message, inner)
		{
			base.SetErrorCode(-2146233037);
		}

		// Token: 0x0600613D RID: 24893 RVA: 0x0014C574 File Offset: 0x0014A774
		protected SafeArrayTypeMismatchException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
