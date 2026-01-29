using System;
using System.Runtime.InteropServices;

namespace System.Reflection.Emit
{
	// Token: 0x02000631 RID: 1585
	[ComVisible(true)]
	[Serializable]
	public struct PropertyToken
	{
		// Token: 0x06004BCA RID: 19402 RVA: 0x00112898 File Offset: 0x00110A98
		internal PropertyToken(int str)
		{
			this.m_property = str;
		}

		// Token: 0x17000BFD RID: 3069
		// (get) Token: 0x06004BCB RID: 19403 RVA: 0x001128A1 File Offset: 0x00110AA1
		public int Token
		{
			get
			{
				return this.m_property;
			}
		}

		// Token: 0x06004BCC RID: 19404 RVA: 0x001128A9 File Offset: 0x00110AA9
		public override int GetHashCode()
		{
			return this.m_property;
		}

		// Token: 0x06004BCD RID: 19405 RVA: 0x001128B1 File Offset: 0x00110AB1
		public override bool Equals(object obj)
		{
			return obj is PropertyToken && this.Equals((PropertyToken)obj);
		}

		// Token: 0x06004BCE RID: 19406 RVA: 0x001128C9 File Offset: 0x00110AC9
		public bool Equals(PropertyToken obj)
		{
			return obj.m_property == this.m_property;
		}

		// Token: 0x06004BCF RID: 19407 RVA: 0x001128D9 File Offset: 0x00110AD9
		public static bool operator ==(PropertyToken a, PropertyToken b)
		{
			return a.Equals(b);
		}

		// Token: 0x06004BD0 RID: 19408 RVA: 0x001128E3 File Offset: 0x00110AE3
		public static bool operator !=(PropertyToken a, PropertyToken b)
		{
			return !(a == b);
		}

		// Token: 0x040020E0 RID: 8416
		public static readonly PropertyToken Empty;

		// Token: 0x040020E1 RID: 8417
		internal int m_property;
	}
}
