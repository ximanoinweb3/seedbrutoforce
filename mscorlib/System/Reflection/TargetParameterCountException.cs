using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System.Reflection
{
	// Token: 0x020005F6 RID: 1526
	[ComVisible(true)]
	[__DynamicallyInvokable]
	[Serializable]
	public sealed class TargetParameterCountException : ApplicationException
	{
		// Token: 0x06004793 RID: 18323 RVA: 0x00102F0F File Offset: 0x0010110F
		[__DynamicallyInvokable]
		public TargetParameterCountException() : base(Environment.GetResourceString("Arg_TargetParameterCountException"))
		{
			base.SetErrorCode(-2147352562);
		}

		// Token: 0x06004794 RID: 18324 RVA: 0x00102F2C File Offset: 0x0010112C
		[__DynamicallyInvokable]
		public TargetParameterCountException(string message) : base(message)
		{
			base.SetErrorCode(-2147352562);
		}

		// Token: 0x06004795 RID: 18325 RVA: 0x00102F40 File Offset: 0x00101140
		[__DynamicallyInvokable]
		public TargetParameterCountException(string message, Exception inner) : base(message, inner)
		{
			base.SetErrorCode(-2147352562);
		}

		// Token: 0x06004796 RID: 18326 RVA: 0x00102F55 File Offset: 0x00101155
		internal TargetParameterCountException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
