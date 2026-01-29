using System;
using System.Security.Principal;

namespace System.Security.AccessControl
{
	// Token: 0x02000201 RID: 513
	public abstract class KnownAce : GenericAce
	{
		// Token: 0x06001E52 RID: 7762 RVA: 0x0006A08C File Offset: 0x0006828C
		internal KnownAce(AceType type, AceFlags flags, int accessMask, SecurityIdentifier securityIdentifier) : base(type, flags)
		{
			if (securityIdentifier == null)
			{
				throw new ArgumentNullException("securityIdentifier");
			}
			this.AccessMask = accessMask;
			this.SecurityIdentifier = securityIdentifier;
		}

		// Token: 0x17000369 RID: 873
		// (get) Token: 0x06001E53 RID: 7763 RVA: 0x0006A0BA File Offset: 0x000682BA
		// (set) Token: 0x06001E54 RID: 7764 RVA: 0x0006A0C2 File Offset: 0x000682C2
		public int AccessMask
		{
			get
			{
				return this._accessMask;
			}
			set
			{
				this._accessMask = value;
			}
		}

		// Token: 0x1700036A RID: 874
		// (get) Token: 0x06001E55 RID: 7765 RVA: 0x0006A0CB File Offset: 0x000682CB
		// (set) Token: 0x06001E56 RID: 7766 RVA: 0x0006A0D3 File Offset: 0x000682D3
		public SecurityIdentifier SecurityIdentifier
		{
			get
			{
				return this._sid;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this._sid = value;
			}
		}

		// Token: 0x04000AE8 RID: 2792
		private int _accessMask;

		// Token: 0x04000AE9 RID: 2793
		private SecurityIdentifier _sid;

		// Token: 0x04000AEA RID: 2794
		internal const int AccessMaskLength = 4;
	}
}
