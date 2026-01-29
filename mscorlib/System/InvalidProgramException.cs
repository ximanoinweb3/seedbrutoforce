using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System
{
	// Token: 0x02000101 RID: 257
	[ComVisible(true)]
	[__DynamicallyInvokable]
	[Serializable]
	public sealed class InvalidProgramException : SystemException
	{
		// Token: 0x06000FB5 RID: 4021 RVA: 0x0003025D File Offset: 0x0002E45D
		[__DynamicallyInvokable]
		public InvalidProgramException() : base(Environment.GetResourceString("InvalidProgram_Default"))
		{
			base.SetErrorCode(-2146233030);
		}

		// Token: 0x06000FB6 RID: 4022 RVA: 0x0003027A File Offset: 0x0002E47A
		[__DynamicallyInvokable]
		public InvalidProgramException(string message) : base(message)
		{
			base.SetErrorCode(-2146233030);
		}

		// Token: 0x06000FB7 RID: 4023 RVA: 0x0003028E File Offset: 0x0002E48E
		[__DynamicallyInvokable]
		public InvalidProgramException(string message, Exception inner) : base(message, inner)
		{
			base.SetErrorCode(-2146233030);
		}

		// Token: 0x06000FB8 RID: 4024 RVA: 0x000302A3 File Offset: 0x0002E4A3
		internal InvalidProgramException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
