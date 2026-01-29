using System;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;

namespace System.Runtime.Remoting.Contexts
{
	// Token: 0x020007DE RID: 2014
	[SecurityCritical]
	[ComVisible(true)]
	[SecurityPermission(SecurityAction.InheritanceDemand, Flags = SecurityPermissionFlag.Infrastructure)]
	public class ContextProperty
	{
		// Token: 0x17000E9F RID: 3743
		// (get) Token: 0x06005793 RID: 22419 RVA: 0x00134371 File Offset: 0x00132571
		public virtual string Name
		{
			get
			{
				return this._name;
			}
		}

		// Token: 0x17000EA0 RID: 3744
		// (get) Token: 0x06005794 RID: 22420 RVA: 0x00134379 File Offset: 0x00132579
		public virtual object Property
		{
			get
			{
				return this._property;
			}
		}

		// Token: 0x06005795 RID: 22421 RVA: 0x00134381 File Offset: 0x00132581
		internal ContextProperty(string name, object prop)
		{
			this._name = name;
			this._property = prop;
		}

		// Token: 0x040027B7 RID: 10167
		internal string _name;

		// Token: 0x040027B8 RID: 10168
		internal object _property;
	}
}
