using System;
using System.Runtime.InteropServices;
using System.Security;

namespace System.Runtime.Serialization
{
	// Token: 0x0200070A RID: 1802
	[ComVisible(true)]
	public interface ISurrogateSelector
	{
		// Token: 0x0600509B RID: 20635
		[SecurityCritical]
		void ChainSelector(ISurrogateSelector selector);

		// Token: 0x0600509C RID: 20636
		[SecurityCritical]
		ISerializationSurrogate GetSurrogate(Type type, StreamingContext context, out ISurrogateSelector selector);

		// Token: 0x0600509D RID: 20637
		[SecurityCritical]
		ISurrogateSelector GetNextSelector();
	}
}
