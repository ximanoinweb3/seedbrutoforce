using System;
using System.Globalization;

namespace System.Reflection.Emit
{
	// Token: 0x0200063B RID: 1595
	internal sealed class MethodOnTypeBuilderInstantiation : MethodInfo
	{
		// Token: 0x06004D95 RID: 19861 RVA: 0x001171F2 File Offset: 0x001153F2
		internal static MethodInfo GetMethod(MethodInfo method, TypeBuilderInstantiation type)
		{
			return new MethodOnTypeBuilderInstantiation(method, type);
		}

		// Token: 0x06004D96 RID: 19862 RVA: 0x001171FB File Offset: 0x001153FB
		internal MethodOnTypeBuilderInstantiation(MethodInfo method, TypeBuilderInstantiation type)
		{
			this.m_method = method;
			this.m_type = type;
		}

		// Token: 0x06004D97 RID: 19863 RVA: 0x00117211 File Offset: 0x00115411
		internal override Type[] GetParameterTypes()
		{
			return this.m_method.GetParameterTypes();
		}

		// Token: 0x17000C56 RID: 3158
		// (get) Token: 0x06004D98 RID: 19864 RVA: 0x0011721E File Offset: 0x0011541E
		public override MemberTypes MemberType
		{
			get
			{
				return this.m_method.MemberType;
			}
		}

		// Token: 0x17000C57 RID: 3159
		// (get) Token: 0x06004D99 RID: 19865 RVA: 0x0011722B File Offset: 0x0011542B
		public override string Name
		{
			get
			{
				return this.m_method.Name;
			}
		}

		// Token: 0x17000C58 RID: 3160
		// (get) Token: 0x06004D9A RID: 19866 RVA: 0x00117238 File Offset: 0x00115438
		public override Type DeclaringType
		{
			get
			{
				return this.m_type;
			}
		}

		// Token: 0x17000C59 RID: 3161
		// (get) Token: 0x06004D9B RID: 19867 RVA: 0x00117240 File Offset: 0x00115440
		public override Type ReflectedType
		{
			get
			{
				return this.m_type;
			}
		}

		// Token: 0x06004D9C RID: 19868 RVA: 0x00117248 File Offset: 0x00115448
		public override object[] GetCustomAttributes(bool inherit)
		{
			return this.m_method.GetCustomAttributes(inherit);
		}

		// Token: 0x06004D9D RID: 19869 RVA: 0x00117256 File Offset: 0x00115456
		public override object[] GetCustomAttributes(Type attributeType, bool inherit)
		{
			return this.m_method.GetCustomAttributes(attributeType, inherit);
		}

		// Token: 0x06004D9E RID: 19870 RVA: 0x00117265 File Offset: 0x00115465
		public override bool IsDefined(Type attributeType, bool inherit)
		{
			return this.m_method.IsDefined(attributeType, inherit);
		}

		// Token: 0x17000C5A RID: 3162
		// (get) Token: 0x06004D9F RID: 19871 RVA: 0x00117274 File Offset: 0x00115474
		internal int MetadataTokenInternal
		{
			get
			{
				MethodBuilder methodBuilder = this.m_method as MethodBuilder;
				if (methodBuilder != null)
				{
					return methodBuilder.MetadataTokenInternal;
				}
				return this.m_method.MetadataToken;
			}
		}

		// Token: 0x17000C5B RID: 3163
		// (get) Token: 0x06004DA0 RID: 19872 RVA: 0x001172A8 File Offset: 0x001154A8
		public override Module Module
		{
			get
			{
				return this.m_method.Module;
			}
		}

		// Token: 0x06004DA1 RID: 19873 RVA: 0x001172B5 File Offset: 0x001154B5
		public new Type GetType()
		{
			return base.GetType();
		}

		// Token: 0x06004DA2 RID: 19874 RVA: 0x001172BD File Offset: 0x001154BD
		public override ParameterInfo[] GetParameters()
		{
			return this.m_method.GetParameters();
		}

		// Token: 0x06004DA3 RID: 19875 RVA: 0x001172CA File Offset: 0x001154CA
		public override MethodImplAttributes GetMethodImplementationFlags()
		{
			return this.m_method.GetMethodImplementationFlags();
		}

		// Token: 0x17000C5C RID: 3164
		// (get) Token: 0x06004DA4 RID: 19876 RVA: 0x001172D7 File Offset: 0x001154D7
		public override RuntimeMethodHandle MethodHandle
		{
			get
			{
				return this.m_method.MethodHandle;
			}
		}

		// Token: 0x17000C5D RID: 3165
		// (get) Token: 0x06004DA5 RID: 19877 RVA: 0x001172E4 File Offset: 0x001154E4
		public override MethodAttributes Attributes
		{
			get
			{
				return this.m_method.Attributes;
			}
		}

		// Token: 0x06004DA6 RID: 19878 RVA: 0x001172F1 File Offset: 0x001154F1
		public override object Invoke(object obj, BindingFlags invokeAttr, Binder binder, object[] parameters, CultureInfo culture)
		{
			throw new NotSupportedException();
		}

		// Token: 0x17000C5E RID: 3166
		// (get) Token: 0x06004DA7 RID: 19879 RVA: 0x001172F8 File Offset: 0x001154F8
		public override CallingConventions CallingConvention
		{
			get
			{
				return this.m_method.CallingConvention;
			}
		}

		// Token: 0x06004DA8 RID: 19880 RVA: 0x00117305 File Offset: 0x00115505
		public override Type[] GetGenericArguments()
		{
			return this.m_method.GetGenericArguments();
		}

		// Token: 0x06004DA9 RID: 19881 RVA: 0x00117312 File Offset: 0x00115512
		public override MethodInfo GetGenericMethodDefinition()
		{
			return this.m_method;
		}

		// Token: 0x17000C5F RID: 3167
		// (get) Token: 0x06004DAA RID: 19882 RVA: 0x0011731A File Offset: 0x0011551A
		public override bool IsGenericMethodDefinition
		{
			get
			{
				return this.m_method.IsGenericMethodDefinition;
			}
		}

		// Token: 0x17000C60 RID: 3168
		// (get) Token: 0x06004DAB RID: 19883 RVA: 0x00117327 File Offset: 0x00115527
		public override bool ContainsGenericParameters
		{
			get
			{
				return this.m_method.ContainsGenericParameters;
			}
		}

		// Token: 0x06004DAC RID: 19884 RVA: 0x00117334 File Offset: 0x00115534
		public override MethodInfo MakeGenericMethod(params Type[] typeArgs)
		{
			if (!this.IsGenericMethodDefinition)
			{
				throw new InvalidOperationException(Environment.GetResourceString("Arg_NotGenericMethodDefinition"));
			}
			return MethodBuilderInstantiation.MakeGenericMethod(this, typeArgs);
		}

		// Token: 0x17000C61 RID: 3169
		// (get) Token: 0x06004DAD RID: 19885 RVA: 0x00117355 File Offset: 0x00115555
		public override bool IsGenericMethod
		{
			get
			{
				return this.m_method.IsGenericMethod;
			}
		}

		// Token: 0x17000C62 RID: 3170
		// (get) Token: 0x06004DAE RID: 19886 RVA: 0x00117362 File Offset: 0x00115562
		public override Type ReturnType
		{
			get
			{
				return this.m_method.ReturnType;
			}
		}

		// Token: 0x17000C63 RID: 3171
		// (get) Token: 0x06004DAF RID: 19887 RVA: 0x0011736F File Offset: 0x0011556F
		public override ParameterInfo ReturnParameter
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x17000C64 RID: 3172
		// (get) Token: 0x06004DB0 RID: 19888 RVA: 0x00117376 File Offset: 0x00115576
		public override ICustomAttributeProvider ReturnTypeCustomAttributes
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x06004DB1 RID: 19889 RVA: 0x0011737D File Offset: 0x0011557D
		public override MethodInfo GetBaseDefinition()
		{
			throw new NotSupportedException();
		}

		// Token: 0x0400211A RID: 8474
		internal MethodInfo m_method;

		// Token: 0x0400211B RID: 8475
		private TypeBuilderInstantiation m_type;
	}
}
