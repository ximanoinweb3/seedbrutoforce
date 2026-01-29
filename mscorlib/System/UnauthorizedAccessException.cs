using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System
{
	// Token: 0x02000154 RID: 340
	[ComVisible(true)]
	[__DynamicallyInvokable]
	[Serializable]
	public class UnauthorizedAccessException : SystemException
	{
		// Token: 0x06001557 RID: 5463 RVA: 0x0003E5C0 File Offset: 0x0003C7C0
		[__DynamicallyInvokable]
		public UnauthorizedAccessException() : base(Environment.GetResourceString("Arg_UnauthorizedAccessException"))
		{
			base.SetErrorCode(-2147024891);
		}

		// Token: 0x06001558 RID: 5464 RVA: 0x0003E5DD File Offset: 0x0003C7DD
		[__DynamicallyInvokable]
		public UnauthorizedAccessException(string message) : base(message)
		{
			base.SetErrorCode(-2147024891);
		}

		// Token: 0x06001559 RID: 5465 RVA: 0x0003E5F1 File Offset: 0x0003C7F1
		[__DynamicallyInvokable]
		public UnauthorizedAccessException(string message, Exception inner) : base(message, inner)
		{
			base.SetErrorCode(-2147024891);
		}

		// Token: 0x0600155A RID: 5466 RVA: 0x0003E606 File Offset: 0x0003C806
		protected UnauthorizedAccessException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
