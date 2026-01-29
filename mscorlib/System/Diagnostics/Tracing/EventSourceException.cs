using System;
using System.Runtime.Serialization;

namespace System.Diagnostics.Tracing
{
	// Token: 0x02000406 RID: 1030
	[__DynamicallyInvokable]
	[Serializable]
	public class EventSourceException : Exception
	{
		// Token: 0x06003464 RID: 13412 RVA: 0x000CC6E0 File Offset: 0x000CA8E0
		[__DynamicallyInvokable]
		public EventSourceException() : base(Environment.GetResourceString("EventSource_ListenerWriteFailure"))
		{
		}

		// Token: 0x06003465 RID: 13413 RVA: 0x000CC6F2 File Offset: 0x000CA8F2
		[__DynamicallyInvokable]
		public EventSourceException(string message) : base(message)
		{
		}

		// Token: 0x06003466 RID: 13414 RVA: 0x000CC6FB File Offset: 0x000CA8FB
		[__DynamicallyInvokable]
		public EventSourceException(string message, Exception innerException) : base(message, innerException)
		{
		}

		// Token: 0x06003467 RID: 13415 RVA: 0x000CC705 File Offset: 0x000CA905
		protected EventSourceException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}

		// Token: 0x06003468 RID: 13416 RVA: 0x000CC70F File Offset: 0x000CA90F
		internal EventSourceException(Exception innerException) : base(Environment.GetResourceString("EventSource_ListenerWriteFailure"), innerException)
		{
		}
	}
}
