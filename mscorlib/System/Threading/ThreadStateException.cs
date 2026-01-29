using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System.Threading
{
	// Token: 0x020004FD RID: 1277
	[ComVisible(true)]
	[Serializable]
	public class ThreadStateException : SystemException
	{
		// Token: 0x06003D00 RID: 15616 RVA: 0x000E3168 File Offset: 0x000E1368
		public ThreadStateException() : base(Environment.GetResourceString("Arg_ThreadStateException"))
		{
			base.SetErrorCode(-2146233056);
		}

		// Token: 0x06003D01 RID: 15617 RVA: 0x000E3185 File Offset: 0x000E1385
		public ThreadStateException(string message) : base(message)
		{
			base.SetErrorCode(-2146233056);
		}

		// Token: 0x06003D02 RID: 15618 RVA: 0x000E3199 File Offset: 0x000E1399
		public ThreadStateException(string message, Exception innerException) : base(message, innerException)
		{
			base.SetErrorCode(-2146233056);
		}

		// Token: 0x06003D03 RID: 15619 RVA: 0x000E31AE File Offset: 0x000E13AE
		protected ThreadStateException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
