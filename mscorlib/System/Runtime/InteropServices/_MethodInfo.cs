using System;
using System.Globalization;
using System.Reflection;

namespace System.Runtime.InteropServices
{
	// Token: 0x020008D9 RID: 2265
	[Guid("FFCC1B5D-ECB8-38DD-9B01-3DC8ABC2AA5F")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[CLSCompliant(false)]
	[TypeLibImportClass(typeof(MethodInfo))]
	[ComVisible(true)]
	public interface _MethodInfo
	{
		// Token: 0x06005E08 RID: 24072
		void GetTypeInfoCount(out uint pcTInfo);

		// Token: 0x06005E09 RID: 24073
		void GetTypeInfo(uint iTInfo, uint lcid, IntPtr ppTInfo);

		// Token: 0x06005E0A RID: 24074
		void GetIDsOfNames([In] ref Guid riid, IntPtr rgszNames, uint cNames, uint lcid, IntPtr rgDispId);

		// Token: 0x06005E0B RID: 24075
		void Invoke(uint dispIdMember, [In] ref Guid riid, uint lcid, short wFlags, IntPtr pDispParams, IntPtr pVarResult, IntPtr pExcepInfo, IntPtr puArgErr);

		// Token: 0x06005E0C RID: 24076
		string ToString();

		// Token: 0x06005E0D RID: 24077
		bool Equals(object other);

		// Token: 0x06005E0E RID: 24078
		int GetHashCode();

		// Token: 0x06005E0F RID: 24079
		Type GetType();

		// Token: 0x17001069 RID: 4201
		// (get) Token: 0x06005E10 RID: 24080
		MemberTypes MemberType { get; }

		// Token: 0x1700106A RID: 4202
		// (get) Token: 0x06005E11 RID: 24081
		string Name { get; }

		// Token: 0x1700106B RID: 4203
		// (get) Token: 0x06005E12 RID: 24082
		Type DeclaringType { get; }

		// Token: 0x1700106C RID: 4204
		// (get) Token: 0x06005E13 RID: 24083
		Type ReflectedType { get; }

		// Token: 0x06005E14 RID: 24084
		object[] GetCustomAttributes(Type attributeType, bool inherit);

		// Token: 0x06005E15 RID: 24085
		object[] GetCustomAttributes(bool inherit);

		// Token: 0x06005E16 RID: 24086
		bool IsDefined(Type attributeType, bool inherit);

		// Token: 0x06005E17 RID: 24087
		ParameterInfo[] GetParameters();

		// Token: 0x06005E18 RID: 24088
		MethodImplAttributes GetMethodImplementationFlags();

		// Token: 0x1700106D RID: 4205
		// (get) Token: 0x06005E19 RID: 24089
		RuntimeMethodHandle MethodHandle { get; }

		// Token: 0x1700106E RID: 4206
		// (get) Token: 0x06005E1A RID: 24090
		MethodAttributes Attributes { get; }

		// Token: 0x1700106F RID: 4207
		// (get) Token: 0x06005E1B RID: 24091
		CallingConventions CallingConvention { get; }

		// Token: 0x06005E1C RID: 24092
		object Invoke(object obj, BindingFlags invokeAttr, Binder binder, object[] parameters, CultureInfo culture);

		// Token: 0x17001070 RID: 4208
		// (get) Token: 0x06005E1D RID: 24093
		bool IsPublic { get; }

		// Token: 0x17001071 RID: 4209
		// (get) Token: 0x06005E1E RID: 24094
		bool IsPrivate { get; }

		// Token: 0x17001072 RID: 4210
		// (get) Token: 0x06005E1F RID: 24095
		bool IsFamily { get; }

		// Token: 0x17001073 RID: 4211
		// (get) Token: 0x06005E20 RID: 24096
		bool IsAssembly { get; }

		// Token: 0x17001074 RID: 4212
		// (get) Token: 0x06005E21 RID: 24097
		bool IsFamilyAndAssembly { get; }

		// Token: 0x17001075 RID: 4213
		// (get) Token: 0x06005E22 RID: 24098
		bool IsFamilyOrAssembly { get; }

		// Token: 0x17001076 RID: 4214
		// (get) Token: 0x06005E23 RID: 24099
		bool IsStatic { get; }

		// Token: 0x17001077 RID: 4215
		// (get) Token: 0x06005E24 RID: 24100
		bool IsFinal { get; }

		// Token: 0x17001078 RID: 4216
		// (get) Token: 0x06005E25 RID: 24101
		bool IsVirtual { get; }

		// Token: 0x17001079 RID: 4217
		// (get) Token: 0x06005E26 RID: 24102
		bool IsHideBySig { get; }

		// Token: 0x1700107A RID: 4218
		// (get) Token: 0x06005E27 RID: 24103
		bool IsAbstract { get; }

		// Token: 0x1700107B RID: 4219
		// (get) Token: 0x06005E28 RID: 24104
		bool IsSpecialName { get; }

		// Token: 0x1700107C RID: 4220
		// (get) Token: 0x06005E29 RID: 24105
		bool IsConstructor { get; }

		// Token: 0x06005E2A RID: 24106
		object Invoke(object obj, object[] parameters);

		// Token: 0x1700107D RID: 4221
		// (get) Token: 0x06005E2B RID: 24107
		Type ReturnType { get; }

		// Token: 0x1700107E RID: 4222
		// (get) Token: 0x06005E2C RID: 24108
		ICustomAttributeProvider ReturnTypeCustomAttributes { get; }

		// Token: 0x06005E2D RID: 24109
		MethodInfo GetBaseDefinition();
	}
}
