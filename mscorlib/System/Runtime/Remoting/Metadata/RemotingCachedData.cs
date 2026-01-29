using System;

namespace System.Runtime.Remoting.Metadata
{
	// Token: 0x020007A3 RID: 1955
	internal abstract class RemotingCachedData
	{
		// Token: 0x060055A1 RID: 21921 RVA: 0x0012F8DC File Offset: 0x0012DADC
		internal SoapAttribute GetSoapAttribute()
		{
			if (this._soapAttr == null)
			{
				lock (this)
				{
					if (this._soapAttr == null)
					{
						this._soapAttr = this.GetSoapAttributeNoLock();
					}
				}
			}
			return this._soapAttr;
		}

		// Token: 0x060055A2 RID: 21922
		internal abstract SoapAttribute GetSoapAttributeNoLock();

		// Token: 0x040026FA RID: 9978
		private SoapAttribute _soapAttr;
	}
}
