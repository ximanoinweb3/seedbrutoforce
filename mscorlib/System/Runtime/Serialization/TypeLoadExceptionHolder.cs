using System;

namespace System.Runtime.Serialization
{
	// Token: 0x02000725 RID: 1829
	internal class TypeLoadExceptionHolder
	{
		// Token: 0x060051A2 RID: 20898 RVA: 0x0011E4FB File Offset: 0x0011C6FB
		internal TypeLoadExceptionHolder(string typeName)
		{
			this.m_typeName = typeName;
		}

		// Token: 0x17000D99 RID: 3481
		// (get) Token: 0x060051A3 RID: 20899 RVA: 0x0011E50A File Offset: 0x0011C70A
		internal string TypeName
		{
			get
			{
				return this.m_typeName;
			}
		}

		// Token: 0x040023F9 RID: 9209
		private string m_typeName;
	}
}
