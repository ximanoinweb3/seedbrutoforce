using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System.Runtime.Remoting
{
	// Token: 0x0200079A RID: 1946
	[ComVisible(true)]
	[Serializable]
	public class RemotingException : SystemException
	{
		// Token: 0x060054EA RID: 21738 RVA: 0x0012CAB9 File Offset: 0x0012ACB9
		public RemotingException() : base(RemotingException._nullMessage)
		{
			base.SetErrorCode(-2146233077);
		}

		// Token: 0x060054EB RID: 21739 RVA: 0x0012CAD1 File Offset: 0x0012ACD1
		public RemotingException(string message) : base(message)
		{
			base.SetErrorCode(-2146233077);
		}

		// Token: 0x060054EC RID: 21740 RVA: 0x0012CAE5 File Offset: 0x0012ACE5
		public RemotingException(string message, Exception InnerException) : base(message, InnerException)
		{
			base.SetErrorCode(-2146233077);
		}

		// Token: 0x060054ED RID: 21741 RVA: 0x0012CAFA File Offset: 0x0012ACFA
		protected RemotingException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}

		// Token: 0x040026D3 RID: 9939
		private static string _nullMessage = Environment.GetResourceString("Remoting_Default");
	}
}
