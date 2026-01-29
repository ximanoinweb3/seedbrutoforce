using System;
using System.Globalization;
using System.Runtime.InteropServices;

namespace System.Reflection
{
	// Token: 0x020005C3 RID: 1475
	[Guid("AFBF15E5-C37C-11d2-B88E-00A0C9B471B8")]
	[ComVisible(true)]
	public interface IReflect
	{
		// Token: 0x0600453C RID: 17724
		MethodInfo GetMethod(string name, BindingFlags bindingAttr, Binder binder, Type[] types, ParameterModifier[] modifiers);

		// Token: 0x0600453D RID: 17725
		MethodInfo GetMethod(string name, BindingFlags bindingAttr);

		// Token: 0x0600453E RID: 17726
		MethodInfo[] GetMethods(BindingFlags bindingAttr);

		// Token: 0x0600453F RID: 17727
		FieldInfo GetField(string name, BindingFlags bindingAttr);

		// Token: 0x06004540 RID: 17728
		FieldInfo[] GetFields(BindingFlags bindingAttr);

		// Token: 0x06004541 RID: 17729
		PropertyInfo GetProperty(string name, BindingFlags bindingAttr);

		// Token: 0x06004542 RID: 17730
		PropertyInfo GetProperty(string name, BindingFlags bindingAttr, Binder binder, Type returnType, Type[] types, ParameterModifier[] modifiers);

		// Token: 0x06004543 RID: 17731
		PropertyInfo[] GetProperties(BindingFlags bindingAttr);

		// Token: 0x06004544 RID: 17732
		MemberInfo[] GetMember(string name, BindingFlags bindingAttr);

		// Token: 0x06004545 RID: 17733
		MemberInfo[] GetMembers(BindingFlags bindingAttr);

		// Token: 0x06004546 RID: 17734
		object InvokeMember(string name, BindingFlags invokeAttr, Binder binder, object target, object[] args, ParameterModifier[] modifiers, CultureInfo culture, string[] namedParameters);

		// Token: 0x17000A82 RID: 2690
		// (get) Token: 0x06004547 RID: 17735
		Type UnderlyingSystemType { get; }
	}
}
