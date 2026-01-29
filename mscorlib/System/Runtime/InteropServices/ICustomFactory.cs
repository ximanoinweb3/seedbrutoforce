using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x02000938 RID: 2360
	[ComVisible(true)]
	public interface ICustomFactory
	{
		// Token: 0x060060FE RID: 24830
		MarshalByRefObject CreateInstance(Type serverType);
	}
}
