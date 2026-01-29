using System;
using System.Globalization;

namespace System.Reflection.Emit
{
	// Token: 0x0200063C RID: 1596
	internal sealed class ConstructorOnTypeBuilderInstantiation : ConstructorInfo
	{
		// Token: 0x06004DB2 RID: 19890 RVA: 0x00117384 File Offset: 0x00115584
		internal static ConstructorInfo GetConstructor(ConstructorInfo Constructor, TypeBuilderInstantiation type)
		{
			return new ConstructorOnTypeBuilderInstantiation(Constructor, type);
		}

		// Token: 0x06004DB3 RID: 19891 RVA: 0x0011738D File Offset: 0x0011558D
		internal ConstructorOnTypeBuilderInstantiation(ConstructorInfo constructor, TypeBuilderInstantiation type)
		{
			this.m_ctor = constructor;
			this.m_type = type;
		}

		// Token: 0x06004DB4 RID: 19892 RVA: 0x001173A3 File Offset: 0x001155A3
		internal override Type[] GetParameterTypes()
		{
			return this.m_ctor.GetParameterTypes();
		}

		// Token: 0x06004DB5 RID: 19893 RVA: 0x001173B0 File Offset: 0x001155B0
		internal override Type GetReturnType()
		{
			return this.DeclaringType;
		}

		// Token: 0x17000C65 RID: 3173
		// (get) Token: 0x06004DB6 RID: 19894 RVA: 0x001173B8 File Offset: 0x001155B8
		public override MemberTypes MemberType
		{
			get
			{
				return this.m_ctor.MemberType;
			}
		}

		// Token: 0x17000C66 RID: 3174
		// (get) Token: 0x06004DB7 RID: 19895 RVA: 0x001173C5 File Offset: 0x001155C5
		public override string Name
		{
			get
			{
				return this.m_ctor.Name;
			}
		}

		// Token: 0x17000C67 RID: 3175
		// (get) Token: 0x06004DB8 RID: 19896 RVA: 0x001173D2 File Offset: 0x001155D2
		public override Type DeclaringType
		{
			get
			{
				return this.m_type;
			}
		}

		// Token: 0x17000C68 RID: 3176
		// (get) Token: 0x06004DB9 RID: 19897 RVA: 0x001173DA File Offset: 0x001155DA
		public override Type ReflectedType
		{
			get
			{
				return this.m_type;
			}
		}

		// Token: 0x06004DBA RID: 19898 RVA: 0x001173E2 File Offset: 0x001155E2
		public override object[] GetCustomAttributes(bool inherit)
		{
			return this.m_ctor.GetCustomAttributes(inherit);
		}

		// Token: 0x06004DBB RID: 19899 RVA: 0x001173F0 File Offset: 0x001155F0
		public override object[] GetCustomAttributes(Type attributeType, bool inherit)
		{
			return this.m_ctor.GetCustomAttributes(attributeType, inherit);
		}

		// Token: 0x06004DBC RID: 19900 RVA: 0x001173FF File Offset: 0x001155FF
		public override bool IsDefined(Type attributeType, bool inherit)
		{
			return this.m_ctor.IsDefined(attributeType, inherit);
		}

		// Token: 0x17000C69 RID: 3177
		// (get) Token: 0x06004DBD RID: 19901 RVA: 0x00117410 File Offset: 0x00115610
		internal int MetadataTokenInternal
		{
			get
			{
				ConstructorBuilder constructorBuilder = this.m_ctor as ConstructorBuilder;
				if (constructorBuilder != null)
				{
					return constructorBuilder.MetadataTokenInternal;
				}
				return this.m_ctor.MetadataToken;
			}
		}

		// Token: 0x17000C6A RID: 3178
		// (get) Token: 0x06004DBE RID: 19902 RVA: 0x00117444 File Offset: 0x00115644
		public override Module Module
		{
			get
			{
				return this.m_ctor.Module;
			}
		}

		// Token: 0x06004DBF RID: 19903 RVA: 0x00117451 File Offset: 0x00115651
		public new Type GetType()
		{
			return base.GetType();
		}

		// Token: 0x06004DC0 RID: 19904 RVA: 0x00117459 File Offset: 0x00115659
		public override ParameterInfo[] GetParameters()
		{
			return this.m_ctor.GetParameters();
		}

		// Token: 0x06004DC1 RID: 19905 RVA: 0x00117466 File Offset: 0x00115666
		public override MethodImplAttributes GetMethodImplementationFlags()
		{
			return this.m_ctor.GetMethodImplementationFlags();
		}

		// Token: 0x17000C6B RID: 3179
		// (get) Token: 0x06004DC2 RID: 19906 RVA: 0x00117473 File Offset: 0x00115673
		public override RuntimeMethodHandle MethodHandle
		{
			get
			{
				return this.m_ctor.MethodHandle;
			}
		}

		// Token: 0x17000C6C RID: 3180
		// (get) Token: 0x06004DC3 RID: 19907 RVA: 0x00117480 File Offset: 0x00115680
		public override MethodAttributes Attributes
		{
			get
			{
				return this.m_ctor.Attributes;
			}
		}

		// Token: 0x06004DC4 RID: 19908 RVA: 0x0011748D File Offset: 0x0011568D
		public override object Invoke(object obj, BindingFlags invokeAttr, Binder binder, object[] parameters, CultureInfo culture)
		{
			throw new NotSupportedException();
		}

		// Token: 0x17000C6D RID: 3181
		// (get) Token: 0x06004DC5 RID: 19909 RVA: 0x00117494 File Offset: 0x00115694
		public override CallingConventions CallingConvention
		{
			get
			{
				return this.m_ctor.CallingConvention;
			}
		}

		// Token: 0x06004DC6 RID: 19910 RVA: 0x001174A1 File Offset: 0x001156A1
		public override Type[] GetGenericArguments()
		{
			return this.m_ctor.GetGenericArguments();
		}

		// Token: 0x17000C6E RID: 3182
		// (get) Token: 0x06004DC7 RID: 19911 RVA: 0x001174AE File Offset: 0x001156AE
		public override bool IsGenericMethodDefinition
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000C6F RID: 3183
		// (get) Token: 0x06004DC8 RID: 19912 RVA: 0x001174B1 File Offset: 0x001156B1
		public override bool ContainsGenericParameters
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000C70 RID: 3184
		// (get) Token: 0x06004DC9 RID: 19913 RVA: 0x001174B4 File Offset: 0x001156B4
		public override bool IsGenericMethod
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06004DCA RID: 19914 RVA: 0x001174B7 File Offset: 0x001156B7
		public override object Invoke(BindingFlags invokeAttr, Binder binder, object[] parameters, CultureInfo culture)
		{
			throw new InvalidOperationException();
		}

		// Token: 0x0400211C RID: 8476
		internal ConstructorInfo m_ctor;

		// Token: 0x0400211D RID: 8477
		private TypeBuilderInstantiation m_type;
	}
}
