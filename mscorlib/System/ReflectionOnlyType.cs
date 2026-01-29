using System;

namespace System
{
	// Token: 0x0200012D RID: 301
	[Serializable]
	internal class ReflectionOnlyType : RuntimeType
	{
		// Token: 0x060011AD RID: 4525 RVA: 0x000369F9 File Offset: 0x00034BF9
		private ReflectionOnlyType()
		{
		}

		// Token: 0x170001EB RID: 491
		// (get) Token: 0x060011AE RID: 4526 RVA: 0x00036A01 File Offset: 0x00034C01
		public override RuntimeTypeHandle TypeHandle
		{
			get
			{
				throw new InvalidOperationException(Environment.GetResourceString("InvalidOperation_NotAllowedInReflectionOnly"));
			}
		}
	}
}
