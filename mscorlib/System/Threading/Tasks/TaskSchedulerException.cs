using System;
using System.Runtime.Serialization;

namespace System.Threading.Tasks
{
	// Token: 0x02000547 RID: 1351
	[__DynamicallyInvokable]
	[Serializable]
	public class TaskSchedulerException : Exception
	{
		// Token: 0x06004069 RID: 16489 RVA: 0x000F0292 File Offset: 0x000EE492
		[__DynamicallyInvokable]
		public TaskSchedulerException() : base(Environment.GetResourceString("TaskSchedulerException_ctor_DefaultMessage"))
		{
		}

		// Token: 0x0600406A RID: 16490 RVA: 0x000F02A4 File Offset: 0x000EE4A4
		[__DynamicallyInvokable]
		public TaskSchedulerException(string message) : base(message)
		{
		}

		// Token: 0x0600406B RID: 16491 RVA: 0x000F02AD File Offset: 0x000EE4AD
		[__DynamicallyInvokable]
		public TaskSchedulerException(Exception innerException) : base(Environment.GetResourceString("TaskSchedulerException_ctor_DefaultMessage"), innerException)
		{
		}

		// Token: 0x0600406C RID: 16492 RVA: 0x000F02C0 File Offset: 0x000EE4C0
		[__DynamicallyInvokable]
		public TaskSchedulerException(string message, Exception innerException) : base(message, innerException)
		{
		}

		// Token: 0x0600406D RID: 16493 RVA: 0x000F02CA File Offset: 0x000EE4CA
		protected TaskSchedulerException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
