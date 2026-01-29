using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System
{
	// Token: 0x020000A2 RID: 162
	[ComVisible(true)]
	[Serializable]
	public class AppDomainUnloadedException : SystemException
	{
		// Token: 0x06000963 RID: 2403 RVA: 0x0001E955 File Offset: 0x0001CB55
		public AppDomainUnloadedException() : base(Environment.GetResourceString("Arg_AppDomainUnloadedException"))
		{
			base.SetErrorCode(-2146234348);
		}

		// Token: 0x06000964 RID: 2404 RVA: 0x0001E972 File Offset: 0x0001CB72
		public AppDomainUnloadedException(string message) : base(message)
		{
			base.SetErrorCode(-2146234348);
		}

		// Token: 0x06000965 RID: 2405 RVA: 0x0001E986 File Offset: 0x0001CB86
		public AppDomainUnloadedException(string message, Exception innerException) : base(message, innerException)
		{
			base.SetErrorCode(-2146234348);
		}

		// Token: 0x06000966 RID: 2406 RVA: 0x0001E99B File Offset: 0x0001CB9B
		protected AppDomainUnloadedException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
