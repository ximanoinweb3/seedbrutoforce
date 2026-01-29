using System;
using System.Runtime.Serialization;

namespace System
{
	// Token: 0x020000F6 RID: 246
	[__DynamicallyInvokable]
	[Serializable]
	public sealed class InsufficientExecutionStackException : SystemException
	{
		// Token: 0x06000F0C RID: 3852 RVA: 0x0002EDDD File Offset: 0x0002CFDD
		[__DynamicallyInvokable]
		public InsufficientExecutionStackException() : base(Environment.GetResourceString("Arg_InsufficientExecutionStackException"))
		{
			base.SetErrorCode(-2146232968);
		}

		// Token: 0x06000F0D RID: 3853 RVA: 0x0002EDFA File Offset: 0x0002CFFA
		[__DynamicallyInvokable]
		public InsufficientExecutionStackException(string message) : base(message)
		{
			base.SetErrorCode(-2146232968);
		}

		// Token: 0x06000F0E RID: 3854 RVA: 0x0002EE0E File Offset: 0x0002D00E
		[__DynamicallyInvokable]
		public InsufficientExecutionStackException(string message, Exception innerException) : base(message, innerException)
		{
			base.SetErrorCode(-2146232968);
		}

		// Token: 0x06000F0F RID: 3855 RVA: 0x0002EE23 File Offset: 0x0002D023
		private InsufficientExecutionStackException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
