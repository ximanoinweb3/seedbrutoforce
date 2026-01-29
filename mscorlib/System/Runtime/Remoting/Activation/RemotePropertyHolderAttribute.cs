using System;
using System.Collections;
using System.Runtime.InteropServices;
using System.Runtime.Remoting.Contexts;
using System.Security;

namespace System.Runtime.Remoting.Activation
{
	// Token: 0x0200086A RID: 2154
	internal class RemotePropertyHolderAttribute : IContextAttribute
	{
		// Token: 0x06005BF9 RID: 23545 RVA: 0x00141EE1 File Offset: 0x001400E1
		internal RemotePropertyHolderAttribute(IList cp)
		{
			this._cp = cp;
		}

		// Token: 0x06005BFA RID: 23546 RVA: 0x00141EF0 File Offset: 0x001400F0
		[SecurityCritical]
		[ComVisible(true)]
		public virtual bool IsContextOK(Context ctx, IConstructionCallMessage msg)
		{
			return false;
		}

		// Token: 0x06005BFB RID: 23547 RVA: 0x00141EF4 File Offset: 0x001400F4
		[SecurityCritical]
		[ComVisible(true)]
		public virtual void GetPropertiesForNewContext(IConstructionCallMessage ctorMsg)
		{
			for (int i = 0; i < this._cp.Count; i++)
			{
				ctorMsg.ContextProperties.Add(this._cp[i]);
			}
		}

		// Token: 0x04002936 RID: 10550
		private IList _cp;
	}
}
