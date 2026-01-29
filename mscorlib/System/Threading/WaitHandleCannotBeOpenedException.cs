using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System.Threading
{
	// Token: 0x02000508 RID: 1288
	[ComVisible(false)]
	[__DynamicallyInvokable]
	[Serializable]
	public class WaitHandleCannotBeOpenedException : ApplicationException
	{
		// Token: 0x06003D7F RID: 15743 RVA: 0x000E4809 File Offset: 0x000E2A09
		[__DynamicallyInvokable]
		public WaitHandleCannotBeOpenedException() : base(Environment.GetResourceString("Threading.WaitHandleCannotBeOpenedException"))
		{
			base.SetErrorCode(-2146233044);
		}

		// Token: 0x06003D80 RID: 15744 RVA: 0x000E4826 File Offset: 0x000E2A26
		[__DynamicallyInvokable]
		public WaitHandleCannotBeOpenedException(string message) : base(message)
		{
			base.SetErrorCode(-2146233044);
		}

		// Token: 0x06003D81 RID: 15745 RVA: 0x000E483A File Offset: 0x000E2A3A
		[__DynamicallyInvokable]
		public WaitHandleCannotBeOpenedException(string message, Exception innerException) : base(message, innerException)
		{
			base.SetErrorCode(-2146233044);
		}

		// Token: 0x06003D82 RID: 15746 RVA: 0x000E484F File Offset: 0x000E2A4F
		protected WaitHandleCannotBeOpenedException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
