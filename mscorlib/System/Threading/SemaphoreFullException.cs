using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System.Threading
{
	// Token: 0x020004E4 RID: 1252
	[ComVisible(false)]
	[TypeForwardedFrom("System, Version=2.0.0.0, Culture=Neutral, PublicKeyToken=b77a5c561934e089")]
	[__DynamicallyInvokable]
	[Serializable]
	public class SemaphoreFullException : SystemException
	{
		// Token: 0x06003BE7 RID: 15335 RVA: 0x000E1653 File Offset: 0x000DF853
		[__DynamicallyInvokable]
		public SemaphoreFullException() : base(Environment.GetResourceString("Threading_SemaphoreFullException"))
		{
		}

		// Token: 0x06003BE8 RID: 15336 RVA: 0x000E1665 File Offset: 0x000DF865
		[__DynamicallyInvokable]
		public SemaphoreFullException(string message) : base(message)
		{
		}

		// Token: 0x06003BE9 RID: 15337 RVA: 0x000E166E File Offset: 0x000DF86E
		[__DynamicallyInvokable]
		public SemaphoreFullException(string message, Exception innerException) : base(message, innerException)
		{
		}

		// Token: 0x06003BEA RID: 15338 RVA: 0x000E1678 File Offset: 0x000DF878
		protected SemaphoreFullException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
