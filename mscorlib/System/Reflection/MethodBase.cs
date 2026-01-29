using System;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using System.Text;
using System.Threading;

namespace System.Reflection
{
	// Token: 0x020005D9 RID: 1497
	[ClassInterface(ClassInterfaceType.None)]
	[ComDefaultInterface(typeof(_MethodBase))]
	[ComVisible(true)]
	[__DynamicallyInvokable]
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	[Serializable]
	public abstract class MethodBase : MemberInfo, _MethodBase
	{
		// Token: 0x060045C9 RID: 17865 RVA: 0x000FEC70 File Offset: 0x000FCE70
		[__DynamicallyInvokable]
		public static MethodBase GetMethodFromHandle(RuntimeMethodHandle handle)
		{
			if (handle.IsNullHandle())
			{
				throw new ArgumentException(Environment.GetResourceString("Argument_InvalidHandle"));
			}
			MethodBase methodBase = RuntimeType.GetMethodBase(handle.GetMethodInfo());
			Type declaringType = methodBase.DeclaringType;
			if (declaringType != null && declaringType.IsGenericType)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Environment.GetResourceString("Argument_MethodDeclaringTypeGeneric"), methodBase, declaringType.GetGenericTypeDefinition()));
			}
			return methodBase;
		}

		// Token: 0x060045CA RID: 17866 RVA: 0x000FECDD File Offset: 0x000FCEDD
		[ComVisible(false)]
		[__DynamicallyInvokable]
		public static MethodBase GetMethodFromHandle(RuntimeMethodHandle handle, RuntimeTypeHandle declaringType)
		{
			if (handle.IsNullHandle())
			{
				throw new ArgumentException(Environment.GetResourceString("Argument_InvalidHandle"));
			}
			return RuntimeType.GetMethodBase(declaringType.GetRuntimeType(), handle.GetMethodInfo());
		}

		// Token: 0x060045CB RID: 17867 RVA: 0x000FED0C File Offset: 0x000FCF0C
		[MethodImpl(MethodImplOptions.NoInlining)]
		public static MethodBase GetCurrentMethod()
		{
			StackCrawlMark stackCrawlMark = StackCrawlMark.LookForMyCaller;
			return RuntimeMethodInfo.InternalGetCurrentMethod(ref stackCrawlMark);
		}

		// Token: 0x060045CD RID: 17869 RVA: 0x000FED2C File Offset: 0x000FCF2C
		[__DynamicallyInvokable]
		public static bool operator ==(MethodBase left, MethodBase right)
		{
			if (left == right)
			{
				return true;
			}
			if (left == null || right == null)
			{
				return false;
			}
			MethodInfo left2;
			MethodInfo right2;
			if ((left2 = (left as MethodInfo)) != null && (right2 = (right as MethodInfo)) != null)
			{
				return left2 == right2;
			}
			ConstructorInfo left3;
			ConstructorInfo right3;
			return (left3 = (left as ConstructorInfo)) != null && (right3 = (right as ConstructorInfo)) != null && left3 == right3;
		}

		// Token: 0x060045CE RID: 17870 RVA: 0x000FED98 File Offset: 0x000FCF98
		[__DynamicallyInvokable]
		public static bool operator !=(MethodBase left, MethodBase right)
		{
			return !(left == right);
		}

		// Token: 0x060045CF RID: 17871 RVA: 0x000FEDA4 File Offset: 0x000FCFA4
		[__DynamicallyInvokable]
		public override bool Equals(object obj)
		{
			return base.Equals(obj);
		}

		// Token: 0x060045D0 RID: 17872 RVA: 0x000FEDAD File Offset: 0x000FCFAD
		[__DynamicallyInvokable]
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x060045D1 RID: 17873 RVA: 0x000FEDB8 File Offset: 0x000FCFB8
		[SecurityCritical]
		private IntPtr GetMethodDesc()
		{
			return this.MethodHandle.Value;
		}

		// Token: 0x17000AA3 RID: 2723
		// (get) Token: 0x060045D2 RID: 17874 RVA: 0x000FEDD3 File Offset: 0x000FCFD3
		internal virtual bool IsDynamicallyInvokable
		{
			[__DynamicallyInvokable]
			get
			{
				return true;
			}
		}

		// Token: 0x060045D3 RID: 17875 RVA: 0x000FEDD6 File Offset: 0x000FCFD6
		internal virtual ParameterInfo[] GetParametersNoCopy()
		{
			return this.GetParameters();
		}

		// Token: 0x060045D4 RID: 17876
		[__DynamicallyInvokable]
		public abstract ParameterInfo[] GetParameters();

		// Token: 0x17000AA4 RID: 2724
		// (get) Token: 0x060045D5 RID: 17877 RVA: 0x000FEDDE File Offset: 0x000FCFDE
		[__DynamicallyInvokable]
		public virtual MethodImplAttributes MethodImplementationFlags
		{
			[__DynamicallyInvokable]
			get
			{
				return this.GetMethodImplementationFlags();
			}
		}

		// Token: 0x060045D6 RID: 17878
		public abstract MethodImplAttributes GetMethodImplementationFlags();

		// Token: 0x17000AA5 RID: 2725
		// (get) Token: 0x060045D7 RID: 17879
		[__DynamicallyInvokable]
		public abstract RuntimeMethodHandle MethodHandle { [__DynamicallyInvokable] get; }

		// Token: 0x17000AA6 RID: 2726
		// (get) Token: 0x060045D8 RID: 17880
		[__DynamicallyInvokable]
		public abstract MethodAttributes Attributes { [__DynamicallyInvokable] get; }

		// Token: 0x060045D9 RID: 17881
		public abstract object Invoke(object obj, BindingFlags invokeAttr, Binder binder, object[] parameters, CultureInfo culture);

		// Token: 0x17000AA7 RID: 2727
		// (get) Token: 0x060045DA RID: 17882 RVA: 0x000FEDE6 File Offset: 0x000FCFE6
		[__DynamicallyInvokable]
		public virtual CallingConventions CallingConvention
		{
			[__DynamicallyInvokable]
			get
			{
				return CallingConventions.Standard;
			}
		}

		// Token: 0x060045DB RID: 17883 RVA: 0x000FEDE9 File Offset: 0x000FCFE9
		[ComVisible(true)]
		[__DynamicallyInvokable]
		public virtual Type[] GetGenericArguments()
		{
			throw new NotSupportedException(Environment.GetResourceString("NotSupported_SubclassOverride"));
		}

		// Token: 0x17000AA8 RID: 2728
		// (get) Token: 0x060045DC RID: 17884 RVA: 0x000FEDFA File Offset: 0x000FCFFA
		[__DynamicallyInvokable]
		public virtual bool IsGenericMethodDefinition
		{
			[__DynamicallyInvokable]
			get
			{
				return false;
			}
		}

		// Token: 0x17000AA9 RID: 2729
		// (get) Token: 0x060045DD RID: 17885 RVA: 0x000FEDFD File Offset: 0x000FCFFD
		[__DynamicallyInvokable]
		public virtual bool ContainsGenericParameters
		{
			[__DynamicallyInvokable]
			get
			{
				return false;
			}
		}

		// Token: 0x17000AAA RID: 2730
		// (get) Token: 0x060045DE RID: 17886 RVA: 0x000FEE00 File Offset: 0x000FD000
		[__DynamicallyInvokable]
		public virtual bool IsGenericMethod
		{
			[__DynamicallyInvokable]
			get
			{
				return false;
			}
		}

		// Token: 0x17000AAB RID: 2731
		// (get) Token: 0x060045DF RID: 17887 RVA: 0x000FEE03 File Offset: 0x000FD003
		public virtual bool IsSecurityCritical
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17000AAC RID: 2732
		// (get) Token: 0x060045E0 RID: 17888 RVA: 0x000FEE0A File Offset: 0x000FD00A
		public virtual bool IsSecuritySafeCritical
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17000AAD RID: 2733
		// (get) Token: 0x060045E1 RID: 17889 RVA: 0x000FEE11 File Offset: 0x000FD011
		public virtual bool IsSecurityTransparent
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x060045E2 RID: 17890 RVA: 0x000FEE18 File Offset: 0x000FD018
		[DebuggerStepThrough]
		[DebuggerHidden]
		[__DynamicallyInvokable]
		public object Invoke(object obj, object[] parameters)
		{
			return this.Invoke(obj, BindingFlags.Default, null, parameters, null);
		}

		// Token: 0x17000AAE RID: 2734
		// (get) Token: 0x060045E3 RID: 17891 RVA: 0x000FEE25 File Offset: 0x000FD025
		[__DynamicallyInvokable]
		public bool IsPublic
		{
			[__DynamicallyInvokable]
			get
			{
				return (this.Attributes & MethodAttributes.MemberAccessMask) == MethodAttributes.Public;
			}
		}

		// Token: 0x17000AAF RID: 2735
		// (get) Token: 0x060045E4 RID: 17892 RVA: 0x000FEE32 File Offset: 0x000FD032
		[__DynamicallyInvokable]
		public bool IsPrivate
		{
			[__DynamicallyInvokable]
			get
			{
				return (this.Attributes & MethodAttributes.MemberAccessMask) == MethodAttributes.Private;
			}
		}

		// Token: 0x17000AB0 RID: 2736
		// (get) Token: 0x060045E5 RID: 17893 RVA: 0x000FEE3F File Offset: 0x000FD03F
		[__DynamicallyInvokable]
		public bool IsFamily
		{
			[__DynamicallyInvokable]
			get
			{
				return (this.Attributes & MethodAttributes.MemberAccessMask) == MethodAttributes.Family;
			}
		}

		// Token: 0x17000AB1 RID: 2737
		// (get) Token: 0x060045E6 RID: 17894 RVA: 0x000FEE4C File Offset: 0x000FD04C
		[__DynamicallyInvokable]
		public bool IsAssembly
		{
			[__DynamicallyInvokable]
			get
			{
				return (this.Attributes & MethodAttributes.MemberAccessMask) == MethodAttributes.Assembly;
			}
		}

		// Token: 0x17000AB2 RID: 2738
		// (get) Token: 0x060045E7 RID: 17895 RVA: 0x000FEE59 File Offset: 0x000FD059
		[__DynamicallyInvokable]
		public bool IsFamilyAndAssembly
		{
			[__DynamicallyInvokable]
			get
			{
				return (this.Attributes & MethodAttributes.MemberAccessMask) == MethodAttributes.FamANDAssem;
			}
		}

		// Token: 0x17000AB3 RID: 2739
		// (get) Token: 0x060045E8 RID: 17896 RVA: 0x000FEE66 File Offset: 0x000FD066
		[__DynamicallyInvokable]
		public bool IsFamilyOrAssembly
		{
			[__DynamicallyInvokable]
			get
			{
				return (this.Attributes & MethodAttributes.MemberAccessMask) == MethodAttributes.FamORAssem;
			}
		}

		// Token: 0x17000AB4 RID: 2740
		// (get) Token: 0x060045E9 RID: 17897 RVA: 0x000FEE73 File Offset: 0x000FD073
		[__DynamicallyInvokable]
		public bool IsStatic
		{
			[__DynamicallyInvokable]
			get
			{
				return (this.Attributes & MethodAttributes.Static) > MethodAttributes.PrivateScope;
			}
		}

		// Token: 0x17000AB5 RID: 2741
		// (get) Token: 0x060045EA RID: 17898 RVA: 0x000FEE81 File Offset: 0x000FD081
		[__DynamicallyInvokable]
		public bool IsFinal
		{
			[__DynamicallyInvokable]
			get
			{
				return (this.Attributes & MethodAttributes.Final) > MethodAttributes.PrivateScope;
			}
		}

		// Token: 0x17000AB6 RID: 2742
		// (get) Token: 0x060045EB RID: 17899 RVA: 0x000FEE8F File Offset: 0x000FD08F
		[__DynamicallyInvokable]
		public bool IsVirtual
		{
			[__DynamicallyInvokable]
			get
			{
				return (this.Attributes & MethodAttributes.Virtual) > MethodAttributes.PrivateScope;
			}
		}

		// Token: 0x17000AB7 RID: 2743
		// (get) Token: 0x060045EC RID: 17900 RVA: 0x000FEE9D File Offset: 0x000FD09D
		[__DynamicallyInvokable]
		public bool IsHideBySig
		{
			[__DynamicallyInvokable]
			get
			{
				return (this.Attributes & MethodAttributes.HideBySig) > MethodAttributes.PrivateScope;
			}
		}

		// Token: 0x17000AB8 RID: 2744
		// (get) Token: 0x060045ED RID: 17901 RVA: 0x000FEEAE File Offset: 0x000FD0AE
		[__DynamicallyInvokable]
		public bool IsAbstract
		{
			[__DynamicallyInvokable]
			get
			{
				return (this.Attributes & MethodAttributes.Abstract) > MethodAttributes.PrivateScope;
			}
		}

		// Token: 0x17000AB9 RID: 2745
		// (get) Token: 0x060045EE RID: 17902 RVA: 0x000FEEBF File Offset: 0x000FD0BF
		[__DynamicallyInvokable]
		public bool IsSpecialName
		{
			[__DynamicallyInvokable]
			get
			{
				return (this.Attributes & MethodAttributes.SpecialName) > MethodAttributes.PrivateScope;
			}
		}

		// Token: 0x17000ABA RID: 2746
		// (get) Token: 0x060045EF RID: 17903 RVA: 0x000FEED0 File Offset: 0x000FD0D0
		[ComVisible(true)]
		[__DynamicallyInvokable]
		public bool IsConstructor
		{
			[__DynamicallyInvokable]
			get
			{
				return this is ConstructorInfo && !this.IsStatic && (this.Attributes & MethodAttributes.RTSpecialName) == MethodAttributes.RTSpecialName;
			}
		}

		// Token: 0x060045F0 RID: 17904 RVA: 0x000FEEF7 File Offset: 0x000FD0F7
		[SecuritySafeCritical]
		[ReflectionPermission(SecurityAction.Demand, Flags = ReflectionPermissionFlag.MemberAccess)]
		public virtual MethodBody GetMethodBody()
		{
			throw new InvalidOperationException();
		}

		// Token: 0x060045F1 RID: 17905 RVA: 0x000FEF00 File Offset: 0x000FD100
		internal static string ConstructParameters(Type[] parameterTypes, CallingConventions callingConvention, bool serialization)
		{
			StringBuilder stringBuilder = new StringBuilder();
			string value = "";
			foreach (Type type in parameterTypes)
			{
				stringBuilder.Append(value);
				string text = type.FormatTypeName(serialization);
				if (type.IsByRef && !serialization)
				{
					stringBuilder.Append(text.TrimEnd(new char[]
					{
						'&'
					}));
					stringBuilder.Append(" ByRef");
				}
				else
				{
					stringBuilder.Append(text);
				}
				value = ", ";
			}
			if ((callingConvention & CallingConventions.VarArgs) == CallingConventions.VarArgs)
			{
				stringBuilder.Append(value);
				stringBuilder.Append("...");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x17000ABB RID: 2747
		// (get) Token: 0x060045F2 RID: 17906 RVA: 0x000FEF9D File Offset: 0x000FD19D
		internal string FullName
		{
			get
			{
				return string.Format("{0}.{1}", this.DeclaringType.FullName, this.FormatNameAndSig());
			}
		}

		// Token: 0x060045F3 RID: 17907 RVA: 0x000FEFBA File Offset: 0x000FD1BA
		internal string FormatNameAndSig()
		{
			return this.FormatNameAndSig(false);
		}

		// Token: 0x060045F4 RID: 17908 RVA: 0x000FEFC4 File Offset: 0x000FD1C4
		internal virtual string FormatNameAndSig(bool serialization)
		{
			StringBuilder stringBuilder = new StringBuilder(this.Name);
			stringBuilder.Append("(");
			stringBuilder.Append(MethodBase.ConstructParameters(this.GetParameterTypes(), this.CallingConvention, serialization));
			stringBuilder.Append(")");
			return stringBuilder.ToString();
		}

		// Token: 0x060045F5 RID: 17909 RVA: 0x000FF014 File Offset: 0x000FD214
		internal virtual Type[] GetParameterTypes()
		{
			ParameterInfo[] parametersNoCopy = this.GetParametersNoCopy();
			Type[] array = new Type[parametersNoCopy.Length];
			for (int i = 0; i < parametersNoCopy.Length; i++)
			{
				array[i] = parametersNoCopy[i].ParameterType;
			}
			return array;
		}

		// Token: 0x060045F6 RID: 17910 RVA: 0x000FF04C File Offset: 0x000FD24C
		[SecuritySafeCritical]
		internal object[] CheckArguments(object[] parameters, Binder binder, BindingFlags invokeAttr, CultureInfo culture, Signature sig)
		{
			object[] array = new object[parameters.Length];
			ParameterInfo[] array2 = null;
			for (int i = 0; i < parameters.Length; i++)
			{
				object obj = parameters[i];
				RuntimeType runtimeType = sig.Arguments[i];
				if (obj == Type.Missing)
				{
					if (array2 == null)
					{
						array2 = this.GetParametersNoCopy();
					}
					if (array2[i].DefaultValue == DBNull.Value)
					{
						throw new ArgumentException(Environment.GetResourceString("Arg_VarMissNull"), "parameters");
					}
					obj = array2[i].DefaultValue;
				}
				array[i] = runtimeType.CheckValue(obj, binder, culture, invokeAttr);
			}
			return array;
		}

		// Token: 0x060045F7 RID: 17911 RVA: 0x000FF0D0 File Offset: 0x000FD2D0
		Type _MethodBase.GetType()
		{
			return base.GetType();
		}

		// Token: 0x17000ABC RID: 2748
		// (get) Token: 0x060045F8 RID: 17912 RVA: 0x000FF0D8 File Offset: 0x000FD2D8
		bool _MethodBase.IsPublic
		{
			get
			{
				return this.IsPublic;
			}
		}

		// Token: 0x17000ABD RID: 2749
		// (get) Token: 0x060045F9 RID: 17913 RVA: 0x000FF0E0 File Offset: 0x000FD2E0
		bool _MethodBase.IsPrivate
		{
			get
			{
				return this.IsPrivate;
			}
		}

		// Token: 0x17000ABE RID: 2750
		// (get) Token: 0x060045FA RID: 17914 RVA: 0x000FF0E8 File Offset: 0x000FD2E8
		bool _MethodBase.IsFamily
		{
			get
			{
				return this.IsFamily;
			}
		}

		// Token: 0x17000ABF RID: 2751
		// (get) Token: 0x060045FB RID: 17915 RVA: 0x000FF0F0 File Offset: 0x000FD2F0
		bool _MethodBase.IsAssembly
		{
			get
			{
				return this.IsAssembly;
			}
		}

		// Token: 0x17000AC0 RID: 2752
		// (get) Token: 0x060045FC RID: 17916 RVA: 0x000FF0F8 File Offset: 0x000FD2F8
		bool _MethodBase.IsFamilyAndAssembly
		{
			get
			{
				return this.IsFamilyAndAssembly;
			}
		}

		// Token: 0x17000AC1 RID: 2753
		// (get) Token: 0x060045FD RID: 17917 RVA: 0x000FF100 File Offset: 0x000FD300
		bool _MethodBase.IsFamilyOrAssembly
		{
			get
			{
				return this.IsFamilyOrAssembly;
			}
		}

		// Token: 0x17000AC2 RID: 2754
		// (get) Token: 0x060045FE RID: 17918 RVA: 0x000FF108 File Offset: 0x000FD308
		bool _MethodBase.IsStatic
		{
			get
			{
				return this.IsStatic;
			}
		}

		// Token: 0x17000AC3 RID: 2755
		// (get) Token: 0x060045FF RID: 17919 RVA: 0x000FF110 File Offset: 0x000FD310
		bool _MethodBase.IsFinal
		{
			get
			{
				return this.IsFinal;
			}
		}

		// Token: 0x17000AC4 RID: 2756
		// (get) Token: 0x06004600 RID: 17920 RVA: 0x000FF118 File Offset: 0x000FD318
		bool _MethodBase.IsVirtual
		{
			get
			{
				return this.IsVirtual;
			}
		}

		// Token: 0x17000AC5 RID: 2757
		// (get) Token: 0x06004601 RID: 17921 RVA: 0x000FF120 File Offset: 0x000FD320
		bool _MethodBase.IsHideBySig
		{
			get
			{
				return this.IsHideBySig;
			}
		}

		// Token: 0x17000AC6 RID: 2758
		// (get) Token: 0x06004602 RID: 17922 RVA: 0x000FF128 File Offset: 0x000FD328
		bool _MethodBase.IsAbstract
		{
			get
			{
				return this.IsAbstract;
			}
		}

		// Token: 0x17000AC7 RID: 2759
		// (get) Token: 0x06004603 RID: 17923 RVA: 0x000FF130 File Offset: 0x000FD330
		bool _MethodBase.IsSpecialName
		{
			get
			{
				return this.IsSpecialName;
			}
		}

		// Token: 0x17000AC8 RID: 2760
		// (get) Token: 0x06004604 RID: 17924 RVA: 0x000FF138 File Offset: 0x000FD338
		bool _MethodBase.IsConstructor
		{
			get
			{
				return this.IsConstructor;
			}
		}

		// Token: 0x06004605 RID: 17925 RVA: 0x000FF140 File Offset: 0x000FD340
		void _MethodBase.GetTypeInfoCount(out uint pcTInfo)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06004606 RID: 17926 RVA: 0x000FF147 File Offset: 0x000FD347
		void _MethodBase.GetTypeInfo(uint iTInfo, uint lcid, IntPtr ppTInfo)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06004607 RID: 17927 RVA: 0x000FF14E File Offset: 0x000FD34E
		void _MethodBase.GetIDsOfNames([In] ref Guid riid, IntPtr rgszNames, uint cNames, uint lcid, IntPtr rgDispId)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06004608 RID: 17928 RVA: 0x000FF155 File Offset: 0x000FD355
		void _MethodBase.Invoke(uint dispIdMember, [In] ref Guid riid, uint lcid, short wFlags, IntPtr pDispParams, IntPtr pVarResult, IntPtr pExcepInfo, IntPtr puArgErr)
		{
			throw new NotImplementedException();
		}
	}
}
