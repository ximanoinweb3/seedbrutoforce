using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System.Reflection
{
	// Token: 0x020005F5 RID: 1525
	[ComVisible(true)]
	[__DynamicallyInvokable]
	[Serializable]
	public sealed class TargetInvocationException : ApplicationException
	{
		// Token: 0x0600478E RID: 18318 RVA: 0x00102EA1 File Offset: 0x001010A1
		private TargetInvocationException() : base(Environment.GetResourceString("Arg_TargetInvocationException"))
		{
			base.SetErrorCode(-2146232828);
		}

		// Token: 0x0600478F RID: 18319 RVA: 0x00102EBE File Offset: 0x001010BE
		private TargetInvocationException(string message) : base(message)
		{
			base.SetErrorCode(-2146232828);
		}

		// Token: 0x06004790 RID: 18320 RVA: 0x00102ED2 File Offset: 0x001010D2
		[__DynamicallyInvokable]
		public TargetInvocationException(Exception inner) : base(Environment.GetResourceString("Arg_TargetInvocationException"), inner)
		{
			base.SetErrorCode(-2146232828);
		}

		// Token: 0x06004791 RID: 18321 RVA: 0x00102EF0 File Offset: 0x001010F0
		[__DynamicallyInvokable]
		public TargetInvocationException(string message, Exception inner) : base(message, inner)
		{
			base.SetErrorCode(-2146232828);
		}

		// Token: 0x06004792 RID: 18322 RVA: 0x00102F05 File Offset: 0x00101105
		internal TargetInvocationException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
