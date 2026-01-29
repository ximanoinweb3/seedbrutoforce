using System;

namespace System.Globalization
{
	// Token: 0x02000388 RID: 904
	internal struct DaylightTimeStruct
	{
		// Token: 0x06002E1D RID: 11805 RVA: 0x000B0EFD File Offset: 0x000AF0FD
		public DaylightTimeStruct(DateTime start, DateTime end, TimeSpan delta)
		{
			this.Start = start;
			this.End = end;
			this.Delta = delta;
		}

		// Token: 0x1700064D RID: 1613
		// (get) Token: 0x06002E1E RID: 11806 RVA: 0x000B0F14 File Offset: 0x000AF114
		public DateTime Start { get; }

		// Token: 0x1700064E RID: 1614
		// (get) Token: 0x06002E1F RID: 11807 RVA: 0x000B0F1C File Offset: 0x000AF11C
		public DateTime End { get; }

		// Token: 0x1700064F RID: 1615
		// (get) Token: 0x06002E20 RID: 11808 RVA: 0x000B0F24 File Offset: 0x000AF124
		public TimeSpan Delta { get; }
	}
}
