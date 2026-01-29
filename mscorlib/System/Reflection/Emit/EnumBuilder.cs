using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;

namespace System.Reflection.Emit
{
	// Token: 0x02000639 RID: 1593
	[ClassInterface(ClassInterfaceType.None)]
	[ComDefaultInterface(typeof(_EnumBuilder))]
	[ComVisible(true)]
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	public sealed class EnumBuilder : TypeInfo, _EnumBuilder
	{
		// Token: 0x06004D4D RID: 19789 RVA: 0x00116D7C File Offset: 0x00114F7C
		public override bool IsAssignableFrom(TypeInfo typeInfo)
		{
			return !(typeInfo == null) && this.IsAssignableFrom(typeInfo.AsType());
		}

		// Token: 0x06004D4E RID: 19790 RVA: 0x00116D98 File Offset: 0x00114F98
		public FieldBuilder DefineLiteral(string literalName, object literalValue)
		{
			FieldBuilder fieldBuilder = this.m_typeBuilder.DefineField(literalName, this, FieldAttributes.FamANDAssem | FieldAttributes.Family | FieldAttributes.Static | FieldAttributes.Literal);
			fieldBuilder.SetConstant(literalValue);
			return fieldBuilder;
		}

		// Token: 0x06004D4F RID: 19791 RVA: 0x00116DBD File Offset: 0x00114FBD
		public TypeInfo CreateTypeInfo()
		{
			return this.m_typeBuilder.CreateTypeInfo();
		}

		// Token: 0x06004D50 RID: 19792 RVA: 0x00116DCA File Offset: 0x00114FCA
		public Type CreateType()
		{
			return this.m_typeBuilder.CreateType();
		}

		// Token: 0x17000C45 RID: 3141
		// (get) Token: 0x06004D51 RID: 19793 RVA: 0x00116DD7 File Offset: 0x00114FD7
		public TypeToken TypeToken
		{
			get
			{
				return this.m_typeBuilder.TypeToken;
			}
		}

		// Token: 0x17000C46 RID: 3142
		// (get) Token: 0x06004D52 RID: 19794 RVA: 0x00116DE4 File Offset: 0x00114FE4
		public FieldBuilder UnderlyingField
		{
			get
			{
				return this.m_underlyingField;
			}
		}

		// Token: 0x17000C47 RID: 3143
		// (get) Token: 0x06004D53 RID: 19795 RVA: 0x00116DEC File Offset: 0x00114FEC
		public override string Name
		{
			get
			{
				return this.m_typeBuilder.Name;
			}
		}

		// Token: 0x17000C48 RID: 3144
		// (get) Token: 0x06004D54 RID: 19796 RVA: 0x00116DF9 File Offset: 0x00114FF9
		public override Guid GUID
		{
			get
			{
				return this.m_typeBuilder.GUID;
			}
		}

		// Token: 0x06004D55 RID: 19797 RVA: 0x00116E08 File Offset: 0x00115008
		public override object InvokeMember(string name, BindingFlags invokeAttr, Binder binder, object target, object[] args, ParameterModifier[] modifiers, CultureInfo culture, string[] namedParameters)
		{
			return this.m_typeBuilder.InvokeMember(name, invokeAttr, binder, target, args, modifiers, culture, namedParameters);
		}

		// Token: 0x17000C49 RID: 3145
		// (get) Token: 0x06004D56 RID: 19798 RVA: 0x00116E2D File Offset: 0x0011502D
		public override Module Module
		{
			get
			{
				return this.m_typeBuilder.Module;
			}
		}

		// Token: 0x17000C4A RID: 3146
		// (get) Token: 0x06004D57 RID: 19799 RVA: 0x00116E3A File Offset: 0x0011503A
		public override Assembly Assembly
		{
			get
			{
				return this.m_typeBuilder.Assembly;
			}
		}

		// Token: 0x17000C4B RID: 3147
		// (get) Token: 0x06004D58 RID: 19800 RVA: 0x00116E47 File Offset: 0x00115047
		public override RuntimeTypeHandle TypeHandle
		{
			get
			{
				return this.m_typeBuilder.TypeHandle;
			}
		}

		// Token: 0x17000C4C RID: 3148
		// (get) Token: 0x06004D59 RID: 19801 RVA: 0x00116E54 File Offset: 0x00115054
		public override string FullName
		{
			get
			{
				return this.m_typeBuilder.FullName;
			}
		}

		// Token: 0x17000C4D RID: 3149
		// (get) Token: 0x06004D5A RID: 19802 RVA: 0x00116E61 File Offset: 0x00115061
		public override string AssemblyQualifiedName
		{
			get
			{
				return this.m_typeBuilder.AssemblyQualifiedName;
			}
		}

		// Token: 0x17000C4E RID: 3150
		// (get) Token: 0x06004D5B RID: 19803 RVA: 0x00116E6E File Offset: 0x0011506E
		public override string Namespace
		{
			get
			{
				return this.m_typeBuilder.Namespace;
			}
		}

		// Token: 0x17000C4F RID: 3151
		// (get) Token: 0x06004D5C RID: 19804 RVA: 0x00116E7B File Offset: 0x0011507B
		public override Type BaseType
		{
			get
			{
				return this.m_typeBuilder.BaseType;
			}
		}

		// Token: 0x06004D5D RID: 19805 RVA: 0x00116E88 File Offset: 0x00115088
		protected override ConstructorInfo GetConstructorImpl(BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, Type[] types, ParameterModifier[] modifiers)
		{
			return this.m_typeBuilder.GetConstructor(bindingAttr, binder, callConvention, types, modifiers);
		}

		// Token: 0x06004D5E RID: 19806 RVA: 0x00116E9C File Offset: 0x0011509C
		[ComVisible(true)]
		public override ConstructorInfo[] GetConstructors(BindingFlags bindingAttr)
		{
			return this.m_typeBuilder.GetConstructors(bindingAttr);
		}

		// Token: 0x06004D5F RID: 19807 RVA: 0x00116EAA File Offset: 0x001150AA
		protected override MethodInfo GetMethodImpl(string name, BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, Type[] types, ParameterModifier[] modifiers)
		{
			if (types == null)
			{
				return this.m_typeBuilder.GetMethod(name, bindingAttr);
			}
			return this.m_typeBuilder.GetMethod(name, bindingAttr, binder, callConvention, types, modifiers);
		}

		// Token: 0x06004D60 RID: 19808 RVA: 0x00116ED2 File Offset: 0x001150D2
		public override MethodInfo[] GetMethods(BindingFlags bindingAttr)
		{
			return this.m_typeBuilder.GetMethods(bindingAttr);
		}

		// Token: 0x06004D61 RID: 19809 RVA: 0x00116EE0 File Offset: 0x001150E0
		public override FieldInfo GetField(string name, BindingFlags bindingAttr)
		{
			return this.m_typeBuilder.GetField(name, bindingAttr);
		}

		// Token: 0x06004D62 RID: 19810 RVA: 0x00116EEF File Offset: 0x001150EF
		public override FieldInfo[] GetFields(BindingFlags bindingAttr)
		{
			return this.m_typeBuilder.GetFields(bindingAttr);
		}

		// Token: 0x06004D63 RID: 19811 RVA: 0x00116EFD File Offset: 0x001150FD
		public override Type GetInterface(string name, bool ignoreCase)
		{
			return this.m_typeBuilder.GetInterface(name, ignoreCase);
		}

		// Token: 0x06004D64 RID: 19812 RVA: 0x00116F0C File Offset: 0x0011510C
		public override Type[] GetInterfaces()
		{
			return this.m_typeBuilder.GetInterfaces();
		}

		// Token: 0x06004D65 RID: 19813 RVA: 0x00116F19 File Offset: 0x00115119
		public override EventInfo GetEvent(string name, BindingFlags bindingAttr)
		{
			return this.m_typeBuilder.GetEvent(name, bindingAttr);
		}

		// Token: 0x06004D66 RID: 19814 RVA: 0x00116F28 File Offset: 0x00115128
		public override EventInfo[] GetEvents()
		{
			return this.m_typeBuilder.GetEvents();
		}

		// Token: 0x06004D67 RID: 19815 RVA: 0x00116F35 File Offset: 0x00115135
		protected override PropertyInfo GetPropertyImpl(string name, BindingFlags bindingAttr, Binder binder, Type returnType, Type[] types, ParameterModifier[] modifiers)
		{
			throw new NotSupportedException(Environment.GetResourceString("NotSupported_DynamicModule"));
		}

		// Token: 0x06004D68 RID: 19816 RVA: 0x00116F46 File Offset: 0x00115146
		public override PropertyInfo[] GetProperties(BindingFlags bindingAttr)
		{
			return this.m_typeBuilder.GetProperties(bindingAttr);
		}

		// Token: 0x06004D69 RID: 19817 RVA: 0x00116F54 File Offset: 0x00115154
		public override Type[] GetNestedTypes(BindingFlags bindingAttr)
		{
			return this.m_typeBuilder.GetNestedTypes(bindingAttr);
		}

		// Token: 0x06004D6A RID: 19818 RVA: 0x00116F62 File Offset: 0x00115162
		public override Type GetNestedType(string name, BindingFlags bindingAttr)
		{
			return this.m_typeBuilder.GetNestedType(name, bindingAttr);
		}

		// Token: 0x06004D6B RID: 19819 RVA: 0x00116F71 File Offset: 0x00115171
		public override MemberInfo[] GetMember(string name, MemberTypes type, BindingFlags bindingAttr)
		{
			return this.m_typeBuilder.GetMember(name, type, bindingAttr);
		}

		// Token: 0x06004D6C RID: 19820 RVA: 0x00116F81 File Offset: 0x00115181
		public override MemberInfo[] GetMembers(BindingFlags bindingAttr)
		{
			return this.m_typeBuilder.GetMembers(bindingAttr);
		}

		// Token: 0x06004D6D RID: 19821 RVA: 0x00116F8F File Offset: 0x0011518F
		[ComVisible(true)]
		public override InterfaceMapping GetInterfaceMap(Type interfaceType)
		{
			return this.m_typeBuilder.GetInterfaceMap(interfaceType);
		}

		// Token: 0x06004D6E RID: 19822 RVA: 0x00116F9D File Offset: 0x0011519D
		public override EventInfo[] GetEvents(BindingFlags bindingAttr)
		{
			return this.m_typeBuilder.GetEvents(bindingAttr);
		}

		// Token: 0x06004D6F RID: 19823 RVA: 0x00116FAB File Offset: 0x001151AB
		protected override TypeAttributes GetAttributeFlagsImpl()
		{
			return this.m_typeBuilder.Attributes;
		}

		// Token: 0x06004D70 RID: 19824 RVA: 0x00116FB8 File Offset: 0x001151B8
		protected override bool IsArrayImpl()
		{
			return false;
		}

		// Token: 0x06004D71 RID: 19825 RVA: 0x00116FBB File Offset: 0x001151BB
		protected override bool IsPrimitiveImpl()
		{
			return false;
		}

		// Token: 0x06004D72 RID: 19826 RVA: 0x00116FBE File Offset: 0x001151BE
		protected override bool IsValueTypeImpl()
		{
			return true;
		}

		// Token: 0x06004D73 RID: 19827 RVA: 0x00116FC1 File Offset: 0x001151C1
		protected override bool IsByRefImpl()
		{
			return false;
		}

		// Token: 0x06004D74 RID: 19828 RVA: 0x00116FC4 File Offset: 0x001151C4
		protected override bool IsPointerImpl()
		{
			return false;
		}

		// Token: 0x06004D75 RID: 19829 RVA: 0x00116FC7 File Offset: 0x001151C7
		protected override bool IsCOMObjectImpl()
		{
			return false;
		}

		// Token: 0x17000C50 RID: 3152
		// (get) Token: 0x06004D76 RID: 19830 RVA: 0x00116FCA File Offset: 0x001151CA
		public override bool IsConstructedGenericType
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06004D77 RID: 19831 RVA: 0x00116FCD File Offset: 0x001151CD
		public override Type GetElementType()
		{
			return this.m_typeBuilder.GetElementType();
		}

		// Token: 0x06004D78 RID: 19832 RVA: 0x00116FDA File Offset: 0x001151DA
		protected override bool HasElementTypeImpl()
		{
			return this.m_typeBuilder.HasElementType;
		}

		// Token: 0x06004D79 RID: 19833 RVA: 0x00116FE7 File Offset: 0x001151E7
		public override Type GetEnumUnderlyingType()
		{
			return this.m_underlyingField.FieldType;
		}

		// Token: 0x17000C51 RID: 3153
		// (get) Token: 0x06004D7A RID: 19834 RVA: 0x00116FF4 File Offset: 0x001151F4
		public override Type UnderlyingSystemType
		{
			get
			{
				return this.GetEnumUnderlyingType();
			}
		}

		// Token: 0x06004D7B RID: 19835 RVA: 0x00116FFC File Offset: 0x001151FC
		public override object[] GetCustomAttributes(bool inherit)
		{
			return this.m_typeBuilder.GetCustomAttributes(inherit);
		}

		// Token: 0x06004D7C RID: 19836 RVA: 0x0011700A File Offset: 0x0011520A
		public override object[] GetCustomAttributes(Type attributeType, bool inherit)
		{
			return this.m_typeBuilder.GetCustomAttributes(attributeType, inherit);
		}

		// Token: 0x06004D7D RID: 19837 RVA: 0x00117019 File Offset: 0x00115219
		[ComVisible(true)]
		public void SetCustomAttribute(ConstructorInfo con, byte[] binaryAttribute)
		{
			this.m_typeBuilder.SetCustomAttribute(con, binaryAttribute);
		}

		// Token: 0x06004D7E RID: 19838 RVA: 0x00117028 File Offset: 0x00115228
		public void SetCustomAttribute(CustomAttributeBuilder customBuilder)
		{
			this.m_typeBuilder.SetCustomAttribute(customBuilder);
		}

		// Token: 0x17000C52 RID: 3154
		// (get) Token: 0x06004D7F RID: 19839 RVA: 0x00117036 File Offset: 0x00115236
		public override Type DeclaringType
		{
			get
			{
				return this.m_typeBuilder.DeclaringType;
			}
		}

		// Token: 0x17000C53 RID: 3155
		// (get) Token: 0x06004D80 RID: 19840 RVA: 0x00117043 File Offset: 0x00115243
		public override Type ReflectedType
		{
			get
			{
				return this.m_typeBuilder.ReflectedType;
			}
		}

		// Token: 0x06004D81 RID: 19841 RVA: 0x00117050 File Offset: 0x00115250
		public override bool IsDefined(Type attributeType, bool inherit)
		{
			return this.m_typeBuilder.IsDefined(attributeType, inherit);
		}

		// Token: 0x17000C54 RID: 3156
		// (get) Token: 0x06004D82 RID: 19842 RVA: 0x0011705F File Offset: 0x0011525F
		internal int MetadataTokenInternal
		{
			get
			{
				return this.m_typeBuilder.MetadataTokenInternal;
			}
		}

		// Token: 0x06004D83 RID: 19843 RVA: 0x0011706C File Offset: 0x0011526C
		private EnumBuilder()
		{
		}

		// Token: 0x06004D84 RID: 19844 RVA: 0x00117074 File Offset: 0x00115274
		public override Type MakePointerType()
		{
			return SymbolType.FormCompoundType("*".ToCharArray(), this, 0);
		}

		// Token: 0x06004D85 RID: 19845 RVA: 0x00117087 File Offset: 0x00115287
		public override Type MakeByRefType()
		{
			return SymbolType.FormCompoundType("&".ToCharArray(), this, 0);
		}

		// Token: 0x06004D86 RID: 19846 RVA: 0x0011709A File Offset: 0x0011529A
		public override Type MakeArrayType()
		{
			return SymbolType.FormCompoundType("[]".ToCharArray(), this, 0);
		}

		// Token: 0x06004D87 RID: 19847 RVA: 0x001170B0 File Offset: 0x001152B0
		public override Type MakeArrayType(int rank)
		{
			if (rank <= 0)
			{
				throw new IndexOutOfRangeException();
			}
			string text = "";
			if (rank == 1)
			{
				text = "*";
			}
			else
			{
				for (int i = 1; i < rank; i++)
				{
					text += ",";
				}
			}
			string text2 = string.Format(CultureInfo.InvariantCulture, "[{0}]", text);
			return SymbolType.FormCompoundType(text2.ToCharArray(), this, 0);
		}

		// Token: 0x06004D88 RID: 19848 RVA: 0x00117110 File Offset: 0x00115310
		[SecurityCritical]
		internal EnumBuilder(string name, Type underlyingType, TypeAttributes visibility, ModuleBuilder module)
		{
			if ((visibility & ~TypeAttributes.VisibilityMask) != TypeAttributes.NotPublic)
			{
				throw new ArgumentException(Environment.GetResourceString("Argument_ShouldOnlySetVisibilityFlags"), "name");
			}
			this.m_typeBuilder = new TypeBuilder(name, visibility | TypeAttributes.Sealed, typeof(Enum), null, module, PackingSize.Unspecified, 0, null);
			this.m_underlyingField = this.m_typeBuilder.DefineField("value__", underlyingType, FieldAttributes.FamANDAssem | FieldAttributes.Family | FieldAttributes.SpecialName | FieldAttributes.RTSpecialName);
		}

		// Token: 0x06004D89 RID: 19849 RVA: 0x0011717D File Offset: 0x0011537D
		void _EnumBuilder.GetTypeInfoCount(out uint pcTInfo)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06004D8A RID: 19850 RVA: 0x00117184 File Offset: 0x00115384
		void _EnumBuilder.GetTypeInfo(uint iTInfo, uint lcid, IntPtr ppTInfo)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06004D8B RID: 19851 RVA: 0x0011718B File Offset: 0x0011538B
		void _EnumBuilder.GetIDsOfNames([In] ref Guid riid, IntPtr rgszNames, uint cNames, uint lcid, IntPtr rgDispId)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06004D8C RID: 19852 RVA: 0x00117192 File Offset: 0x00115392
		void _EnumBuilder.Invoke(uint dispIdMember, [In] ref Guid riid, uint lcid, short wFlags, IntPtr pDispParams, IntPtr pVarResult, IntPtr pExcepInfo, IntPtr puArgErr)
		{
			throw new NotImplementedException();
		}

		// Token: 0x04002116 RID: 8470
		internal TypeBuilder m_typeBuilder;

		// Token: 0x04002117 RID: 8471
		private FieldBuilder m_underlyingField;
	}
}
