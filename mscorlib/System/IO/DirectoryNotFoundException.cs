using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System.IO
{
	// Token: 0x0200017D RID: 381
	[ComVisible(true)]
	[__DynamicallyInvokable]
	[Serializable]
	public class DirectoryNotFoundException : IOException
	{
		// Token: 0x06001780 RID: 6016 RVA: 0x0004B63F File Offset: 0x0004983F
		[__DynamicallyInvokable]
		public DirectoryNotFoundException() : base(Environment.GetResourceString("Arg_DirectoryNotFoundException"))
		{
			base.SetErrorCode(-2147024893);
		}

		// Token: 0x06001781 RID: 6017 RVA: 0x0004B65C File Offset: 0x0004985C
		[__DynamicallyInvokable]
		public DirectoryNotFoundException(string message) : base(message)
		{
			base.SetErrorCode(-2147024893);
		}

		// Token: 0x06001782 RID: 6018 RVA: 0x0004B670 File Offset: 0x00049870
		[__DynamicallyInvokable]
		public DirectoryNotFoundException(string message, Exception innerException) : base(message, innerException)
		{
			base.SetErrorCode(-2147024893);
		}

		// Token: 0x06001783 RID: 6019 RVA: 0x0004B685 File Offset: 0x00049885
		protected DirectoryNotFoundException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
