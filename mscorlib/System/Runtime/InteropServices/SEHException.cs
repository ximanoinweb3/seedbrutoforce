using System;
using System.Runtime.Serialization;

namespace System.Runtime.InteropServices
{
	// Token: 0x02000928 RID: 2344
	[ComVisible(true)]
	[__DynamicallyInvokable]
	[Serializable]
	public class SEHException : ExternalException
	{
		// Token: 0x06006095 RID: 24725 RVA: 0x00149BAC File Offset: 0x00147DAC
		[__DynamicallyInvokable]
		public SEHException()
		{
			base.SetErrorCode(-2147467259);
		}

		// Token: 0x06006096 RID: 24726 RVA: 0x00149BBF File Offset: 0x00147DBF
		[__DynamicallyInvokable]
		public SEHException(string message) : base(message)
		{
			base.SetErrorCode(-2147467259);
		}

		// Token: 0x06006097 RID: 24727 RVA: 0x00149BD3 File Offset: 0x00147DD3
		[__DynamicallyInvokable]
		public SEHException(string message, Exception inner) : base(message, inner)
		{
			base.SetErrorCode(-2147467259);
		}

		// Token: 0x06006098 RID: 24728 RVA: 0x00149BE8 File Offset: 0x00147DE8
		protected SEHException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}

		// Token: 0x06006099 RID: 24729 RVA: 0x00149BF2 File Offset: 0x00147DF2
		[__DynamicallyInvokable]
		public virtual bool CanResume()
		{
			return false;
		}
	}
}
