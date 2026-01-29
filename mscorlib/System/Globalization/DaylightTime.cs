using System;
using System.Runtime.InteropServices;

namespace System.Globalization
{
	// Token: 0x02000387 RID: 903
	[ComVisible(true)]
	[Serializable]
	public class DaylightTime
	{
		// Token: 0x06002E18 RID: 11800 RVA: 0x000B0EC0 File Offset: 0x000AF0C0
		private DaylightTime()
		{
		}

		// Token: 0x06002E19 RID: 11801 RVA: 0x000B0EC8 File Offset: 0x000AF0C8
		public DaylightTime(DateTime start, DateTime end, TimeSpan delta)
		{
			this.m_start = start;
			this.m_end = end;
			this.m_delta = delta;
		}

		// Token: 0x1700064A RID: 1610
		// (get) Token: 0x06002E1A RID: 11802 RVA: 0x000B0EE5 File Offset: 0x000AF0E5
		public DateTime Start
		{
			get
			{
				return this.m_start;
			}
		}

		// Token: 0x1700064B RID: 1611
		// (get) Token: 0x06002E1B RID: 11803 RVA: 0x000B0EED File Offset: 0x000AF0ED
		public DateTime End
		{
			get
			{
				return this.m_end;
			}
		}

		// Token: 0x1700064C RID: 1612
		// (get) Token: 0x06002E1C RID: 11804 RVA: 0x000B0EF5 File Offset: 0x000AF0F5
		public TimeSpan Delta
		{
			get
			{
				return this.m_delta;
			}
		}

		// Token: 0x0400134A RID: 4938
		internal DateTime m_start;

		// Token: 0x0400134B RID: 4939
		internal DateTime m_end;

		// Token: 0x0400134C RID: 4940
		internal TimeSpan m_delta;
	}
}
