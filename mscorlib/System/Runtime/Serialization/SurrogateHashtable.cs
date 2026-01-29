using System;
using System.Collections;

namespace System.Runtime.Serialization
{
	// Token: 0x0200072E RID: 1838
	internal class SurrogateHashtable : Hashtable
	{
		// Token: 0x060051CA RID: 20938 RVA: 0x0011EFFC File Offset: 0x0011D1FC
		internal SurrogateHashtable(int size) : base(size)
		{
		}

		// Token: 0x060051CB RID: 20939 RVA: 0x0011F008 File Offset: 0x0011D208
		protected override bool KeyEquals(object key, object item)
		{
			SurrogateKey surrogateKey = (SurrogateKey)item;
			SurrogateKey surrogateKey2 = (SurrogateKey)key;
			return surrogateKey2.m_type == surrogateKey.m_type && (surrogateKey2.m_context.m_state & surrogateKey.m_context.m_state) == surrogateKey.m_context.m_state && surrogateKey2.m_context.Context == surrogateKey.m_context.Context;
		}
	}
}
