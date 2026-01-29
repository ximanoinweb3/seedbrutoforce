using System;
using System.Reflection;

namespace System.Runtime.InteropServices
{
	// Token: 0x020008D7 RID: 2263
	[Guid("f7102fa9-cabb-3a74-a6da-b4567ef1b079")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[TypeLibImportClass(typeof(MemberInfo))]
	[CLSCompliant(false)]
	[ComVisible(true)]
	public interface _MemberInfo
	{
		// Token: 0x06005DD6 RID: 24022
		void GetTypeInfoCount(out uint pcTInfo);

		// Token: 0x06005DD7 RID: 24023
		void GetTypeInfo(uint iTInfo, uint lcid, IntPtr ppTInfo);

		// Token: 0x06005DD8 RID: 24024
		void GetIDsOfNames([In] ref Guid riid, IntPtr rgszNames, uint cNames, uint lcid, IntPtr rgDispId);

		// Token: 0x06005DD9 RID: 24025
		void Invoke(uint dispIdMember, [In] ref Guid riid, uint lcid, short wFlags, IntPtr pDispParams, IntPtr pVarResult, IntPtr pExcepInfo, IntPtr puArgErr);

		// Token: 0x06005DDA RID: 24026
		string ToString();

		// Token: 0x06005DDB RID: 24027
		bool Equals(object other);

		// Token: 0x06005DDC RID: 24028
		int GetHashCode();

		// Token: 0x06005DDD RID: 24029
		Type GetType();

		// Token: 0x17001051 RID: 4177
		// (get) Token: 0x06005DDE RID: 24030
		MemberTypes MemberType { get; }

		// Token: 0x17001052 RID: 4178
		// (get) Token: 0x06005DDF RID: 24031
		string Name { get; }

		// Token: 0x17001053 RID: 4179
		// (get) Token: 0x06005DE0 RID: 24032
		Type DeclaringType { get; }

		// Token: 0x17001054 RID: 4180
		// (get) Token: 0x06005DE1 RID: 24033
		Type ReflectedType { get; }

		// Token: 0x06005DE2 RID: 24034
		object[] GetCustomAttributes(Type attributeType, bool inherit);

		// Token: 0x06005DE3 RID: 24035
		object[] GetCustomAttributes(bool inherit);

		// Token: 0x06005DE4 RID: 24036
		bool IsDefined(Type attributeType, bool inherit);
	}
}
