using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System
{
	// Token: 0x0200010D RID: 269
	[ComVisible(true)]
	[__DynamicallyInvokable]
	[Serializable]
	public class MethodAccessException : MemberAccessException
	{
		// Token: 0x06001052 RID: 4178 RVA: 0x00031071 File Offset: 0x0002F271
		[__DynamicallyInvokable]
		public MethodAccessException() : base(Environment.GetResourceString("Arg_MethodAccessException"))
		{
			base.SetErrorCode(-2146233072);
		}

		// Token: 0x06001053 RID: 4179 RVA: 0x0003108E File Offset: 0x0002F28E
		[__DynamicallyInvokable]
		public MethodAccessException(string message) : base(message)
		{
			base.SetErrorCode(-2146233072);
		}

		// Token: 0x06001054 RID: 4180 RVA: 0x000310A2 File Offset: 0x0002F2A2
		[__DynamicallyInvokable]
		public MethodAccessException(string message, Exception inner) : base(message, inner)
		{
			base.SetErrorCode(-2146233072);
		}

		// Token: 0x06001055 RID: 4181 RVA: 0x000310B7 File Offset: 0x0002F2B7
		protected MethodAccessException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
