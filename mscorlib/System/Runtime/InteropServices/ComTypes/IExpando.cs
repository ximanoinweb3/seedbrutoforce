using System;
using System.Reflection;

namespace System.Runtime.InteropServices.ComTypes
{
	// Token: 0x02000A02 RID: 2562
	[Guid("AFBF15E6-C37C-11d2-B88E-00A0C9B471B8")]
	internal interface IExpando : IReflect
	{
		// Token: 0x0600650A RID: 25866
		FieldInfo AddField(string name);

		// Token: 0x0600650B RID: 25867
		PropertyInfo AddProperty(string name);

		// Token: 0x0600650C RID: 25868
		MethodInfo AddMethod(string name, Delegate method);

		// Token: 0x0600650D RID: 25869
		void RemoveMember(MemberInfo m);
	}
}
