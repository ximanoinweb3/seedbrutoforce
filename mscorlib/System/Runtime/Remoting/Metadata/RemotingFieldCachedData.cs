using System;
using System.Reflection;
using System.Runtime.Serialization;

namespace System.Runtime.Remoting.Metadata
{
	// Token: 0x020007A4 RID: 1956
	internal class RemotingFieldCachedData : RemotingCachedData
	{
		// Token: 0x060055A4 RID: 21924 RVA: 0x0012F93C File Offset: 0x0012DB3C
		internal RemotingFieldCachedData(RuntimeFieldInfo ri)
		{
			this.RI = ri;
		}

		// Token: 0x060055A5 RID: 21925 RVA: 0x0012F94B File Offset: 0x0012DB4B
		internal RemotingFieldCachedData(SerializationFieldInfo ri)
		{
			this.RI = ri;
		}

		// Token: 0x060055A6 RID: 21926 RVA: 0x0012F95C File Offset: 0x0012DB5C
		internal override SoapAttribute GetSoapAttributeNoLock()
		{
			object[] customAttributes = this.RI.GetCustomAttributes(typeof(SoapFieldAttribute), false);
			SoapAttribute soapAttribute;
			if (customAttributes != null && customAttributes.Length != 0)
			{
				soapAttribute = (SoapAttribute)customAttributes[0];
			}
			else
			{
				soapAttribute = new SoapFieldAttribute();
			}
			soapAttribute.SetReflectInfo(this.RI);
			return soapAttribute;
		}

		// Token: 0x040026FB RID: 9979
		private FieldInfo RI;
	}
}
