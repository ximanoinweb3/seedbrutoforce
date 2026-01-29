using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System.Threading
{
	// Token: 0x020004B7 RID: 1207
	[ComVisible(false)]
	[__DynamicallyInvokable]
	[Serializable]
	public class AbandonedMutexException : SystemException
	{
		// Token: 0x06003A45 RID: 14917 RVA: 0x000DD897 File Offset: 0x000DBA97
		[__DynamicallyInvokable]
		public AbandonedMutexException() : base(Environment.GetResourceString("Threading.AbandonedMutexException"))
		{
			base.SetErrorCode(-2146233043);
		}

		// Token: 0x06003A46 RID: 14918 RVA: 0x000DD8BB File Offset: 0x000DBABB
		[__DynamicallyInvokable]
		public AbandonedMutexException(string message) : base(message)
		{
			base.SetErrorCode(-2146233043);
		}

		// Token: 0x06003A47 RID: 14919 RVA: 0x000DD8D6 File Offset: 0x000DBAD6
		[__DynamicallyInvokable]
		public AbandonedMutexException(string message, Exception inner) : base(message, inner)
		{
			base.SetErrorCode(-2146233043);
		}

		// Token: 0x06003A48 RID: 14920 RVA: 0x000DD8F2 File Offset: 0x000DBAF2
		[__DynamicallyInvokable]
		public AbandonedMutexException(int location, WaitHandle handle) : base(Environment.GetResourceString("Threading.AbandonedMutexException"))
		{
			base.SetErrorCode(-2146233043);
			this.SetupException(location, handle);
		}

		// Token: 0x06003A49 RID: 14921 RVA: 0x000DD91E File Offset: 0x000DBB1E
		[__DynamicallyInvokable]
		public AbandonedMutexException(string message, int location, WaitHandle handle) : base(message)
		{
			base.SetErrorCode(-2146233043);
			this.SetupException(location, handle);
		}

		// Token: 0x06003A4A RID: 14922 RVA: 0x000DD941 File Offset: 0x000DBB41
		[__DynamicallyInvokable]
		public AbandonedMutexException(string message, Exception inner, int location, WaitHandle handle) : base(message, inner)
		{
			base.SetErrorCode(-2146233043);
			this.SetupException(location, handle);
		}

		// Token: 0x06003A4B RID: 14923 RVA: 0x000DD966 File Offset: 0x000DBB66
		private void SetupException(int location, WaitHandle handle)
		{
			this.m_MutexIndex = location;
			if (handle != null)
			{
				this.m_Mutex = (handle as Mutex);
			}
		}

		// Token: 0x06003A4C RID: 14924 RVA: 0x000DD97E File Offset: 0x000DBB7E
		protected AbandonedMutexException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}

		// Token: 0x170008E8 RID: 2280
		// (get) Token: 0x06003A4D RID: 14925 RVA: 0x000DD98F File Offset: 0x000DBB8F
		[__DynamicallyInvokable]
		public Mutex Mutex
		{
			[__DynamicallyInvokable]
			get
			{
				return this.m_Mutex;
			}
		}

		// Token: 0x170008E9 RID: 2281
		// (get) Token: 0x06003A4E RID: 14926 RVA: 0x000DD997 File Offset: 0x000DBB97
		[__DynamicallyInvokable]
		public int MutexIndex
		{
			[__DynamicallyInvokable]
			get
			{
				return this.m_MutexIndex;
			}
		}

		// Token: 0x040018A9 RID: 6313
		private int m_MutexIndex = -1;

		// Token: 0x040018AA RID: 6314
		private Mutex m_Mutex;
	}
}
