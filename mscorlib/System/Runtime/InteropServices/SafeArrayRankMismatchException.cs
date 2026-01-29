using System;
using System.Runtime.Serialization;

namespace System.Runtime.InteropServices
{
	// Token: 0x0200094A RID: 2378
	[ComVisible(true)]
	[__DynamicallyInvokable]
	[Serializable]
	public class SafeArrayRankMismatchException : SystemException
	{
		// Token: 0x06006136 RID: 24886 RVA: 0x0014C4DE File Offset: 0x0014A6DE
		[__DynamicallyInvokable]
		public SafeArrayRankMismatchException() : base(Environment.GetResourceString("Arg_SafeArrayRankMismatchException"))
		{
			base.SetErrorCode(-2146233032);
		}

		// Token: 0x06006137 RID: 24887 RVA: 0x0014C4FB File Offset: 0x0014A6FB
		[__DynamicallyInvokable]
		public SafeArrayRankMismatchException(string message) : base(message)
		{
			base.SetErrorCode(-2146233032);
		}

		// Token: 0x06006138 RID: 24888 RVA: 0x0014C50F File Offset: 0x0014A70F
		[__DynamicallyInvokable]
		public SafeArrayRankMismatchException(string message, Exception inner) : base(message, inner)
		{
			base.SetErrorCode(-2146233032);
		}

		// Token: 0x06006139 RID: 24889 RVA: 0x0014C524 File Offset: 0x0014A724
		protected SafeArrayRankMismatchException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
