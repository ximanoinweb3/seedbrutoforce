using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System.Runtime.Remoting
{
	// Token: 0x0200079C RID: 1948
	[ComVisible(true)]
	[Serializable]
	public class RemotingTimeoutException : RemotingException
	{
		// Token: 0x060054F4 RID: 21748 RVA: 0x0012CB71 File Offset: 0x0012AD71
		public RemotingTimeoutException() : base(RemotingTimeoutException._nullMessage)
		{
		}

		// Token: 0x060054F5 RID: 21749 RVA: 0x0012CB7E File Offset: 0x0012AD7E
		public RemotingTimeoutException(string message) : base(message)
		{
			base.SetErrorCode(-2146233077);
		}

		// Token: 0x060054F6 RID: 21750 RVA: 0x0012CB92 File Offset: 0x0012AD92
		public RemotingTimeoutException(string message, Exception InnerException) : base(message, InnerException)
		{
			base.SetErrorCode(-2146233077);
		}

		// Token: 0x060054F7 RID: 21751 RVA: 0x0012CBA7 File Offset: 0x0012ADA7
		internal RemotingTimeoutException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}

		// Token: 0x040026D5 RID: 9941
		private static string _nullMessage = Environment.GetResourceString("Remoting_Default");
	}
}
