using System;
using System.Globalization;
using System.Reflection;

namespace System.Runtime.InteropServices.ComTypes
{
	// Token: 0x02000A06 RID: 2566
	[Guid("AFBF15E5-C37C-11d2-B88E-00A0C9B471B8")]
	internal interface IReflect
	{
		// Token: 0x06006528 RID: 25896
		MethodInfo GetMethod(string name, BindingFlags bindingAttr, Binder binder, Type[] types, ParameterModifier[] modifiers);

		// Token: 0x06006529 RID: 25897
		MethodInfo GetMethod(string name, BindingFlags bindingAttr);

		// Token: 0x0600652A RID: 25898
		MethodInfo[] GetMethods(BindingFlags bindingAttr);

		// Token: 0x0600652B RID: 25899
		FieldInfo GetField(string name, BindingFlags bindingAttr);

		// Token: 0x0600652C RID: 25900
		FieldInfo[] GetFields(BindingFlags bindingAttr);

		// Token: 0x0600652D RID: 25901
		PropertyInfo GetProperty(string name, BindingFlags bindingAttr);

		// Token: 0x0600652E RID: 25902
		PropertyInfo GetProperty(string name, BindingFlags bindingAttr, Binder binder, Type returnType, Type[] types, ParameterModifier[] modifiers);

		// Token: 0x0600652F RID: 25903
		PropertyInfo[] GetProperties(BindingFlags bindingAttr);

		// Token: 0x06006530 RID: 25904
		MemberInfo[] GetMember(string name, BindingFlags bindingAttr);

		// Token: 0x06006531 RID: 25905
		MemberInfo[] GetMembers(BindingFlags bindingAttr);

		// Token: 0x06006532 RID: 25906
		object InvokeMember(string name, BindingFlags invokeAttr, Binder binder, object target, object[] args, ParameterModifier[] modifiers, CultureInfo culture, string[] namedParameters);

		// Token: 0x17001174 RID: 4468
		// (get) Token: 0x06006533 RID: 25907
		Type UnderlyingSystemType { get; }
	}
}
