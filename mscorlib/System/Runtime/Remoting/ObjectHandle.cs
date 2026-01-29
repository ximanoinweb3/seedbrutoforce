using System;
using System.Runtime.InteropServices;
using System.Runtime.Remoting.Lifetime;
using System.Security;

namespace System.Runtime.Remoting
{
	// Token: 0x020007A2 RID: 1954
	[ClassInterface(ClassInterfaceType.AutoDual)]
	[ComVisible(true)]
	public class ObjectHandle : MarshalByRefObject, IObjectHandle
	{
		// Token: 0x0600559D RID: 21917 RVA: 0x0012F883 File Offset: 0x0012DA83
		private ObjectHandle()
		{
		}

		// Token: 0x0600559E RID: 21918 RVA: 0x0012F88B File Offset: 0x0012DA8B
		public ObjectHandle(object o)
		{
			this.WrappedObject = o;
		}

		// Token: 0x0600559F RID: 21919 RVA: 0x0012F89A File Offset: 0x0012DA9A
		public object Unwrap()
		{
			return this.WrappedObject;
		}

		// Token: 0x060055A0 RID: 21920 RVA: 0x0012F8A4 File Offset: 0x0012DAA4
		[SecurityCritical]
		public override object InitializeLifetimeService()
		{
			MarshalByRefObject marshalByRefObject = this.WrappedObject as MarshalByRefObject;
			if (marshalByRefObject != null && marshalByRefObject.InitializeLifetimeService() == null)
			{
				return null;
			}
			return (ILease)base.InitializeLifetimeService();
		}

		// Token: 0x040026F9 RID: 9977
		private object WrappedObject;
	}
}
