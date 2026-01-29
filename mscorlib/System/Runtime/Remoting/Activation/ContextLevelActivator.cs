using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Security;

namespace System.Runtime.Remoting.Activation
{
	// Token: 0x02000868 RID: 2152
	[Serializable]
	internal class ContextLevelActivator : IActivator
	{
		// Token: 0x06005BEE RID: 23534 RVA: 0x00141E41 File Offset: 0x00140041
		internal ContextLevelActivator()
		{
			this.m_NextActivator = null;
		}

		// Token: 0x06005BEF RID: 23535 RVA: 0x00141E50 File Offset: 0x00140050
		internal ContextLevelActivator(SerializationInfo info, StreamingContext context)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			this.m_NextActivator = (IActivator)info.GetValue("m_NextActivator", typeof(IActivator));
		}

		// Token: 0x17000FEB RID: 4075
		// (get) Token: 0x06005BF0 RID: 23536 RVA: 0x00141E86 File Offset: 0x00140086
		// (set) Token: 0x06005BF1 RID: 23537 RVA: 0x00141E8E File Offset: 0x0014008E
		public virtual IActivator NextActivator
		{
			[SecurityCritical]
			get
			{
				return this.m_NextActivator;
			}
			[SecurityCritical]
			set
			{
				this.m_NextActivator = value;
			}
		}

		// Token: 0x17000FEC RID: 4076
		// (get) Token: 0x06005BF2 RID: 23538 RVA: 0x00141E97 File Offset: 0x00140097
		public virtual ActivatorLevel Level
		{
			[SecurityCritical]
			get
			{
				return ActivatorLevel.Context;
			}
		}

		// Token: 0x06005BF3 RID: 23539 RVA: 0x00141E9A File Offset: 0x0014009A
		[SecurityCritical]
		[ComVisible(true)]
		public virtual IConstructionReturnMessage Activate(IConstructionCallMessage ctorMsg)
		{
			ctorMsg.Activator = ctorMsg.Activator.NextActivator;
			return ActivationServices.DoCrossContextActivation(ctorMsg);
		}

		// Token: 0x04002935 RID: 10549
		private IActivator m_NextActivator;
	}
}
