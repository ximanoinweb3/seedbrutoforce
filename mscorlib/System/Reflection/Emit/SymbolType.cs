using System;
using System.Globalization;
using System.Runtime.InteropServices;

namespace System.Reflection.Emit
{
	// Token: 0x0200061E RID: 1566
	internal sealed class SymbolType : TypeInfo
	{
		// Token: 0x06004A75 RID: 19061 RVA: 0x0010D0D1 File Offset: 0x0010B2D1
		public override bool IsAssignableFrom(TypeInfo typeInfo)
		{
			return !(typeInfo == null) && this.IsAssignableFrom(typeInfo.AsType());
		}

		// Token: 0x06004A76 RID: 19062 RVA: 0x0010D0EC File Offset: 0x0010B2EC
		internal static Type FormCompoundType(char[] bFormat, Type baseType, int curIndex)
		{
			if (bFormat == null || curIndex == bFormat.Length)
			{
				return baseType;
			}
			if (bFormat[curIndex] == '&')
			{
				SymbolType symbolType = new SymbolType(TypeKind.IsByRef);
				symbolType.SetFormat(bFormat, curIndex, 1);
				curIndex++;
				if (curIndex != bFormat.Length)
				{
					throw new ArgumentException(Environment.GetResourceString("Argument_BadSigFormat"));
				}
				symbolType.SetElementType(baseType);
				return symbolType;
			}
			else
			{
				if (bFormat[curIndex] == '[')
				{
					SymbolType symbolType = new SymbolType(TypeKind.IsArray);
					int num = curIndex;
					curIndex++;
					int num2 = 0;
					int num3 = -1;
					while (bFormat[curIndex] != ']')
					{
						if (bFormat[curIndex] == '*')
						{
							symbolType.m_isSzArray = false;
							curIndex++;
						}
						if ((bFormat[curIndex] >= '0' && bFormat[curIndex] <= '9') || bFormat[curIndex] == '-')
						{
							bool flag = false;
							if (bFormat[curIndex] == '-')
							{
								flag = true;
								curIndex++;
							}
							while (bFormat[curIndex] >= '0' && bFormat[curIndex] <= '9')
							{
								num2 *= 10;
								num2 += (int)(bFormat[curIndex] - '0');
								curIndex++;
							}
							if (flag)
							{
								num2 = 0 - num2;
							}
							num3 = num2 - 1;
						}
						if (bFormat[curIndex] == '.')
						{
							curIndex++;
							if (bFormat[curIndex] != '.')
							{
								throw new ArgumentException(Environment.GetResourceString("Argument_BadSigFormat"));
							}
							curIndex++;
							if ((bFormat[curIndex] >= '0' && bFormat[curIndex] <= '9') || bFormat[curIndex] == '-')
							{
								bool flag2 = false;
								num3 = 0;
								if (bFormat[curIndex] == '-')
								{
									flag2 = true;
									curIndex++;
								}
								while (bFormat[curIndex] >= '0' && bFormat[curIndex] <= '9')
								{
									num3 *= 10;
									num3 += (int)(bFormat[curIndex] - '0');
									curIndex++;
								}
								if (flag2)
								{
									num3 = 0 - num3;
								}
								if (num3 < num2)
								{
									throw new ArgumentException(Environment.GetResourceString("Argument_BadSigFormat"));
								}
							}
						}
						if (bFormat[curIndex] == ',')
						{
							curIndex++;
							symbolType.SetBounds(num2, num3);
							num2 = 0;
							num3 = -1;
						}
						else if (bFormat[curIndex] != ']')
						{
							throw new ArgumentException(Environment.GetResourceString("Argument_BadSigFormat"));
						}
					}
					symbolType.SetBounds(num2, num3);
					curIndex++;
					symbolType.SetFormat(bFormat, num, curIndex - num);
					symbolType.SetElementType(baseType);
					return SymbolType.FormCompoundType(bFormat, symbolType, curIndex);
				}
				if (bFormat[curIndex] == '*')
				{
					SymbolType symbolType = new SymbolType(TypeKind.IsPointer);
					symbolType.SetFormat(bFormat, curIndex, 1);
					curIndex++;
					symbolType.SetElementType(baseType);
					return SymbolType.FormCompoundType(bFormat, symbolType, curIndex);
				}
				return null;
			}
		}

		// Token: 0x06004A77 RID: 19063 RVA: 0x0010D2EC File Offset: 0x0010B4EC
		internal SymbolType(TypeKind typeKind)
		{
			this.m_typeKind = typeKind;
			this.m_iaLowerBound = new int[4];
			this.m_iaUpperBound = new int[4];
		}

		// Token: 0x06004A78 RID: 19064 RVA: 0x0010D31A File Offset: 0x0010B51A
		internal void SetElementType(Type baseType)
		{
			if (baseType == null)
			{
				throw new ArgumentNullException("baseType");
			}
			this.m_baseType = baseType;
		}

		// Token: 0x06004A79 RID: 19065 RVA: 0x0010D338 File Offset: 0x0010B538
		private void SetBounds(int lower, int upper)
		{
			if (lower != 0 || upper != -1)
			{
				this.m_isSzArray = false;
			}
			if (this.m_iaLowerBound.Length <= this.m_cRank)
			{
				int[] array = new int[this.m_cRank * 2];
				Array.Copy(this.m_iaLowerBound, array, this.m_cRank);
				this.m_iaLowerBound = array;
				Array.Copy(this.m_iaUpperBound, array, this.m_cRank);
				this.m_iaUpperBound = array;
			}
			this.m_iaLowerBound[this.m_cRank] = lower;
			this.m_iaUpperBound[this.m_cRank] = upper;
			this.m_cRank++;
		}

		// Token: 0x06004A7A RID: 19066 RVA: 0x0010D3D0 File Offset: 0x0010B5D0
		internal void SetFormat(char[] bFormat, int curIndex, int length)
		{
			char[] array = new char[length];
			Array.Copy(bFormat, curIndex, array, 0, length);
			this.m_bFormat = array;
		}

		// Token: 0x17000BC2 RID: 3010
		// (get) Token: 0x06004A7B RID: 19067 RVA: 0x0010D3F5 File Offset: 0x0010B5F5
		internal override bool IsSzArray
		{
			get
			{
				return this.m_cRank <= 1 && this.m_isSzArray;
			}
		}

		// Token: 0x06004A7C RID: 19068 RVA: 0x0010D408 File Offset: 0x0010B608
		public override Type MakePointerType()
		{
			return SymbolType.FormCompoundType((new string(this.m_bFormat) + "*").ToCharArray(), this.m_baseType, 0);
		}

		// Token: 0x06004A7D RID: 19069 RVA: 0x0010D430 File Offset: 0x0010B630
		public override Type MakeByRefType()
		{
			return SymbolType.FormCompoundType((new string(this.m_bFormat) + "&").ToCharArray(), this.m_baseType, 0);
		}

		// Token: 0x06004A7E RID: 19070 RVA: 0x0010D458 File Offset: 0x0010B658
		public override Type MakeArrayType()
		{
			return SymbolType.FormCompoundType((new string(this.m_bFormat) + "[]").ToCharArray(), this.m_baseType, 0);
		}

		// Token: 0x06004A7F RID: 19071 RVA: 0x0010D480 File Offset: 0x0010B680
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
			string str = string.Format(CultureInfo.InvariantCulture, "[{0}]", text);
			return SymbolType.FormCompoundType((new string(this.m_bFormat) + str).ToCharArray(), this.m_baseType, 0) as SymbolType;
		}

		// Token: 0x06004A80 RID: 19072 RVA: 0x0010D4FB File Offset: 0x0010B6FB
		public override int GetArrayRank()
		{
			if (!base.IsArray)
			{
				throw new NotSupportedException(Environment.GetResourceString("NotSupported_SubclassOverride"));
			}
			return this.m_cRank;
		}

		// Token: 0x17000BC3 RID: 3011
		// (get) Token: 0x06004A81 RID: 19073 RVA: 0x0010D51B File Offset: 0x0010B71B
		public override Guid GUID
		{
			get
			{
				throw new NotSupportedException(Environment.GetResourceString("NotSupported_NonReflectedType"));
			}
		}

		// Token: 0x06004A82 RID: 19074 RVA: 0x0010D52C File Offset: 0x0010B72C
		public override object InvokeMember(string name, BindingFlags invokeAttr, Binder binder, object target, object[] args, ParameterModifier[] modifiers, CultureInfo culture, string[] namedParameters)
		{
			throw new NotSupportedException(Environment.GetResourceString("NotSupported_NonReflectedType"));
		}

		// Token: 0x17000BC4 RID: 3012
		// (get) Token: 0x06004A83 RID: 19075 RVA: 0x0010D540 File Offset: 0x0010B740
		public override Module Module
		{
			get
			{
				Type baseType = this.m_baseType;
				while (baseType is SymbolType)
				{
					baseType = ((SymbolType)baseType).m_baseType;
				}
				return baseType.Module;
			}
		}

		// Token: 0x17000BC5 RID: 3013
		// (get) Token: 0x06004A84 RID: 19076 RVA: 0x0010D570 File Offset: 0x0010B770
		public override Assembly Assembly
		{
			get
			{
				Type baseType = this.m_baseType;
				while (baseType is SymbolType)
				{
					baseType = ((SymbolType)baseType).m_baseType;
				}
				return baseType.Assembly;
			}
		}

		// Token: 0x17000BC6 RID: 3014
		// (get) Token: 0x06004A85 RID: 19077 RVA: 0x0010D5A0 File Offset: 0x0010B7A0
		public override RuntimeTypeHandle TypeHandle
		{
			get
			{
				throw new NotSupportedException(Environment.GetResourceString("NotSupported_NonReflectedType"));
			}
		}

		// Token: 0x17000BC7 RID: 3015
		// (get) Token: 0x06004A86 RID: 19078 RVA: 0x0010D5B4 File Offset: 0x0010B7B4
		public override string Name
		{
			get
			{
				string str = new string(this.m_bFormat);
				Type baseType = this.m_baseType;
				while (baseType is SymbolType)
				{
					str = new string(((SymbolType)baseType).m_bFormat) + str;
					baseType = ((SymbolType)baseType).m_baseType;
				}
				return baseType.Name + str;
			}
		}

		// Token: 0x17000BC8 RID: 3016
		// (get) Token: 0x06004A87 RID: 19079 RVA: 0x0010D60D File Offset: 0x0010B80D
		public override string FullName
		{
			get
			{
				return TypeNameBuilder.ToString(this, TypeNameBuilder.Format.FullName);
			}
		}

		// Token: 0x17000BC9 RID: 3017
		// (get) Token: 0x06004A88 RID: 19080 RVA: 0x0010D616 File Offset: 0x0010B816
		public override string AssemblyQualifiedName
		{
			get
			{
				return TypeNameBuilder.ToString(this, TypeNameBuilder.Format.AssemblyQualifiedName);
			}
		}

		// Token: 0x06004A89 RID: 19081 RVA: 0x0010D61F File Offset: 0x0010B81F
		public override string ToString()
		{
			return TypeNameBuilder.ToString(this, TypeNameBuilder.Format.ToString);
		}

		// Token: 0x17000BCA RID: 3018
		// (get) Token: 0x06004A8A RID: 19082 RVA: 0x0010D628 File Offset: 0x0010B828
		public override string Namespace
		{
			get
			{
				return this.m_baseType.Namespace;
			}
		}

		// Token: 0x17000BCB RID: 3019
		// (get) Token: 0x06004A8B RID: 19083 RVA: 0x0010D635 File Offset: 0x0010B835
		public override Type BaseType
		{
			get
			{
				return typeof(Array);
			}
		}

		// Token: 0x06004A8C RID: 19084 RVA: 0x0010D641 File Offset: 0x0010B841
		protected override ConstructorInfo GetConstructorImpl(BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, Type[] types, ParameterModifier[] modifiers)
		{
			throw new NotSupportedException(Environment.GetResourceString("NotSupported_NonReflectedType"));
		}

		// Token: 0x06004A8D RID: 19085 RVA: 0x0010D652 File Offset: 0x0010B852
		[ComVisible(true)]
		public override ConstructorInfo[] GetConstructors(BindingFlags bindingAttr)
		{
			throw new NotSupportedException(Environment.GetResourceString("NotSupported_NonReflectedType"));
		}

		// Token: 0x06004A8E RID: 19086 RVA: 0x0010D663 File Offset: 0x0010B863
		protected override MethodInfo GetMethodImpl(string name, BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, Type[] types, ParameterModifier[] modifiers)
		{
			throw new NotSupportedException(Environment.GetResourceString("NotSupported_NonReflectedType"));
		}

		// Token: 0x06004A8F RID: 19087 RVA: 0x0010D674 File Offset: 0x0010B874
		public override MethodInfo[] GetMethods(BindingFlags bindingAttr)
		{
			throw new NotSupportedException(Environment.GetResourceString("NotSupported_NonReflectedType"));
		}

		// Token: 0x06004A90 RID: 19088 RVA: 0x0010D685 File Offset: 0x0010B885
		public override FieldInfo GetField(string name, BindingFlags bindingAttr)
		{
			throw new NotSupportedException(Environment.GetResourceString("NotSupported_NonReflectedType"));
		}

		// Token: 0x06004A91 RID: 19089 RVA: 0x0010D696 File Offset: 0x0010B896
		public override FieldInfo[] GetFields(BindingFlags bindingAttr)
		{
			throw new NotSupportedException(Environment.GetResourceString("NotSupported_NonReflectedType"));
		}

		// Token: 0x06004A92 RID: 19090 RVA: 0x0010D6A7 File Offset: 0x0010B8A7
		public override Type GetInterface(string name, bool ignoreCase)
		{
			throw new NotSupportedException(Environment.GetResourceString("NotSupported_NonReflectedType"));
		}

		// Token: 0x06004A93 RID: 19091 RVA: 0x0010D6B8 File Offset: 0x0010B8B8
		public override Type[] GetInterfaces()
		{
			throw new NotSupportedException(Environment.GetResourceString("NotSupported_NonReflectedType"));
		}

		// Token: 0x06004A94 RID: 19092 RVA: 0x0010D6C9 File Offset: 0x0010B8C9
		public override EventInfo GetEvent(string name, BindingFlags bindingAttr)
		{
			throw new NotSupportedException(Environment.GetResourceString("NotSupported_NonReflectedType"));
		}

		// Token: 0x06004A95 RID: 19093 RVA: 0x0010D6DA File Offset: 0x0010B8DA
		public override EventInfo[] GetEvents()
		{
			throw new NotSupportedException(Environment.GetResourceString("NotSupported_NonReflectedType"));
		}

		// Token: 0x06004A96 RID: 19094 RVA: 0x0010D6EB File Offset: 0x0010B8EB
		protected override PropertyInfo GetPropertyImpl(string name, BindingFlags bindingAttr, Binder binder, Type returnType, Type[] types, ParameterModifier[] modifiers)
		{
			throw new NotSupportedException(Environment.GetResourceString("NotSupported_NonReflectedType"));
		}

		// Token: 0x06004A97 RID: 19095 RVA: 0x0010D6FC File Offset: 0x0010B8FC
		public override PropertyInfo[] GetProperties(BindingFlags bindingAttr)
		{
			throw new NotSupportedException(Environment.GetResourceString("NotSupported_NonReflectedType"));
		}

		// Token: 0x06004A98 RID: 19096 RVA: 0x0010D70D File Offset: 0x0010B90D
		public override Type[] GetNestedTypes(BindingFlags bindingAttr)
		{
			throw new NotSupportedException(Environment.GetResourceString("NotSupported_NonReflectedType"));
		}

		// Token: 0x06004A99 RID: 19097 RVA: 0x0010D71E File Offset: 0x0010B91E
		public override Type GetNestedType(string name, BindingFlags bindingAttr)
		{
			throw new NotSupportedException(Environment.GetResourceString("NotSupported_NonReflectedType"));
		}

		// Token: 0x06004A9A RID: 19098 RVA: 0x0010D72F File Offset: 0x0010B92F
		public override MemberInfo[] GetMember(string name, MemberTypes type, BindingFlags bindingAttr)
		{
			throw new NotSupportedException(Environment.GetResourceString("NotSupported_NonReflectedType"));
		}

		// Token: 0x06004A9B RID: 19099 RVA: 0x0010D740 File Offset: 0x0010B940
		public override MemberInfo[] GetMembers(BindingFlags bindingAttr)
		{
			throw new NotSupportedException(Environment.GetResourceString("NotSupported_NonReflectedType"));
		}

		// Token: 0x06004A9C RID: 19100 RVA: 0x0010D751 File Offset: 0x0010B951
		[ComVisible(true)]
		public override InterfaceMapping GetInterfaceMap(Type interfaceType)
		{
			throw new NotSupportedException(Environment.GetResourceString("NotSupported_NonReflectedType"));
		}

		// Token: 0x06004A9D RID: 19101 RVA: 0x0010D762 File Offset: 0x0010B962
		public override EventInfo[] GetEvents(BindingFlags bindingAttr)
		{
			throw new NotSupportedException(Environment.GetResourceString("NotSupported_NonReflectedType"));
		}

		// Token: 0x06004A9E RID: 19102 RVA: 0x0010D774 File Offset: 0x0010B974
		protected override TypeAttributes GetAttributeFlagsImpl()
		{
			Type baseType = this.m_baseType;
			while (baseType is SymbolType)
			{
				baseType = ((SymbolType)baseType).m_baseType;
			}
			return baseType.Attributes;
		}

		// Token: 0x06004A9F RID: 19103 RVA: 0x0010D7A4 File Offset: 0x0010B9A4
		protected override bool IsArrayImpl()
		{
			return this.m_typeKind == TypeKind.IsArray;
		}

		// Token: 0x06004AA0 RID: 19104 RVA: 0x0010D7AF File Offset: 0x0010B9AF
		protected override bool IsPointerImpl()
		{
			return this.m_typeKind == TypeKind.IsPointer;
		}

		// Token: 0x06004AA1 RID: 19105 RVA: 0x0010D7BA File Offset: 0x0010B9BA
		protected override bool IsByRefImpl()
		{
			return this.m_typeKind == TypeKind.IsByRef;
		}

		// Token: 0x06004AA2 RID: 19106 RVA: 0x0010D7C5 File Offset: 0x0010B9C5
		protected override bool IsPrimitiveImpl()
		{
			return false;
		}

		// Token: 0x06004AA3 RID: 19107 RVA: 0x0010D7C8 File Offset: 0x0010B9C8
		protected override bool IsValueTypeImpl()
		{
			return false;
		}

		// Token: 0x06004AA4 RID: 19108 RVA: 0x0010D7CB File Offset: 0x0010B9CB
		protected override bool IsCOMObjectImpl()
		{
			return false;
		}

		// Token: 0x17000BCC RID: 3020
		// (get) Token: 0x06004AA5 RID: 19109 RVA: 0x0010D7CE File Offset: 0x0010B9CE
		public override bool IsConstructedGenericType
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06004AA6 RID: 19110 RVA: 0x0010D7D1 File Offset: 0x0010B9D1
		public override Type GetElementType()
		{
			return this.m_baseType;
		}

		// Token: 0x06004AA7 RID: 19111 RVA: 0x0010D7D9 File Offset: 0x0010B9D9
		protected override bool HasElementTypeImpl()
		{
			return this.m_baseType != null;
		}

		// Token: 0x17000BCD RID: 3021
		// (get) Token: 0x06004AA8 RID: 19112 RVA: 0x0010D7E7 File Offset: 0x0010B9E7
		public override Type UnderlyingSystemType
		{
			get
			{
				return this;
			}
		}

		// Token: 0x06004AA9 RID: 19113 RVA: 0x0010D7EA File Offset: 0x0010B9EA
		public override object[] GetCustomAttributes(bool inherit)
		{
			throw new NotSupportedException(Environment.GetResourceString("NotSupported_NonReflectedType"));
		}

		// Token: 0x06004AAA RID: 19114 RVA: 0x0010D7FB File Offset: 0x0010B9FB
		public override object[] GetCustomAttributes(Type attributeType, bool inherit)
		{
			throw new NotSupportedException(Environment.GetResourceString("NotSupported_NonReflectedType"));
		}

		// Token: 0x06004AAB RID: 19115 RVA: 0x0010D80C File Offset: 0x0010BA0C
		public override bool IsDefined(Type attributeType, bool inherit)
		{
			throw new NotSupportedException(Environment.GetResourceString("NotSupported_NonReflectedType"));
		}

		// Token: 0x04001E84 RID: 7812
		internal TypeKind m_typeKind;

		// Token: 0x04001E85 RID: 7813
		internal Type m_baseType;

		// Token: 0x04001E86 RID: 7814
		internal int m_cRank;

		// Token: 0x04001E87 RID: 7815
		internal int[] m_iaLowerBound;

		// Token: 0x04001E88 RID: 7816
		internal int[] m_iaUpperBound;

		// Token: 0x04001E89 RID: 7817
		private char[] m_bFormat;

		// Token: 0x04001E8A RID: 7818
		private bool m_isSzArray = true;
	}
}
