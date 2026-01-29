using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System
{
	// Token: 0x020000E4 RID: 228
	[ComVisible(true)]
	[__DynamicallyInvokable]
	[Serializable]
	public class FormatException : SystemException
	{
		// Token: 0x06000E82 RID: 3714 RVA: 0x0002CCAB File Offset: 0x0002AEAB
		[__DynamicallyInvokable]
		public FormatException() : base(Environment.GetResourceString("Arg_FormatException"))
		{
			base.SetErrorCode(-2146233033);
		}

		// Token: 0x06000E83 RID: 3715 RVA: 0x0002CCC8 File Offset: 0x0002AEC8
		[__DynamicallyInvokable]
		public FormatException(string message) : base(message)
		{
			base.SetErrorCode(-2146233033);
		}

		// Token: 0x06000E84 RID: 3716 RVA: 0x0002CCDC File Offset: 0x0002AEDC
		[__DynamicallyInvokable]
		public FormatException(string message, Exception innerException) : base(message, innerException)
		{
			base.SetErrorCode(-2146233033);
		}

		// Token: 0x06000E85 RID: 3717 RVA: 0x0002CCF1 File Offset: 0x0002AEF1
		protected FormatException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
