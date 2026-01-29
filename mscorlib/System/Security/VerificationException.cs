using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System.Security
{
	// Token: 0x020001F6 RID: 502
	[ComVisible(true)]
	[__DynamicallyInvokable]
	[Serializable]
	public class VerificationException : SystemException
	{
		// Token: 0x06001E3A RID: 7738 RVA: 0x00069AD6 File Offset: 0x00067CD6
		[__DynamicallyInvokable]
		public VerificationException() : base(Environment.GetResourceString("Verification_Exception"))
		{
			base.SetErrorCode(-2146233075);
		}

		// Token: 0x06001E3B RID: 7739 RVA: 0x00069AF3 File Offset: 0x00067CF3
		[__DynamicallyInvokable]
		public VerificationException(string message) : base(message)
		{
			base.SetErrorCode(-2146233075);
		}

		// Token: 0x06001E3C RID: 7740 RVA: 0x00069B07 File Offset: 0x00067D07
		[__DynamicallyInvokable]
		public VerificationException(string message, Exception innerException) : base(message, innerException)
		{
			base.SetErrorCode(-2146233075);
		}

		// Token: 0x06001E3D RID: 7741 RVA: 0x00069B1C File Offset: 0x00067D1C
		protected VerificationException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
