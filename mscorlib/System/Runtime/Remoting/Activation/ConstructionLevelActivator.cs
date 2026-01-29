using System;
using System.Runtime.InteropServices;
using System.Security;

namespace System.Runtime.Remoting.Activation
{
	// Token: 0x02000869 RID: 2153
	[Serializable]
	internal class ConstructionLevelActivator : IActivator
	{
		// Token: 0x06005BF4 RID: 23540 RVA: 0x00141EB3 File Offset: 0x001400B3
		internal ConstructionLevelActivator()
		{
		}

		// Token: 0x17000FED RID: 4077
		// (get) Token: 0x06005BF5 RID: 23541 RVA: 0x00141EBB File Offset: 0x001400BB
		// (set) Token: 0x06005BF6 RID: 23542 RVA: 0x00141EBE File Offset: 0x001400BE
		public virtual IActivator NextActivator
		{
			[SecurityCritical]
			get
			{
				return null;
			}
			[SecurityCritical]
			set
			{
				throw new InvalidOperationException();
			}
		}

		// Token: 0x17000FEE RID: 4078
		// (get) Token: 0x06005BF7 RID: 23543 RVA: 0x00141EC5 File Offset: 0x001400C5
		public virtual ActivatorLevel Level
		{
			[SecurityCritical]
			get
			{
				return ActivatorLevel.Construction;
			}
		}

		// Token: 0x06005BF8 RID: 23544 RVA: 0x00141EC8 File Offset: 0x001400C8
		[SecurityCritical]
		[ComVisible(true)]
		public virtual IConstructionReturnMessage Activate(IConstructionCallMessage ctorMsg)
		{
			ctorMsg.Activator = ctorMsg.Activator.NextActivator;
			return ActivationServices.DoServerContextActivation(ctorMsg);
		}
	}
}
