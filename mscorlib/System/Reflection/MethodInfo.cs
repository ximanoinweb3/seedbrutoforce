using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;

namespace System.Reflection
{
	// Token: 0x020005DB RID: 1499
	[ClassInterface(ClassInterfaceType.None)]
	[ComDefaultInterface(typeof(_MethodInfo))]
	[ComVisible(true)]
	[__DynamicallyInvokable]
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	[Serializable]
	public abstract class MethodInfo : MethodBase, _MethodInfo
	{
		// Token: 0x0600460A RID: 17930 RVA: 0x000FF164 File Offset: 0x000FD364
		[__DynamicallyInvokable]
		public static bool operator ==(MethodInfo left, MethodInfo right)
		{
			return left == right || (left != null && right != null && !(left is RuntimeMethodInfo) && !(right is RuntimeMethodInfo) && left.Equals(right));
		}

		// Token: 0x0600460B RID: 17931 RVA: 0x000FF18B File Offset: 0x000FD38B
		[__DynamicallyInvokable]
		public static bool operator !=(MethodInfo left, MethodInfo right)
		{
			return !(left == right);
		}

		// Token: 0x0600460C RID: 17932 RVA: 0x000FF197 File Offset: 0x000FD397
		[__DynamicallyInvokable]
		public override bool Equals(object obj)
		{
			return base.Equals(obj);
		}

		// Token: 0x0600460D RID: 17933 RVA: 0x000FF1A0 File Offset: 0x000FD3A0
		[__DynamicallyInvokable]
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x17000AC9 RID: 2761
		// (get) Token: 0x0600460E RID: 17934 RVA: 0x000FF1A8 File Offset: 0x000FD3A8
		public override MemberTypes MemberType
		{
			get
			{
				return MemberTypes.Method;
			}
		}

		// Token: 0x17000ACA RID: 2762
		// (get) Token: 0x0600460F RID: 17935 RVA: 0x000FF1AB File Offset: 0x000FD3AB
		[__DynamicallyInvokable]
		public virtual Type ReturnType
		{
			[__DynamicallyInvokable]
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17000ACB RID: 2763
		// (get) Token: 0x06004610 RID: 17936 RVA: 0x000FF1B2 File Offset: 0x000FD3B2
		[__DynamicallyInvokable]
		public virtual ParameterInfo ReturnParameter
		{
			[__DynamicallyInvokable]
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17000ACC RID: 2764
		// (get) Token: 0x06004611 RID: 17937
		public abstract ICustomAttributeProvider ReturnTypeCustomAttributes { get; }

		// Token: 0x06004612 RID: 17938
		[__DynamicallyInvokable]
		public abstract MethodInfo GetBaseDefinition();

		// Token: 0x06004613 RID: 17939 RVA: 0x000FF1B9 File Offset: 0x000FD3B9
		[ComVisible(true)]
		[__DynamicallyInvokable]
		public override Type[] GetGenericArguments()
		{
			throw new NotSupportedException(Environment.GetResourceString("NotSupported_SubclassOverride"));
		}

		// Token: 0x06004614 RID: 17940 RVA: 0x000FF1CA File Offset: 0x000FD3CA
		[ComVisible(true)]
		[__DynamicallyInvokable]
		public virtual MethodInfo GetGenericMethodDefinition()
		{
			throw new NotSupportedException(Environment.GetResourceString("NotSupported_SubclassOverride"));
		}

		// Token: 0x06004615 RID: 17941 RVA: 0x000FF1DB File Offset: 0x000FD3DB
		[__DynamicallyInvokable]
		public virtual MethodInfo MakeGenericMethod(params Type[] typeArguments)
		{
			throw new NotSupportedException(Environment.GetResourceString("NotSupported_SubclassOverride"));
		}

		// Token: 0x06004616 RID: 17942 RVA: 0x000FF1EC File Offset: 0x000FD3EC
		[__DynamicallyInvokable]
		public virtual Delegate CreateDelegate(Type delegateType)
		{
			throw new NotSupportedException(Environment.GetResourceString("NotSupported_SubclassOverride"));
		}

		// Token: 0x06004617 RID: 17943 RVA: 0x000FF1FD File Offset: 0x000FD3FD
		[__DynamicallyInvokable]
		public virtual Delegate CreateDelegate(Type delegateType, object target)
		{
			throw new NotSupportedException(Environment.GetResourceString("NotSupported_SubclassOverride"));
		}

		// Token: 0x06004618 RID: 17944 RVA: 0x000FF20E File Offset: 0x000FD40E
		Type _MethodInfo.GetType()
		{
			return base.GetType();
		}

		// Token: 0x06004619 RID: 17945 RVA: 0x000FF216 File Offset: 0x000FD416
		void _MethodInfo.GetTypeInfoCount(out uint pcTInfo)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600461A RID: 17946 RVA: 0x000FF21D File Offset: 0x000FD41D
		void _MethodInfo.GetTypeInfo(uint iTInfo, uint lcid, IntPtr ppTInfo)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600461B RID: 17947 RVA: 0x000FF224 File Offset: 0x000FD424
		void _MethodInfo.GetIDsOfNames([In] ref Guid riid, IntPtr rgszNames, uint cNames, uint lcid, IntPtr rgDispId)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600461C RID: 17948 RVA: 0x000FF22B File Offset: 0x000FD42B
		void _MethodInfo.Invoke(uint dispIdMember, [In] ref Guid riid, uint lcid, short wFlags, IntPtr pDispParams, IntPtr pVarResult, IntPtr pExcepInfo, IntPtr puArgErr)
		{
			throw new NotImplementedException();
		}
	}
}
