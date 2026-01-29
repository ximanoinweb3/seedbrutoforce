using System;
using System.Runtime.InteropServices;

namespace System.Reflection.Emit
{
	// Token: 0x0200060D RID: 1549
	[ComVisible(true)]
	[Serializable]
	public struct EventToken
	{
		// Token: 0x06004948 RID: 18760 RVA: 0x00108A75 File Offset: 0x00106C75
		internal EventToken(int str)
		{
			this.m_event = str;
		}

		// Token: 0x17000B89 RID: 2953
		// (get) Token: 0x06004949 RID: 18761 RVA: 0x00108A7E File Offset: 0x00106C7E
		public int Token
		{
			get
			{
				return this.m_event;
			}
		}

		// Token: 0x0600494A RID: 18762 RVA: 0x00108A86 File Offset: 0x00106C86
		public override int GetHashCode()
		{
			return this.m_event;
		}

		// Token: 0x0600494B RID: 18763 RVA: 0x00108A8E File Offset: 0x00106C8E
		public override bool Equals(object obj)
		{
			return obj is EventToken && this.Equals((EventToken)obj);
		}

		// Token: 0x0600494C RID: 18764 RVA: 0x00108AA6 File Offset: 0x00106CA6
		public bool Equals(EventToken obj)
		{
			return obj.m_event == this.m_event;
		}

		// Token: 0x0600494D RID: 18765 RVA: 0x00108AB6 File Offset: 0x00106CB6
		public static bool operator ==(EventToken a, EventToken b)
		{
			return a.Equals(b);
		}

		// Token: 0x0600494E RID: 18766 RVA: 0x00108AC0 File Offset: 0x00106CC0
		public static bool operator !=(EventToken a, EventToken b)
		{
			return !(a == b);
		}

		// Token: 0x04001DF8 RID: 7672
		public static readonly EventToken Empty;

		// Token: 0x04001DF9 RID: 7673
		internal int m_event;
	}
}
