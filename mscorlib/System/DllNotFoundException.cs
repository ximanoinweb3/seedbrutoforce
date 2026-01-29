using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System
{
	// Token: 0x020000DC RID: 220
	[ComVisible(true)]
	[__DynamicallyInvokable]
	[Serializable]
	public class DllNotFoundException : TypeLoadException
	{
		// Token: 0x06000E2B RID: 3627 RVA: 0x0002BC77 File Offset: 0x00029E77
		[__DynamicallyInvokable]
		public DllNotFoundException() : base(Environment.GetResourceString("Arg_DllNotFoundException"))
		{
			base.SetErrorCode(-2146233052);
		}

		// Token: 0x06000E2C RID: 3628 RVA: 0x0002BC94 File Offset: 0x00029E94
		[__DynamicallyInvokable]
		public DllNotFoundException(string message) : base(message)
		{
			base.SetErrorCode(-2146233052);
		}

		// Token: 0x06000E2D RID: 3629 RVA: 0x0002BCA8 File Offset: 0x00029EA8
		[__DynamicallyInvokable]
		public DllNotFoundException(string message, Exception inner) : base(message, inner)
		{
			base.SetErrorCode(-2146233052);
		}

		// Token: 0x06000E2E RID: 3630 RVA: 0x0002BCBD File Offset: 0x00029EBD
		protected DllNotFoundException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
