using System;

namespace System
{
	// Token: 0x02000104 RID: 260
	[__DynamicallyInvokable]
	public interface IServiceProvider
	{
		// Token: 0x06000FCE RID: 4046
		[__DynamicallyInvokable]
		object GetService(Type serviceType);
	}
}
