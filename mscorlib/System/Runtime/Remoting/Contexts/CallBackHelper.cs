using System;
using System.Security;

namespace System.Runtime.Remoting.Contexts
{
	// Token: 0x020007DD RID: 2013
	[Serializable]
	internal class CallBackHelper
	{
		// Token: 0x17000E9D RID: 3741
		// (get) Token: 0x0600578E RID: 22414 RVA: 0x00134305 File Offset: 0x00132505
		// (set) Token: 0x0600578F RID: 22415 RVA: 0x00134312 File Offset: 0x00132512
		internal bool IsEERequested
		{
			get
			{
				return (this._flags & 1) == 1;
			}
			set
			{
				if (value)
				{
					this._flags |= 1;
				}
			}
		}

		// Token: 0x17000E9E RID: 3742
		// (set) Token: 0x06005790 RID: 22416 RVA: 0x00134325 File Offset: 0x00132525
		internal bool IsCrossDomain
		{
			set
			{
				if (value)
				{
					this._flags |= 256;
				}
			}
		}

		// Token: 0x06005791 RID: 22417 RVA: 0x0013433C File Offset: 0x0013253C
		internal CallBackHelper(IntPtr privateData, bool bFromEE, int targetDomainID)
		{
			this.IsEERequested = bFromEE;
			this.IsCrossDomain = (targetDomainID != 0);
			this._privateData = privateData;
		}

		// Token: 0x06005792 RID: 22418 RVA: 0x0013435C File Offset: 0x0013255C
		[SecurityCritical]
		internal void Func()
		{
			if (this.IsEERequested)
			{
				Context.ExecuteCallBackInEE(this._privateData);
			}
		}

		// Token: 0x040027B3 RID: 10163
		internal const int RequestedFromEE = 1;

		// Token: 0x040027B4 RID: 10164
		internal const int XDomainTransition = 256;

		// Token: 0x040027B5 RID: 10165
		private int _flags;

		// Token: 0x040027B6 RID: 10166
		private IntPtr _privateData;
	}
}
