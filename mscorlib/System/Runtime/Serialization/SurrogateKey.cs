using System;

namespace System.Runtime.Serialization
{
	// Token: 0x0200072D RID: 1837
	[Serializable]
	internal class SurrogateKey
	{
		// Token: 0x060051C8 RID: 20936 RVA: 0x0011EFD9 File Offset: 0x0011D1D9
		internal SurrogateKey(Type type, StreamingContext context)
		{
			this.m_type = type;
			this.m_context = context;
		}

		// Token: 0x060051C9 RID: 20937 RVA: 0x0011EFEF File Offset: 0x0011D1EF
		public override int GetHashCode()
		{
			return this.m_type.GetHashCode();
		}

		// Token: 0x0400240C RID: 9228
		internal Type m_type;

		// Token: 0x0400240D RID: 9229
		internal StreamingContext m_context;
	}
}
