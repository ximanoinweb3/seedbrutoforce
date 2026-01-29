using System;
using System.Collections;
using System.Globalization;
using System.Runtime.InteropServices;

namespace System.Reflection.Emit
{
	// Token: 0x02000637 RID: 1591
	internal sealed class TypeBuilderInstantiation : TypeInfo
	{
		// Token: 0x06004CC6 RID: 19654 RVA: 0x001166B7 File Offset: 0x001148B7
		public override bool IsAssignableFrom(TypeInfo typeInfo)
		{
			return !(typeInfo == null) && this.IsAssignableFrom(typeInfo.AsType());
		}

		// Token: 0x06004CC7 RID: 19655 RVA: 0x001166D0 File Offset: 0x001148D0
		internal static Type MakeGenericType(Type type, Type[] typeArguments)
		{
			if (!type.IsGenericTypeDefinition)
			{
				throw new InvalidOperationException();
			}
			if (typeArguments == null)
			{
				throw new ArgumentNullException("typeArguments");
			}
			foreach (Type left in typeArguments)
			{
				if (left == null)
				{
					throw new ArgumentNullException("typeArguments");
				}
			}
			return new TypeBuilderInstantiation(type, typeArguments);
		}

		// Token: 0x06004CC8 RID: 19656 RVA: 0x00116728 File Offset: 0x00114928
		private TypeBuilderInstantiation(Type type, Type[] inst)
		{
			this.m_type = type;
			this.m_inst = inst;
			this.m_hashtable = new Hashtable();
		}

		// Token: 0x06004CC9 RID: 19657 RVA: 0x00116754 File Offset: 0x00114954
		public override string ToString()
		{
			return TypeNameBuilder.ToString(this, TypeNameBuilder.Format.ToString);
		}

		// Token: 0x17000C1D RID: 3101
		// (get) Token: 0x06004CCA RID: 19658 RVA: 0x0011675D File Offset: 0x0011495D
		public override Type DeclaringType
		{
			get
			{
				return this.m_type.DeclaringType;
			}
		}

		// Token: 0x17000C1E RID: 3102
		// (get) Token: 0x06004CCB RID: 19659 RVA: 0x0011676A File Offset: 0x0011496A
		public override Type ReflectedType
		{
			get
			{
				return this.m_type.ReflectedType;
			}
		}

		// Token: 0x17000C1F RID: 3103
		// (get) Token: 0x06004CCC RID: 19660 RVA: 0x00116777 File Offset: 0x00114977
		public override string Name
		{
			get
			{
				return this.m_type.Name;
			}
		}

		// Token: 0x17000C20 RID: 3104
		// (get) Token: 0x06004CCD RID: 19661 RVA: 0x00116784 File Offset: 0x00114984
		public override Module Module
		{
			get
			{
				return this.m_type.Module;
			}
		}

		// Token: 0x06004CCE RID: 19662 RVA: 0x00116791 File Offset: 0x00114991
		public override Type MakePointerType()
		{
			return SymbolType.FormCompoundType("*".ToCharArray(), this, 0);
		}

		// Token: 0x06004CCF RID: 19663 RVA: 0x001167A4 File Offset: 0x001149A4
		public override Type MakeByRefType()
		{
			return SymbolType.FormCompoundType("&".ToCharArray(), this, 0);
		}

		// Token: 0x06004CD0 RID: 19664 RVA: 0x001167B7 File Offset: 0x001149B7
		public override Type MakeArrayType()
		{
			return SymbolType.FormCompoundType("[]".ToCharArray(), this, 0);
		}

		// Token: 0x06004CD1 RID: 19665 RVA: 0x001167CC File Offset: 0x001149CC
		public override Type MakeArrayType(int rank)
		{
			if (rank <= 0)
			{
				throw new IndexOutOfRangeException();
			}
			string text = "";
			for (int i = 1; i < rank; i++)
			{
				text += ",";
			}
			string text2 = string.Format(CultureInfo.InvariantCulture, "[{0}]", text);
			return SymbolType.FormCompoundType(text2.ToCharArray(), this, 0);
		}

		// Token: 0x17000C21 RID: 3105
		// (get) Token: 0x06004CD2 RID: 19666 RVA: 0x0011681F File Offset: 0x00114A1F
		public override Guid GUID
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x06004CD3 RID: 19667 RVA: 0x00116826 File Offset: 0x00114A26
		public override object InvokeMember(string name, BindingFlags invokeAttr, Binder binder, object target, object[] args, ParameterModifier[] modifiers, CultureInfo culture, string[] namedParameters)
		{
			throw new NotSupportedException();
		}

		// Token: 0x17000C22 RID: 3106
		// (get) Token: 0x06004CD4 RID: 19668 RVA: 0x0011682D File Offset: 0x00114A2D
		public override Assembly Assembly
		{
			get
			{
				return this.m_type.Assembly;
			}
		}

		// Token: 0x17000C23 RID: 3107
		// (get) Token: 0x06004CD5 RID: 19669 RVA: 0x0011683A File Offset: 0x00114A3A
		public override RuntimeTypeHandle TypeHandle
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x17000C24 RID: 3108
		// (get) Token: 0x06004CD6 RID: 19670 RVA: 0x00116841 File Offset: 0x00114A41
		public override string FullName
		{
			get
			{
				if (this.m_strFullQualName == null)
				{
					this.m_strFullQualName = TypeNameBuilder.ToString(this, TypeNameBuilder.Format.FullName);
				}
				return this.m_strFullQualName;
			}
		}

		// Token: 0x17000C25 RID: 3109
		// (get) Token: 0x06004CD7 RID: 19671 RVA: 0x0011685E File Offset: 0x00114A5E
		public override string Namespace
		{
			get
			{
				return this.m_type.Namespace;
			}
		}

		// Token: 0x17000C26 RID: 3110
		// (get) Token: 0x06004CD8 RID: 19672 RVA: 0x0011686B File Offset: 0x00114A6B
		public override string AssemblyQualifiedName
		{
			get
			{
				return TypeNameBuilder.ToString(this, TypeNameBuilder.Format.AssemblyQualifiedName);
			}
		}

		// Token: 0x06004CD9 RID: 19673 RVA: 0x00116874 File Offset: 0x00114A74
		private Type Substitute(Type[] substitutes)
		{
			Type[] genericArguments = this.GetGenericArguments();
			Type[] array = new Type[genericArguments.Length];
			for (int i = 0; i < array.Length; i++)
			{
				Type type = genericArguments[i];
				if (type is TypeBuilderInstantiation)
				{
					array[i] = (type as TypeBuilderInstantiation).Substitute(substitutes);
				}
				else if (type is GenericTypeParameterBuilder)
				{
					array[i] = substitutes[type.GenericParameterPosition];
				}
				else
				{
					array[i] = type;
				}
			}
			return this.GetGenericTypeDefinition().MakeGenericType(array);
		}

		// Token: 0x17000C27 RID: 3111
		// (get) Token: 0x06004CDA RID: 19674 RVA: 0x001168E4 File Offset: 0x00114AE4
		public override Type BaseType
		{
			get
			{
				Type baseType = this.m_type.BaseType;
				if (baseType == null)
				{
					return null;
				}
				TypeBuilderInstantiation typeBuilderInstantiation = baseType as TypeBuilderInstantiation;
				if (typeBuilderInstantiation == null)
				{
					return baseType;
				}
				return typeBuilderInstantiation.Substitute(this.GetGenericArguments());
			}
		}

		// Token: 0x06004CDB RID: 19675 RVA: 0x00116926 File Offset: 0x00114B26
		protected override ConstructorInfo GetConstructorImpl(BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, Type[] types, ParameterModifier[] modifiers)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06004CDC RID: 19676 RVA: 0x0011692D File Offset: 0x00114B2D
		[ComVisible(true)]
		public override ConstructorInfo[] GetConstructors(BindingFlags bindingAttr)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06004CDD RID: 19677 RVA: 0x00116934 File Offset: 0x00114B34
		protected override MethodInfo GetMethodImpl(string name, BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, Type[] types, ParameterModifier[] modifiers)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06004CDE RID: 19678 RVA: 0x0011693B File Offset: 0x00114B3B
		public override MethodInfo[] GetMethods(BindingFlags bindingAttr)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06004CDF RID: 19679 RVA: 0x00116942 File Offset: 0x00114B42
		public override FieldInfo GetField(string name, BindingFlags bindingAttr)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06004CE0 RID: 19680 RVA: 0x00116949 File Offset: 0x00114B49
		public override FieldInfo[] GetFields(BindingFlags bindingAttr)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06004CE1 RID: 19681 RVA: 0x00116950 File Offset: 0x00114B50
		public override Type GetInterface(string name, bool ignoreCase)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06004CE2 RID: 19682 RVA: 0x00116957 File Offset: 0x00114B57
		public override Type[] GetInterfaces()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06004CE3 RID: 19683 RVA: 0x0011695E File Offset: 0x00114B5E
		public override EventInfo GetEvent(string name, BindingFlags bindingAttr)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06004CE4 RID: 19684 RVA: 0x00116965 File Offset: 0x00114B65
		public override EventInfo[] GetEvents()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06004CE5 RID: 19685 RVA: 0x0011696C File Offset: 0x00114B6C
		protected override PropertyInfo GetPropertyImpl(string name, BindingFlags bindingAttr, Binder binder, Type returnType, Type[] types, ParameterModifier[] modifiers)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06004CE6 RID: 19686 RVA: 0x00116973 File Offset: 0x00114B73
		public override PropertyInfo[] GetProperties(BindingFlags bindingAttr)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06004CE7 RID: 19687 RVA: 0x0011697A File Offset: 0x00114B7A
		public override Type[] GetNestedTypes(BindingFlags bindingAttr)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06004CE8 RID: 19688 RVA: 0x00116981 File Offset: 0x00114B81
		public override Type GetNestedType(string name, BindingFlags bindingAttr)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06004CE9 RID: 19689 RVA: 0x00116988 File Offset: 0x00114B88
		public override MemberInfo[] GetMember(string name, MemberTypes type, BindingFlags bindingAttr)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06004CEA RID: 19690 RVA: 0x0011698F File Offset: 0x00114B8F
		[ComVisible(true)]
		public override InterfaceMapping GetInterfaceMap(Type interfaceType)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06004CEB RID: 19691 RVA: 0x00116996 File Offset: 0x00114B96
		public override EventInfo[] GetEvents(BindingFlags bindingAttr)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06004CEC RID: 19692 RVA: 0x0011699D File Offset: 0x00114B9D
		public override MemberInfo[] GetMembers(BindingFlags bindingAttr)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06004CED RID: 19693 RVA: 0x001169A4 File Offset: 0x00114BA4
		protected override TypeAttributes GetAttributeFlagsImpl()
		{
			return this.m_type.Attributes;
		}

		// Token: 0x06004CEE RID: 19694 RVA: 0x001169B1 File Offset: 0x00114BB1
		protected override bool IsArrayImpl()
		{
			return false;
		}

		// Token: 0x06004CEF RID: 19695 RVA: 0x001169B4 File Offset: 0x00114BB4
		protected override bool IsByRefImpl()
		{
			return false;
		}

		// Token: 0x06004CF0 RID: 19696 RVA: 0x001169B7 File Offset: 0x00114BB7
		protected override bool IsPointerImpl()
		{
			return false;
		}

		// Token: 0x06004CF1 RID: 19697 RVA: 0x001169BA File Offset: 0x00114BBA
		protected override bool IsPrimitiveImpl()
		{
			return false;
		}

		// Token: 0x06004CF2 RID: 19698 RVA: 0x001169BD File Offset: 0x00114BBD
		protected override bool IsCOMObjectImpl()
		{
			return false;
		}

		// Token: 0x06004CF3 RID: 19699 RVA: 0x001169C0 File Offset: 0x00114BC0
		public override Type GetElementType()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06004CF4 RID: 19700 RVA: 0x001169C7 File Offset: 0x00114BC7
		protected override bool HasElementTypeImpl()
		{
			return false;
		}

		// Token: 0x17000C28 RID: 3112
		// (get) Token: 0x06004CF5 RID: 19701 RVA: 0x001169CA File Offset: 0x00114BCA
		public override Type UnderlyingSystemType
		{
			get
			{
				return this;
			}
		}

		// Token: 0x06004CF6 RID: 19702 RVA: 0x001169CD File Offset: 0x00114BCD
		public override Type[] GetGenericArguments()
		{
			return this.m_inst;
		}

		// Token: 0x17000C29 RID: 3113
		// (get) Token: 0x06004CF7 RID: 19703 RVA: 0x001169D5 File Offset: 0x00114BD5
		public override bool IsGenericTypeDefinition
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000C2A RID: 3114
		// (get) Token: 0x06004CF8 RID: 19704 RVA: 0x001169D8 File Offset: 0x00114BD8
		public override bool IsGenericType
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000C2B RID: 3115
		// (get) Token: 0x06004CF9 RID: 19705 RVA: 0x001169DB File Offset: 0x00114BDB
		public override bool IsConstructedGenericType
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000C2C RID: 3116
		// (get) Token: 0x06004CFA RID: 19706 RVA: 0x001169DE File Offset: 0x00114BDE
		public override bool IsGenericParameter
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000C2D RID: 3117
		// (get) Token: 0x06004CFB RID: 19707 RVA: 0x001169E1 File Offset: 0x00114BE1
		public override int GenericParameterPosition
		{
			get
			{
				throw new InvalidOperationException();
			}
		}

		// Token: 0x06004CFC RID: 19708 RVA: 0x001169E8 File Offset: 0x00114BE8
		protected override bool IsValueTypeImpl()
		{
			return this.m_type.IsValueType;
		}

		// Token: 0x17000C2E RID: 3118
		// (get) Token: 0x06004CFD RID: 19709 RVA: 0x001169F8 File Offset: 0x00114BF8
		public override bool ContainsGenericParameters
		{
			get
			{
				for (int i = 0; i < this.m_inst.Length; i++)
				{
					if (this.m_inst[i].ContainsGenericParameters)
					{
						return true;
					}
				}
				return false;
			}
		}

		// Token: 0x17000C2F RID: 3119
		// (get) Token: 0x06004CFE RID: 19710 RVA: 0x00116A2A File Offset: 0x00114C2A
		public override MethodBase DeclaringMethod
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06004CFF RID: 19711 RVA: 0x00116A2D File Offset: 0x00114C2D
		public override Type GetGenericTypeDefinition()
		{
			return this.m_type;
		}

		// Token: 0x06004D00 RID: 19712 RVA: 0x00116A35 File Offset: 0x00114C35
		public override Type MakeGenericType(params Type[] inst)
		{
			throw new InvalidOperationException(Environment.GetResourceString("Arg_NotGenericTypeDefinition"));
		}

		// Token: 0x06004D01 RID: 19713 RVA: 0x00116A46 File Offset: 0x00114C46
		public override bool IsAssignableFrom(Type c)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06004D02 RID: 19714 RVA: 0x00116A4D File Offset: 0x00114C4D
		[ComVisible(true)]
		public override bool IsSubclassOf(Type c)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06004D03 RID: 19715 RVA: 0x00116A54 File Offset: 0x00114C54
		public override object[] GetCustomAttributes(bool inherit)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06004D04 RID: 19716 RVA: 0x00116A5B File Offset: 0x00114C5B
		public override object[] GetCustomAttributes(Type attributeType, bool inherit)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06004D05 RID: 19717 RVA: 0x00116A62 File Offset: 0x00114C62
		public override bool IsDefined(Type attributeType, bool inherit)
		{
			throw new NotSupportedException();
		}

		// Token: 0x04002111 RID: 8465
		private Type m_type;

		// Token: 0x04002112 RID: 8466
		private Type[] m_inst;

		// Token: 0x04002113 RID: 8467
		private string m_strFullQualName;

		// Token: 0x04002114 RID: 8468
		internal Hashtable m_hashtable = new Hashtable();
	}
}
