using System;
using System.Runtime.InteropServices;

namespace System.Reflection
{
	// Token: 0x020005BD RID: 1469
	[ComVisible(true)]
	public interface ICustomAttributeProvider
	{
		// Token: 0x06004526 RID: 17702
		object[] GetCustomAttributes(Type attributeType, bool inherit);

		// Token: 0x06004527 RID: 17703
		object[] GetCustomAttributes(bool inherit);

		// Token: 0x06004528 RID: 17704
		bool IsDefined(Type attributeType, bool inherit);
	}
}
