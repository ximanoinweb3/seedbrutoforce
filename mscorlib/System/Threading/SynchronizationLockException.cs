using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System.Threading
{
	// Token: 0x020004E5 RID: 1253
	[ComVisible(true)]
	[__DynamicallyInvokable]
	[Serializable]
	public class SynchronizationLockException : SystemException
	{
		// Token: 0x06003BEB RID: 15339 RVA: 0x000E1682 File Offset: 0x000DF882
		[__DynamicallyInvokable]
		public SynchronizationLockException() : base(Environment.GetResourceString("Arg_SynchronizationLockException"))
		{
			base.SetErrorCode(-2146233064);
		}

		// Token: 0x06003BEC RID: 15340 RVA: 0x000E169F File Offset: 0x000DF89F
		[__DynamicallyInvokable]
		public SynchronizationLockException(string message) : base(message)
		{
			base.SetErrorCode(-2146233064);
		}

		// Token: 0x06003BED RID: 15341 RVA: 0x000E16B3 File Offset: 0x000DF8B3
		[__DynamicallyInvokable]
		public SynchronizationLockException(string message, Exception innerException) : base(message, innerException)
		{
			base.SetErrorCode(-2146233064);
		}

		// Token: 0x06003BEE RID: 15342 RVA: 0x000E16C8 File Offset: 0x000DF8C8
		protected SynchronizationLockException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
