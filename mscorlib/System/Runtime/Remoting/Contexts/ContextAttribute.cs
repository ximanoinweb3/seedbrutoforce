using System;
using System.Runtime.InteropServices;
using System.Runtime.Remoting.Activation;
using System.Security;
using System.Security.Permissions;

namespace System.Runtime.Remoting.Contexts
{
	// Token: 0x020007E2 RID: 2018
	[SecurityCritical]
	[AttributeUsage(AttributeTargets.Class)]
	[ComVisible(true)]
	[SecurityPermission(SecurityAction.InheritanceDemand, Flags = SecurityPermissionFlag.Infrastructure)]
	[Serializable]
	public class ContextAttribute : Attribute, IContextAttribute, IContextProperty
	{
		// Token: 0x060057A0 RID: 22432 RVA: 0x00134397 File Offset: 0x00132597
		public ContextAttribute(string name)
		{
			this.AttributeName = name;
		}

		// Token: 0x17000EA2 RID: 3746
		// (get) Token: 0x060057A1 RID: 22433 RVA: 0x001343A6 File Offset: 0x001325A6
		public virtual string Name
		{
			[SecurityCritical]
			get
			{
				return this.AttributeName;
			}
		}

		// Token: 0x060057A2 RID: 22434 RVA: 0x001343AE File Offset: 0x001325AE
		[SecurityCritical]
		public virtual bool IsNewContextOK(Context newCtx)
		{
			return true;
		}

		// Token: 0x060057A3 RID: 22435 RVA: 0x001343B1 File Offset: 0x001325B1
		[SecurityCritical]
		public virtual void Freeze(Context newContext)
		{
		}

		// Token: 0x060057A4 RID: 22436 RVA: 0x001343B4 File Offset: 0x001325B4
		[SecuritySafeCritical]
		public override bool Equals(object o)
		{
			IContextProperty contextProperty = o as IContextProperty;
			return contextProperty != null && this.AttributeName.Equals(contextProperty.Name);
		}

		// Token: 0x060057A5 RID: 22437 RVA: 0x001343DE File Offset: 0x001325DE
		[SecuritySafeCritical]
		public override int GetHashCode()
		{
			return this.AttributeName.GetHashCode();
		}

		// Token: 0x060057A6 RID: 22438 RVA: 0x001343EC File Offset: 0x001325EC
		[SecurityCritical]
		public virtual bool IsContextOK(Context ctx, IConstructionCallMessage ctorMsg)
		{
			if (ctx == null)
			{
				throw new ArgumentNullException("ctx");
			}
			if (ctorMsg == null)
			{
				throw new ArgumentNullException("ctorMsg");
			}
			if (!ctorMsg.ActivationType.IsContextful)
			{
				return true;
			}
			object property = ctx.GetProperty(this.AttributeName);
			return property != null && this.Equals(property);
		}

		// Token: 0x060057A7 RID: 22439 RVA: 0x00134440 File Offset: 0x00132640
		[SecurityCritical]
		public virtual void GetPropertiesForNewContext(IConstructionCallMessage ctorMsg)
		{
			if (ctorMsg == null)
			{
				throw new ArgumentNullException("ctorMsg");
			}
			ctorMsg.ContextProperties.Add(this);
		}

		// Token: 0x040027B9 RID: 10169
		protected string AttributeName;
	}
}
