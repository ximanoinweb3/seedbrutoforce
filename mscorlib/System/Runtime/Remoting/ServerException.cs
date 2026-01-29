using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System.Runtime.Remoting
{
	// Token: 0x0200079B RID: 1947
	[ComVisible(true)]
	[Serializable]
	public class ServerException : SystemException
	{
		// Token: 0x060054EF RID: 21743 RVA: 0x0012CB15 File Offset: 0x0012AD15
		public ServerException() : base(ServerException._nullMessage)
		{
			base.SetErrorCode(-2146233074);
		}

		// Token: 0x060054F0 RID: 21744 RVA: 0x0012CB2D File Offset: 0x0012AD2D
		public ServerException(string message) : base(message)
		{
			base.SetErrorCode(-2146233074);
		}

		// Token: 0x060054F1 RID: 21745 RVA: 0x0012CB41 File Offset: 0x0012AD41
		public ServerException(string message, Exception InnerException) : base(message, InnerException)
		{
			base.SetErrorCode(-2146233074);
		}

		// Token: 0x060054F2 RID: 21746 RVA: 0x0012CB56 File Offset: 0x0012AD56
		internal ServerException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}

		// Token: 0x040026D4 RID: 9940
		private static string _nullMessage = Environment.GetResourceString("Remoting_Default");
	}
}
