using System;

namespace System.Reflection.Emit
{
	// Token: 0x02000609 RID: 1545
	internal sealed class GenericFieldInfo
	{
		// Token: 0x06004906 RID: 18694 RVA: 0x00107C3F File Offset: 0x00105E3F
		internal GenericFieldInfo(RuntimeFieldHandle fieldHandle, RuntimeTypeHandle context)
		{
			this.m_fieldHandle = fieldHandle;
			this.m_context = context;
		}

		// Token: 0x04001DDD RID: 7645
		internal RuntimeFieldHandle m_fieldHandle;

		// Token: 0x04001DDE RID: 7646
		internal RuntimeTypeHandle m_context;
	}
}
