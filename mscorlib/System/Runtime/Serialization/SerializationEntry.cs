using System;
using System.Runtime.InteropServices;

namespace System.Runtime.Serialization
{
	// Token: 0x02000715 RID: 1813
	[ComVisible(true)]
	public struct SerializationEntry
	{
		// Token: 0x17000D70 RID: 3440
		// (get) Token: 0x060050FA RID: 20730 RVA: 0x0011BFE2 File Offset: 0x0011A1E2
		public object Value
		{
			get
			{
				return this.m_value;
			}
		}

		// Token: 0x17000D71 RID: 3441
		// (get) Token: 0x060050FB RID: 20731 RVA: 0x0011BFEA File Offset: 0x0011A1EA
		public string Name
		{
			get
			{
				return this.m_name;
			}
		}

		// Token: 0x17000D72 RID: 3442
		// (get) Token: 0x060050FC RID: 20732 RVA: 0x0011BFF2 File Offset: 0x0011A1F2
		public Type ObjectType
		{
			get
			{
				return this.m_type;
			}
		}

		// Token: 0x060050FD RID: 20733 RVA: 0x0011BFFA File Offset: 0x0011A1FA
		internal SerializationEntry(string entryName, object entryValue, Type entryType)
		{
			this.m_value = entryValue;
			this.m_name = entryName;
			this.m_type = entryType;
		}

		// Token: 0x0400239D RID: 9117
		private Type m_type;

		// Token: 0x0400239E RID: 9118
		private object m_value;

		// Token: 0x0400239F RID: 9119
		private string m_name;
	}
}
