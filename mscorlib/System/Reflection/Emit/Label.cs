using System;
using System.Runtime.InteropServices;

namespace System.Reflection.Emit
{
	// Token: 0x02000617 RID: 1559
	[ComVisible(true)]
	[Serializable]
	public struct Label
	{
		// Token: 0x060049DD RID: 18909 RVA: 0x0010B368 File Offset: 0x00109568
		internal Label(int label)
		{
			this.m_label = label;
		}

		// Token: 0x060049DE RID: 18910 RVA: 0x0010B371 File Offset: 0x00109571
		internal int GetLabelValue()
		{
			return this.m_label;
		}

		// Token: 0x060049DF RID: 18911 RVA: 0x0010B379 File Offset: 0x00109579
		public override int GetHashCode()
		{
			return this.m_label;
		}

		// Token: 0x060049E0 RID: 18912 RVA: 0x0010B381 File Offset: 0x00109581
		public override bool Equals(object obj)
		{
			return obj is Label && this.Equals((Label)obj);
		}

		// Token: 0x060049E1 RID: 18913 RVA: 0x0010B399 File Offset: 0x00109599
		public bool Equals(Label obj)
		{
			return obj.m_label == this.m_label;
		}

		// Token: 0x060049E2 RID: 18914 RVA: 0x0010B3A9 File Offset: 0x001095A9
		public static bool operator ==(Label a, Label b)
		{
			return a.Equals(b);
		}

		// Token: 0x060049E3 RID: 18915 RVA: 0x0010B3B3 File Offset: 0x001095B3
		public static bool operator !=(Label a, Label b)
		{
			return !(a == b);
		}

		// Token: 0x04001E4A RID: 7754
		internal int m_label;
	}
}
