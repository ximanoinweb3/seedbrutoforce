using System;
using System.Security;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x02000753 RID: 1875
	internal interface IStreamable
	{
		// Token: 0x06005298 RID: 21144
		[SecurityCritical]
		void Read(__BinaryParser input);

		// Token: 0x06005299 RID: 21145
		void Write(__BinaryWriter sout);
	}
}
