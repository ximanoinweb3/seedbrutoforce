using System;
using System.Runtime.InteropServices;

namespace System.Reflection.Emit
{
	// Token: 0x0200060F RID: 1551
	[ComVisible(true)]
	[Serializable]
	public struct FieldToken
	{
		// Token: 0x0600496A RID: 18794 RVA: 0x00108E89 File Offset: 0x00107089
		internal FieldToken(int field, Type fieldClass)
		{
			this.m_fieldTok = field;
			this.m_class = fieldClass;
		}

		// Token: 0x17000B92 RID: 2962
		// (get) Token: 0x0600496B RID: 18795 RVA: 0x00108E99 File Offset: 0x00107099
		public int Token
		{
			get
			{
				return this.m_fieldTok;
			}
		}

		// Token: 0x0600496C RID: 18796 RVA: 0x00108EA1 File Offset: 0x001070A1
		public override int GetHashCode()
		{
			return this.m_fieldTok;
		}

		// Token: 0x0600496D RID: 18797 RVA: 0x00108EA9 File Offset: 0x001070A9
		public override bool Equals(object obj)
		{
			return obj is FieldToken && this.Equals((FieldToken)obj);
		}

		// Token: 0x0600496E RID: 18798 RVA: 0x00108EC1 File Offset: 0x001070C1
		public bool Equals(FieldToken obj)
		{
			return obj.m_fieldTok == this.m_fieldTok && obj.m_class == this.m_class;
		}

		// Token: 0x0600496F RID: 18799 RVA: 0x00108EE1 File Offset: 0x001070E1
		public static bool operator ==(FieldToken a, FieldToken b)
		{
			return a.Equals(b);
		}

		// Token: 0x06004970 RID: 18800 RVA: 0x00108EEB File Offset: 0x001070EB
		public static bool operator !=(FieldToken a, FieldToken b)
		{
			return !(a == b);
		}

		// Token: 0x04001E00 RID: 7680
		public static readonly FieldToken Empty;

		// Token: 0x04001E01 RID: 7681
		internal int m_fieldTok;

		// Token: 0x04001E02 RID: 7682
		internal object m_class;
	}
}
