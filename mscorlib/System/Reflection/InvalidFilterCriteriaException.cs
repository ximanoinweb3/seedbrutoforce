using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System.Reflection
{
	// Token: 0x020005C2 RID: 1474
	[ComVisible(true)]
	[Serializable]
	public class InvalidFilterCriteriaException : ApplicationException
	{
		// Token: 0x06004538 RID: 17720 RVA: 0x000FDBD5 File Offset: 0x000FBDD5
		public InvalidFilterCriteriaException() : base(Environment.GetResourceString("Arg_InvalidFilterCriteriaException"))
		{
			base.SetErrorCode(-2146232831);
		}

		// Token: 0x06004539 RID: 17721 RVA: 0x000FDBF2 File Offset: 0x000FBDF2
		public InvalidFilterCriteriaException(string message) : base(message)
		{
			base.SetErrorCode(-2146232831);
		}

		// Token: 0x0600453A RID: 17722 RVA: 0x000FDC06 File Offset: 0x000FBE06
		public InvalidFilterCriteriaException(string message, Exception inner) : base(message, inner)
		{
			base.SetErrorCode(-2146232831);
		}

		// Token: 0x0600453B RID: 17723 RVA: 0x000FDC1B File Offset: 0x000FBE1B
		protected InvalidFilterCriteriaException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
