using System;
using System.Globalization;
using System.Reflection;

namespace System.Runtime.InteropServices
{
	// Token: 0x0200095D RID: 2397
	[Obsolete("Use System.Runtime.InteropServices.ComTypes.IReflect instead. http://go.microsoft.com/fwlink/?linkid=14202", false)]
	[Guid("AFBF15E5-C37C-11d2-B88E-00A0C9B471B8")]
	internal interface UCOMIReflect
	{
		// Token: 0x06006195 RID: 24981
		MethodInfo GetMethod(string name, BindingFlags bindingAttr, Binder binder, Type[] types, ParameterModifier[] modifiers);

		// Token: 0x06006196 RID: 24982
		MethodInfo GetMethod(string name, BindingFlags bindingAttr);

		// Token: 0x06006197 RID: 24983
		MethodInfo[] GetMethods(BindingFlags bindingAttr);

		// Token: 0x06006198 RID: 24984
		FieldInfo GetField(string name, BindingFlags bindingAttr);

		// Token: 0x06006199 RID: 24985
		FieldInfo[] GetFields(BindingFlags bindingAttr);

		// Token: 0x0600619A RID: 24986
		PropertyInfo GetProperty(string name, BindingFlags bindingAttr);

		// Token: 0x0600619B RID: 24987
		PropertyInfo GetProperty(string name, BindingFlags bindingAttr, Binder binder, Type returnType, Type[] types, ParameterModifier[] modifiers);

		// Token: 0x0600619C RID: 24988
		PropertyInfo[] GetProperties(BindingFlags bindingAttr);

		// Token: 0x0600619D RID: 24989
		MemberInfo[] GetMember(string name, BindingFlags bindingAttr);

		// Token: 0x0600619E RID: 24990
		MemberInfo[] GetMembers(BindingFlags bindingAttr);

		// Token: 0x0600619F RID: 24991
		object InvokeMember(string name, BindingFlags invokeAttr, Binder binder, object target, object[] args, ParameterModifier[] modifiers, CultureInfo culture, string[] namedParameters);

		// Token: 0x17001100 RID: 4352
		// (get) Token: 0x060061A0 RID: 24992
		Type UnderlyingSystemType { get; }
	}
}
