using System;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;

namespace System.Reflection
{
	// Token: 0x020005B8 RID: 1464
	[ClassInterface(ClassInterfaceType.None)]
	[ComDefaultInterface(typeof(_FieldInfo))]
	[ComVisible(true)]
	[__DynamicallyInvokable]
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	[Serializable]
	public abstract class FieldInfo : MemberInfo, _FieldInfo
	{
		// Token: 0x060044BF RID: 17599 RVA: 0x000FCCF4 File Offset: 0x000FAEF4
		[__DynamicallyInvokable]
		public static FieldInfo GetFieldFromHandle(RuntimeFieldHandle handle)
		{
			if (handle.IsNullHandle())
			{
				throw new ArgumentException(Environment.GetResourceString("Argument_InvalidHandle"));
			}
			FieldInfo fieldInfo = RuntimeType.GetFieldInfo(handle.GetRuntimeFieldInfo());
			Type declaringType = fieldInfo.DeclaringType;
			if (declaringType != null && declaringType.IsGenericType)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Environment.GetResourceString("Argument_FieldDeclaringTypeGeneric"), fieldInfo.Name, declaringType.GetGenericTypeDefinition()));
			}
			return fieldInfo;
		}

		// Token: 0x060044C0 RID: 17600 RVA: 0x000FCD66 File Offset: 0x000FAF66
		[ComVisible(false)]
		[__DynamicallyInvokable]
		public static FieldInfo GetFieldFromHandle(RuntimeFieldHandle handle, RuntimeTypeHandle declaringType)
		{
			if (handle.IsNullHandle())
			{
				throw new ArgumentException(Environment.GetResourceString("Argument_InvalidHandle"));
			}
			return RuntimeType.GetFieldInfo(declaringType.GetRuntimeType(), handle.GetRuntimeFieldInfo());
		}

		// Token: 0x060044C2 RID: 17602 RVA: 0x000FCD9C File Offset: 0x000FAF9C
		[__DynamicallyInvokable]
		public static bool operator ==(FieldInfo left, FieldInfo right)
		{
			return left == right || (left != null && right != null && !(left is RuntimeFieldInfo) && !(right is RuntimeFieldInfo) && left.Equals(right));
		}

		// Token: 0x060044C3 RID: 17603 RVA: 0x000FCDC3 File Offset: 0x000FAFC3
		[__DynamicallyInvokable]
		public static bool operator !=(FieldInfo left, FieldInfo right)
		{
			return !(left == right);
		}

		// Token: 0x060044C4 RID: 17604 RVA: 0x000FCDCF File Offset: 0x000FAFCF
		[__DynamicallyInvokable]
		public override bool Equals(object obj)
		{
			return base.Equals(obj);
		}

		// Token: 0x060044C5 RID: 17605 RVA: 0x000FCDD8 File Offset: 0x000FAFD8
		[__DynamicallyInvokable]
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x17000A58 RID: 2648
		// (get) Token: 0x060044C6 RID: 17606 RVA: 0x000FCDE0 File Offset: 0x000FAFE0
		public override MemberTypes MemberType
		{
			get
			{
				return MemberTypes.Field;
			}
		}

		// Token: 0x060044C7 RID: 17607 RVA: 0x000FCDE3 File Offset: 0x000FAFE3
		public virtual Type[] GetRequiredCustomModifiers()
		{
			throw new NotImplementedException();
		}

		// Token: 0x060044C8 RID: 17608 RVA: 0x000FCDEA File Offset: 0x000FAFEA
		public virtual Type[] GetOptionalCustomModifiers()
		{
			throw new NotImplementedException();
		}

		// Token: 0x060044C9 RID: 17609 RVA: 0x000FCDF1 File Offset: 0x000FAFF1
		[CLSCompliant(false)]
		public virtual void SetValueDirect(TypedReference obj, object value)
		{
			throw new NotSupportedException(Environment.GetResourceString("NotSupported_AbstractNonCLS"));
		}

		// Token: 0x060044CA RID: 17610 RVA: 0x000FCE02 File Offset: 0x000FB002
		[CLSCompliant(false)]
		public virtual object GetValueDirect(TypedReference obj)
		{
			throw new NotSupportedException(Environment.GetResourceString("NotSupported_AbstractNonCLS"));
		}

		// Token: 0x17000A59 RID: 2649
		// (get) Token: 0x060044CB RID: 17611
		[__DynamicallyInvokable]
		public abstract RuntimeFieldHandle FieldHandle { [__DynamicallyInvokable] get; }

		// Token: 0x17000A5A RID: 2650
		// (get) Token: 0x060044CC RID: 17612
		[__DynamicallyInvokable]
		public abstract Type FieldType { [__DynamicallyInvokable] get; }

		// Token: 0x060044CD RID: 17613
		[__DynamicallyInvokable]
		public abstract object GetValue(object obj);

		// Token: 0x060044CE RID: 17614 RVA: 0x000FCE13 File Offset: 0x000FB013
		public virtual object GetRawConstantValue()
		{
			throw new NotSupportedException(Environment.GetResourceString("NotSupported_AbstractNonCLS"));
		}

		// Token: 0x060044CF RID: 17615
		public abstract void SetValue(object obj, object value, BindingFlags invokeAttr, Binder binder, CultureInfo culture);

		// Token: 0x17000A5B RID: 2651
		// (get) Token: 0x060044D0 RID: 17616
		[__DynamicallyInvokable]
		public abstract FieldAttributes Attributes { [__DynamicallyInvokable] get; }

		// Token: 0x060044D1 RID: 17617 RVA: 0x000FCE24 File Offset: 0x000FB024
		[DebuggerStepThrough]
		[DebuggerHidden]
		[__DynamicallyInvokable]
		public void SetValue(object obj, object value)
		{
			this.SetValue(obj, value, BindingFlags.Default, Type.DefaultBinder, null);
		}

		// Token: 0x17000A5C RID: 2652
		// (get) Token: 0x060044D2 RID: 17618 RVA: 0x000FCE35 File Offset: 0x000FB035
		[__DynamicallyInvokable]
		public bool IsPublic
		{
			[__DynamicallyInvokable]
			get
			{
				return (this.Attributes & FieldAttributes.FieldAccessMask) == FieldAttributes.Public;
			}
		}

		// Token: 0x17000A5D RID: 2653
		// (get) Token: 0x060044D3 RID: 17619 RVA: 0x000FCE42 File Offset: 0x000FB042
		[__DynamicallyInvokable]
		public bool IsPrivate
		{
			[__DynamicallyInvokable]
			get
			{
				return (this.Attributes & FieldAttributes.FieldAccessMask) == FieldAttributes.Private;
			}
		}

		// Token: 0x17000A5E RID: 2654
		// (get) Token: 0x060044D4 RID: 17620 RVA: 0x000FCE4F File Offset: 0x000FB04F
		[__DynamicallyInvokable]
		public bool IsFamily
		{
			[__DynamicallyInvokable]
			get
			{
				return (this.Attributes & FieldAttributes.FieldAccessMask) == FieldAttributes.Family;
			}
		}

		// Token: 0x17000A5F RID: 2655
		// (get) Token: 0x060044D5 RID: 17621 RVA: 0x000FCE5C File Offset: 0x000FB05C
		[__DynamicallyInvokable]
		public bool IsAssembly
		{
			[__DynamicallyInvokable]
			get
			{
				return (this.Attributes & FieldAttributes.FieldAccessMask) == FieldAttributes.Assembly;
			}
		}

		// Token: 0x17000A60 RID: 2656
		// (get) Token: 0x060044D6 RID: 17622 RVA: 0x000FCE69 File Offset: 0x000FB069
		[__DynamicallyInvokable]
		public bool IsFamilyAndAssembly
		{
			[__DynamicallyInvokable]
			get
			{
				return (this.Attributes & FieldAttributes.FieldAccessMask) == FieldAttributes.FamANDAssem;
			}
		}

		// Token: 0x17000A61 RID: 2657
		// (get) Token: 0x060044D7 RID: 17623 RVA: 0x000FCE76 File Offset: 0x000FB076
		[__DynamicallyInvokable]
		public bool IsFamilyOrAssembly
		{
			[__DynamicallyInvokable]
			get
			{
				return (this.Attributes & FieldAttributes.FieldAccessMask) == FieldAttributes.FamORAssem;
			}
		}

		// Token: 0x17000A62 RID: 2658
		// (get) Token: 0x060044D8 RID: 17624 RVA: 0x000FCE83 File Offset: 0x000FB083
		[__DynamicallyInvokable]
		public bool IsStatic
		{
			[__DynamicallyInvokable]
			get
			{
				return (this.Attributes & FieldAttributes.Static) > FieldAttributes.PrivateScope;
			}
		}

		// Token: 0x17000A63 RID: 2659
		// (get) Token: 0x060044D9 RID: 17625 RVA: 0x000FCE91 File Offset: 0x000FB091
		[__DynamicallyInvokable]
		public bool IsInitOnly
		{
			[__DynamicallyInvokable]
			get
			{
				return (this.Attributes & FieldAttributes.InitOnly) > FieldAttributes.PrivateScope;
			}
		}

		// Token: 0x17000A64 RID: 2660
		// (get) Token: 0x060044DA RID: 17626 RVA: 0x000FCE9F File Offset: 0x000FB09F
		[__DynamicallyInvokable]
		public bool IsLiteral
		{
			[__DynamicallyInvokable]
			get
			{
				return (this.Attributes & FieldAttributes.Literal) > FieldAttributes.PrivateScope;
			}
		}

		// Token: 0x17000A65 RID: 2661
		// (get) Token: 0x060044DB RID: 17627 RVA: 0x000FCEAD File Offset: 0x000FB0AD
		public bool IsNotSerialized
		{
			get
			{
				return (this.Attributes & FieldAttributes.NotSerialized) > FieldAttributes.PrivateScope;
			}
		}

		// Token: 0x17000A66 RID: 2662
		// (get) Token: 0x060044DC RID: 17628 RVA: 0x000FCEBE File Offset: 0x000FB0BE
		[__DynamicallyInvokable]
		public bool IsSpecialName
		{
			[__DynamicallyInvokable]
			get
			{
				return (this.Attributes & FieldAttributes.SpecialName) > FieldAttributes.PrivateScope;
			}
		}

		// Token: 0x17000A67 RID: 2663
		// (get) Token: 0x060044DD RID: 17629 RVA: 0x000FCECF File Offset: 0x000FB0CF
		public bool IsPinvokeImpl
		{
			get
			{
				return (this.Attributes & FieldAttributes.PinvokeImpl) > FieldAttributes.PrivateScope;
			}
		}

		// Token: 0x17000A68 RID: 2664
		// (get) Token: 0x060044DE RID: 17630 RVA: 0x000FCEE0 File Offset: 0x000FB0E0
		public virtual bool IsSecurityCritical
		{
			get
			{
				return this.FieldHandle.IsSecurityCritical();
			}
		}

		// Token: 0x17000A69 RID: 2665
		// (get) Token: 0x060044DF RID: 17631 RVA: 0x000FCEFC File Offset: 0x000FB0FC
		public virtual bool IsSecuritySafeCritical
		{
			get
			{
				return this.FieldHandle.IsSecuritySafeCritical();
			}
		}

		// Token: 0x17000A6A RID: 2666
		// (get) Token: 0x060044E0 RID: 17632 RVA: 0x000FCF18 File Offset: 0x000FB118
		public virtual bool IsSecurityTransparent
		{
			get
			{
				return this.FieldHandle.IsSecurityTransparent();
			}
		}

		// Token: 0x060044E1 RID: 17633 RVA: 0x000FCF33 File Offset: 0x000FB133
		Type _FieldInfo.GetType()
		{
			return base.GetType();
		}

		// Token: 0x060044E2 RID: 17634 RVA: 0x000FCF3B File Offset: 0x000FB13B
		void _FieldInfo.GetTypeInfoCount(out uint pcTInfo)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060044E3 RID: 17635 RVA: 0x000FCF42 File Offset: 0x000FB142
		void _FieldInfo.GetTypeInfo(uint iTInfo, uint lcid, IntPtr ppTInfo)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060044E4 RID: 17636 RVA: 0x000FCF49 File Offset: 0x000FB149
		void _FieldInfo.GetIDsOfNames([In] ref Guid riid, IntPtr rgszNames, uint cNames, uint lcid, IntPtr rgDispId)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060044E5 RID: 17637 RVA: 0x000FCF50 File Offset: 0x000FB150
		void _FieldInfo.Invoke(uint dispIdMember, [In] ref Guid riid, uint lcid, short wFlags, IntPtr pDispParams, IntPtr pVarResult, IntPtr pExcepInfo, IntPtr puArgErr)
		{
			throw new NotImplementedException();
		}
	}
}
