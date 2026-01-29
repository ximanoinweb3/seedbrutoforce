using System;
using System.Security;

namespace System.Runtime.Remoting.Messaging
{
	// Token: 0x02000849 RID: 2121
	internal class SmuggledObjRef
	{
		// Token: 0x06005B07 RID: 23303 RVA: 0x0013E7B0 File Offset: 0x0013C9B0
		[SecurityCritical]
		public SmuggledObjRef(ObjRef objRef)
		{
			this._objRef = objRef;
		}

		// Token: 0x17000FC1 RID: 4033
		// (get) Token: 0x06005B08 RID: 23304 RVA: 0x0013E7BF File Offset: 0x0013C9BF
		public ObjRef ObjRef
		{
			[SecurityCritical]
			get
			{
				return this._objRef;
			}
		}

		// Token: 0x040028E3 RID: 10467
		[SecurityCritical]
		private ObjRef _objRef;
	}
}
