using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Security;

namespace System.Runtime.Remoting.Activation
{
	// Token: 0x02000867 RID: 2151
	[Serializable]
	internal class AppDomainLevelActivator : IActivator
	{
		// Token: 0x06005BE8 RID: 23528 RVA: 0x00141DCE File Offset: 0x0013FFCE
		internal AppDomainLevelActivator(string remActivatorURL)
		{
			this.m_RemActivatorURL = remActivatorURL;
		}

		// Token: 0x06005BE9 RID: 23529 RVA: 0x00141DDD File Offset: 0x0013FFDD
		internal AppDomainLevelActivator(SerializationInfo info, StreamingContext context)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			this.m_NextActivator = (IActivator)info.GetValue("m_NextActivator", typeof(IActivator));
		}

		// Token: 0x17000FE9 RID: 4073
		// (get) Token: 0x06005BEA RID: 23530 RVA: 0x00141E13 File Offset: 0x00140013
		// (set) Token: 0x06005BEB RID: 23531 RVA: 0x00141E1B File Offset: 0x0014001B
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

		// Token: 0x17000FEA RID: 4074
		// (get) Token: 0x06005BEC RID: 23532 RVA: 0x00141E24 File Offset: 0x00140024
		public virtual ActivatorLevel Level
		{
			[SecurityCritical]
			get
			{
				return ActivatorLevel.AppDomain;
			}
		}

		// Token: 0x06005BED RID: 23533 RVA: 0x00141E28 File Offset: 0x00140028
		[SecurityCritical]
		[ComVisible(true)]
		public virtual IConstructionReturnMessage Activate(IConstructionCallMessage ctorMsg)
		{
			ctorMsg.Activator = this.m_NextActivator;
			return ActivationServices.GetActivator().Activate(ctorMsg);
		}

		// Token: 0x04002933 RID: 10547
		private IActivator m_NextActivator;

		// Token: 0x04002934 RID: 10548
		private string m_RemActivatorURL;
	}
}
