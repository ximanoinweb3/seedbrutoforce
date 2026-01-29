using System;
using System.Runtime.InteropServices;

namespace System.Runtime.Serialization
{
	// Token: 0x02000717 RID: 1815
	[ComVisible(true)]
	[__DynamicallyInvokable]
	[Serializable]
	public struct StreamingContext
	{
		// Token: 0x06005106 RID: 20742 RVA: 0x0011C1AA File Offset: 0x0011A3AA
		public StreamingContext(StreamingContextStates state)
		{
			this = new StreamingContext(state, null);
		}

		// Token: 0x06005107 RID: 20743 RVA: 0x0011C1B4 File Offset: 0x0011A3B4
		public StreamingContext(StreamingContextStates state, object additional)
		{
			this.m_state = state;
			this.m_additionalContext = additional;
		}

		// Token: 0x17000D78 RID: 3448
		// (get) Token: 0x06005108 RID: 20744 RVA: 0x0011C1C4 File Offset: 0x0011A3C4
		public object Context
		{
			get
			{
				return this.m_additionalContext;
			}
		}

		// Token: 0x06005109 RID: 20745 RVA: 0x0011C1CC File Offset: 0x0011A3CC
		[__DynamicallyInvokable]
		public override bool Equals(object obj)
		{
			return obj is StreamingContext && (((StreamingContext)obj).m_additionalContext == this.m_additionalContext && ((StreamingContext)obj).m_state == this.m_state);
		}

		// Token: 0x0600510A RID: 20746 RVA: 0x0011C201 File Offset: 0x0011A401
		[__DynamicallyInvokable]
		public override int GetHashCode()
		{
			return (int)this.m_state;
		}

		// Token: 0x17000D79 RID: 3449
		// (get) Token: 0x0600510B RID: 20747 RVA: 0x0011C209 File Offset: 0x0011A409
		public StreamingContextStates State
		{
			get
			{
				return this.m_state;
			}
		}

		// Token: 0x040023A6 RID: 9126
		internal object m_additionalContext;

		// Token: 0x040023A7 RID: 9127
		internal StreamingContextStates m_state;
	}
}
