using System;
using System.Collections.Generic;

namespace System.Runtime.Serialization
{
	// Token: 0x02000726 RID: 1830
	public sealed class SafeSerializationEventArgs : EventArgs
	{
		// Token: 0x060051A4 RID: 20900 RVA: 0x0011E512 File Offset: 0x0011C712
		internal SafeSerializationEventArgs(StreamingContext streamingContext)
		{
			this.m_streamingContext = streamingContext;
		}

		// Token: 0x060051A5 RID: 20901 RVA: 0x0011E52C File Offset: 0x0011C72C
		public void AddSerializedState(ISafeSerializationData serializedState)
		{
			if (serializedState == null)
			{
				throw new ArgumentNullException("serializedState");
			}
			if (!serializedState.GetType().IsSerializable)
			{
				throw new ArgumentException(Environment.GetResourceString("Serialization_NonSerType", new object[]
				{
					serializedState.GetType(),
					serializedState.GetType().Assembly.FullName
				}));
			}
			this.m_serializedStates.Add(serializedState);
		}

		// Token: 0x17000D9A RID: 3482
		// (get) Token: 0x060051A6 RID: 20902 RVA: 0x0011E592 File Offset: 0x0011C792
		internal IList<object> SerializedStates
		{
			get
			{
				return this.m_serializedStates;
			}
		}

		// Token: 0x17000D9B RID: 3483
		// (get) Token: 0x060051A7 RID: 20903 RVA: 0x0011E59A File Offset: 0x0011C79A
		public StreamingContext StreamingContext
		{
			get
			{
				return this.m_streamingContext;
			}
		}

		// Token: 0x040023FA RID: 9210
		private StreamingContext m_streamingContext;

		// Token: 0x040023FB RID: 9211
		private List<object> m_serializedStates = new List<object>();
	}
}
