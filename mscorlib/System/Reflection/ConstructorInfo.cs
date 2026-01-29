using System;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;

namespace System.Reflection
{
	// Token: 0x020005A5 RID: 1445
	[ClassInterface(ClassInterfaceType.None)]
	[ComDefaultInterface(typeof(_ConstructorInfo))]
	[ComVisible(true)]
	[__DynamicallyInvokable]
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	[Serializable]
	public abstract class ConstructorInfo : MethodBase, _ConstructorInfo
	{
		// Token: 0x060043BF RID: 17343 RVA: 0x000F8864 File Offset: 0x000F6A64
		[__DynamicallyInvokable]
		public static bool operator ==(ConstructorInfo left, ConstructorInfo right)
		{
			return left == right || (left != null && right != null && !(left is RuntimeConstructorInfo) && !(right is RuntimeConstructorInfo) && left.Equals(right));
		}

		// Token: 0x060043C0 RID: 17344 RVA: 0x000F888B File Offset: 0x000F6A8B
		[__DynamicallyInvokable]
		public static bool operator !=(ConstructorInfo left, ConstructorInfo right)
		{
			return !(left == right);
		}

		// Token: 0x060043C1 RID: 17345 RVA: 0x000F8897 File Offset: 0x000F6A97
		[__DynamicallyInvokable]
		public override bool Equals(object obj)
		{
			return base.Equals(obj);
		}

		// Token: 0x060043C2 RID: 17346 RVA: 0x000F88A0 File Offset: 0x000F6AA0
		[__DynamicallyInvokable]
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x060043C3 RID: 17347 RVA: 0x000F88A8 File Offset: 0x000F6AA8
		internal virtual Type GetReturnType()
		{
			throw new NotImplementedException();
		}

		// Token: 0x17000A1B RID: 2587
		// (get) Token: 0x060043C4 RID: 17348 RVA: 0x000F88AF File Offset: 0x000F6AAF
		[ComVisible(true)]
		public override MemberTypes MemberType
		{
			get
			{
				return MemberTypes.Constructor;
			}
		}

		// Token: 0x060043C5 RID: 17349
		public abstract object Invoke(BindingFlags invokeAttr, Binder binder, object[] parameters, CultureInfo culture);

		// Token: 0x060043C6 RID: 17350 RVA: 0x000F88B2 File Offset: 0x000F6AB2
		[DebuggerStepThrough]
		[DebuggerHidden]
		[__DynamicallyInvokable]
		public object Invoke(object[] parameters)
		{
			return this.Invoke(BindingFlags.Default, null, parameters, null);
		}

		// Token: 0x060043C7 RID: 17351 RVA: 0x000F88BE File Offset: 0x000F6ABE
		Type _ConstructorInfo.GetType()
		{
			return base.GetType();
		}

		// Token: 0x060043C8 RID: 17352 RVA: 0x000F88C6 File Offset: 0x000F6AC6
		object _ConstructorInfo.Invoke_2(object obj, BindingFlags invokeAttr, Binder binder, object[] parameters, CultureInfo culture)
		{
			return this.Invoke(obj, invokeAttr, binder, parameters, culture);
		}

		// Token: 0x060043C9 RID: 17353 RVA: 0x000F88D5 File Offset: 0x000F6AD5
		object _ConstructorInfo.Invoke_3(object obj, object[] parameters)
		{
			return base.Invoke(obj, parameters);
		}

		// Token: 0x060043CA RID: 17354 RVA: 0x000F88DF File Offset: 0x000F6ADF
		object _ConstructorInfo.Invoke_4(BindingFlags invokeAttr, Binder binder, object[] parameters, CultureInfo culture)
		{
			return this.Invoke(invokeAttr, binder, parameters, culture);
		}

		// Token: 0x060043CB RID: 17355 RVA: 0x000F88EC File Offset: 0x000F6AEC
		object _ConstructorInfo.Invoke_5(object[] parameters)
		{
			return this.Invoke(parameters);
		}

		// Token: 0x060043CC RID: 17356 RVA: 0x000F88F5 File Offset: 0x000F6AF5
		void _ConstructorInfo.GetTypeInfoCount(out uint pcTInfo)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060043CD RID: 17357 RVA: 0x000F88FC File Offset: 0x000F6AFC
		void _ConstructorInfo.GetTypeInfo(uint iTInfo, uint lcid, IntPtr ppTInfo)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060043CE RID: 17358 RVA: 0x000F8903 File Offset: 0x000F6B03
		void _ConstructorInfo.GetIDsOfNames([In] ref Guid riid, IntPtr rgszNames, uint cNames, uint lcid, IntPtr rgDispId)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060043CF RID: 17359 RVA: 0x000F890A File Offset: 0x000F6B0A
		void _ConstructorInfo.Invoke(uint dispIdMember, [In] ref Guid riid, uint lcid, short wFlags, IntPtr pDispParams, IntPtr pVarResult, IntPtr pExcepInfo, IntPtr puArgErr)
		{
			throw new NotImplementedException();
		}

		// Token: 0x04001B8F RID: 7055
		[ComVisible(true)]
		[__DynamicallyInvokable]
		public static readonly string ConstructorName = ".ctor";

		// Token: 0x04001B90 RID: 7056
		[ComVisible(true)]
		[__DynamicallyInvokable]
		public static readonly string TypeConstructorName = ".cctor";
	}
}
