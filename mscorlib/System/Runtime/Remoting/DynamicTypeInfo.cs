using System;
using System.Security;

namespace System.Runtime.Remoting
{
	// Token: 0x0200078C RID: 1932
	[Serializable]
	internal class DynamicTypeInfo : TypeInfo
	{
		// Token: 0x06005471 RID: 21617 RVA: 0x0012B5B3 File Offset: 0x001297B3
		[SecurityCritical]
		internal DynamicTypeInfo(RuntimeType typeOfObj) : base(typeOfObj)
		{
		}

		// Token: 0x06005472 RID: 21618 RVA: 0x0012B5BC File Offset: 0x001297BC
		[SecurityCritical]
		public override bool CanCastTo(Type castType, object o)
		{
			return ((MarshalByRefObject)o).IsInstanceOfType(castType);
		}
	}
}
