using System;
using System.Reflection;

namespace System.Runtime.InteropServices
{
	// Token: 0x02000959 RID: 2393
	[Obsolete("Use System.Runtime.InteropServices.ComTypes.IExpando instead. http://go.microsoft.com/fwlink/?linkid=14202", false)]
	[Guid("AFBF15E6-C37C-11d2-B88E-00A0C9B471B8")]
	internal interface UCOMIExpando : UCOMIReflect
	{
		// Token: 0x06006177 RID: 24951
		FieldInfo AddField(string name);

		// Token: 0x06006178 RID: 24952
		PropertyInfo AddProperty(string name);

		// Token: 0x06006179 RID: 24953
		MethodInfo AddMethod(string name, Delegate method);

		// Token: 0x0600617A RID: 24954
		void RemoveMember(MemberInfo m);
	}
}
