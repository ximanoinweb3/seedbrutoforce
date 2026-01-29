using System;
using System.Reflection;

namespace System.Runtime.Remoting.Metadata
{
	// Token: 0x020007A5 RID: 1957
	internal class RemotingParameterCachedData : RemotingCachedData
	{
		// Token: 0x060055A7 RID: 21927 RVA: 0x0012F9A7 File Offset: 0x0012DBA7
		internal RemotingParameterCachedData(RuntimeParameterInfo ri)
		{
			this.RI = ri;
		}

		// Token: 0x060055A8 RID: 21928 RVA: 0x0012F9B8 File Offset: 0x0012DBB8
		internal override SoapAttribute GetSoapAttributeNoLock()
		{
			object[] customAttributes = this.RI.GetCustomAttributes(typeof(SoapParameterAttribute), true);
			SoapAttribute soapAttribute;
			if (customAttributes != null && customAttributes.Length != 0)
			{
				soapAttribute = (SoapParameterAttribute)customAttributes[0];
			}
			else
			{
				soapAttribute = new SoapParameterAttribute();
			}
			soapAttribute.SetReflectInfo(this.RI);
			return soapAttribute;
		}

		// Token: 0x040026FC RID: 9980
		private RuntimeParameterInfo RI;
	}
}
