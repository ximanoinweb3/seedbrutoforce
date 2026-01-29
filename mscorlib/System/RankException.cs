using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System
{
	// Token: 0x02000127 RID: 295
	[ComVisible(true)]
	[__DynamicallyInvokable]
	[Serializable]
	public class RankException : SystemException
	{
		// Token: 0x06001100 RID: 4352 RVA: 0x00033275 File Offset: 0x00031475
		[__DynamicallyInvokable]
		public RankException() : base(Environment.GetResourceString("Arg_RankException"))
		{
			base.SetErrorCode(-2146233065);
		}

		// Token: 0x06001101 RID: 4353 RVA: 0x00033292 File Offset: 0x00031492
		[__DynamicallyInvokable]
		public RankException(string message) : base(message)
		{
			base.SetErrorCode(-2146233065);
		}

		// Token: 0x06001102 RID: 4354 RVA: 0x000332A6 File Offset: 0x000314A6
		[__DynamicallyInvokable]
		public RankException(string message, Exception innerException) : base(message, innerException)
		{
			base.SetErrorCode(-2146233065);
		}

		// Token: 0x06001103 RID: 4355 RVA: 0x000332BB File Offset: 0x000314BB
		protected RankException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
