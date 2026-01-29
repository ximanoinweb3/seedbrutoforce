using System;
using System.Runtime.InteropServices;

namespace System.Security
{
	// Token: 0x020001D3 RID: 467
	[ComVisible(true)]
	public interface ISecurityEncodable
	{
		// Token: 0x06001C72 RID: 7282
		SecurityElement ToXml();

		// Token: 0x06001C73 RID: 7283
		void FromXml(SecurityElement e);
	}
}
