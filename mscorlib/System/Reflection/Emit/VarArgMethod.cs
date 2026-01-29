using System;

namespace System.Reflection.Emit
{
	// Token: 0x0200060A RID: 1546
	internal sealed class VarArgMethod
	{
		// Token: 0x06004907 RID: 18695 RVA: 0x00107C55 File Offset: 0x00105E55
		internal VarArgMethod(DynamicMethod dm, SignatureHelper signature)
		{
			this.m_dynamicMethod = dm;
			this.m_signature = signature;
		}

		// Token: 0x06004908 RID: 18696 RVA: 0x00107C6B File Offset: 0x00105E6B
		internal VarArgMethod(RuntimeMethodInfo method, SignatureHelper signature)
		{
			this.m_method = method;
			this.m_signature = signature;
		}

		// Token: 0x04001DDF RID: 7647
		internal RuntimeMethodInfo m_method;

		// Token: 0x04001DE0 RID: 7648
		internal DynamicMethod m_dynamicMethod;

		// Token: 0x04001DE1 RID: 7649
		internal SignatureHelper m_signature;
	}
}
