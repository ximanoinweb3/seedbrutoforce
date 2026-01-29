using System;

namespace System.Diagnostics.Tracing
{
	// Token: 0x02000401 RID: 1025
	internal struct SessionMask
	{
		// Token: 0x06003437 RID: 13367 RVA: 0x000CA5E7 File Offset: 0x000C87E7
		public SessionMask(SessionMask m)
		{
			this.m_mask = m.m_mask;
		}

		// Token: 0x06003438 RID: 13368 RVA: 0x000CA5F5 File Offset: 0x000C87F5
		public SessionMask(uint mask = 0U)
		{
			this.m_mask = (mask & 15U);
		}

		// Token: 0x06003439 RID: 13369 RVA: 0x000CA601 File Offset: 0x000C8801
		public bool IsEqualOrSupersetOf(SessionMask m)
		{
			return (this.m_mask | m.m_mask) == this.m_mask;
		}

		// Token: 0x170007DB RID: 2011
		// (get) Token: 0x0600343A RID: 13370 RVA: 0x000CA618 File Offset: 0x000C8818
		public static SessionMask All
		{
			get
			{
				return new SessionMask(15U);
			}
		}

		// Token: 0x0600343B RID: 13371 RVA: 0x000CA621 File Offset: 0x000C8821
		public static SessionMask FromId(int perEventSourceSessionId)
		{
			return new SessionMask(1U << perEventSourceSessionId);
		}

		// Token: 0x0600343C RID: 13372 RVA: 0x000CA62E File Offset: 0x000C882E
		public ulong ToEventKeywords()
		{
			return (ulong)this.m_mask << 44;
		}

		// Token: 0x0600343D RID: 13373 RVA: 0x000CA63A File Offset: 0x000C883A
		public static SessionMask FromEventKeywords(ulong m)
		{
			return new SessionMask((uint)(m >> 44));
		}

		// Token: 0x170007DC RID: 2012
		public bool this[int perEventSourceSessionId]
		{
			get
			{
				return ((ulong)this.m_mask & (ulong)(1L << (perEventSourceSessionId & 31))) > 0UL;
			}
			set
			{
				if (value)
				{
					this.m_mask |= 1U << perEventSourceSessionId;
					return;
				}
				this.m_mask &= ~(1U << perEventSourceSessionId);
			}
		}

		// Token: 0x06003440 RID: 13376 RVA: 0x000CA688 File Offset: 0x000C8888
		public static SessionMask operator |(SessionMask m1, SessionMask m2)
		{
			return new SessionMask(m1.m_mask | m2.m_mask);
		}

		// Token: 0x06003441 RID: 13377 RVA: 0x000CA69C File Offset: 0x000C889C
		public static SessionMask operator &(SessionMask m1, SessionMask m2)
		{
			return new SessionMask(m1.m_mask & m2.m_mask);
		}

		// Token: 0x06003442 RID: 13378 RVA: 0x000CA6B0 File Offset: 0x000C88B0
		public static SessionMask operator ^(SessionMask m1, SessionMask m2)
		{
			return new SessionMask(m1.m_mask ^ m2.m_mask);
		}

		// Token: 0x06003443 RID: 13379 RVA: 0x000CA6C4 File Offset: 0x000C88C4
		public static SessionMask operator ~(SessionMask m)
		{
			return new SessionMask(15U & ~m.m_mask);
		}

		// Token: 0x06003444 RID: 13380 RVA: 0x000CA6D5 File Offset: 0x000C88D5
		public static explicit operator ulong(SessionMask m)
		{
			return (ulong)m.m_mask;
		}

		// Token: 0x06003445 RID: 13381 RVA: 0x000CA6DE File Offset: 0x000C88DE
		public static explicit operator uint(SessionMask m)
		{
			return m.m_mask;
		}

		// Token: 0x04001703 RID: 5891
		private uint m_mask;

		// Token: 0x04001704 RID: 5892
		internal const int SHIFT_SESSION_TO_KEYWORD = 44;

		// Token: 0x04001705 RID: 5893
		internal const uint MASK = 15U;

		// Token: 0x04001706 RID: 5894
		internal const uint MAX = 4U;
	}
}
