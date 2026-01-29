using System;
using System.Globalization;

namespace System.Reflection.Emit
{
	// Token: 0x0200063D RID: 1597
	internal sealed class FieldOnTypeBuilderInstantiation : FieldInfo
	{
		// Token: 0x06004DCB RID: 19915 RVA: 0x001174C0 File Offset: 0x001156C0
		internal static FieldInfo GetField(FieldInfo Field, TypeBuilderInstantiation type)
		{
			FieldInfo fieldInfo;
			if (type.m_hashtable.Contains(Field))
			{
				fieldInfo = (type.m_hashtable[Field] as FieldInfo);
			}
			else
			{
				fieldInfo = new FieldOnTypeBuilderInstantiation(Field, type);
				type.m_hashtable[Field] = fieldInfo;
			}
			return fieldInfo;
		}

		// Token: 0x06004DCC RID: 19916 RVA: 0x00117507 File Offset: 0x00115707
		internal FieldOnTypeBuilderInstantiation(FieldInfo field, TypeBuilderInstantiation type)
		{
			this.m_field = field;
			this.m_type = type;
		}

		// Token: 0x17000C71 RID: 3185
		// (get) Token: 0x06004DCD RID: 19917 RVA: 0x0011751D File Offset: 0x0011571D
		internal FieldInfo FieldInfo
		{
			get
			{
				return this.m_field;
			}
		}

		// Token: 0x17000C72 RID: 3186
		// (get) Token: 0x06004DCE RID: 19918 RVA: 0x00117525 File Offset: 0x00115725
		public override MemberTypes MemberType
		{
			get
			{
				return MemberTypes.Field;
			}
		}

		// Token: 0x17000C73 RID: 3187
		// (get) Token: 0x06004DCF RID: 19919 RVA: 0x00117528 File Offset: 0x00115728
		public override string Name
		{
			get
			{
				return this.m_field.Name;
			}
		}

		// Token: 0x17000C74 RID: 3188
		// (get) Token: 0x06004DD0 RID: 19920 RVA: 0x00117535 File Offset: 0x00115735
		public override Type DeclaringType
		{
			get
			{
				return this.m_type;
			}
		}

		// Token: 0x17000C75 RID: 3189
		// (get) Token: 0x06004DD1 RID: 19921 RVA: 0x0011753D File Offset: 0x0011573D
		public override Type ReflectedType
		{
			get
			{
				return this.m_type;
			}
		}

		// Token: 0x06004DD2 RID: 19922 RVA: 0x00117545 File Offset: 0x00115745
		public override object[] GetCustomAttributes(bool inherit)
		{
			return this.m_field.GetCustomAttributes(inherit);
		}

		// Token: 0x06004DD3 RID: 19923 RVA: 0x00117553 File Offset: 0x00115753
		public override object[] GetCustomAttributes(Type attributeType, bool inherit)
		{
			return this.m_field.GetCustomAttributes(attributeType, inherit);
		}

		// Token: 0x06004DD4 RID: 19924 RVA: 0x00117562 File Offset: 0x00115762
		public override bool IsDefined(Type attributeType, bool inherit)
		{
			return this.m_field.IsDefined(attributeType, inherit);
		}

		// Token: 0x17000C76 RID: 3190
		// (get) Token: 0x06004DD5 RID: 19925 RVA: 0x00117574 File Offset: 0x00115774
		internal int MetadataTokenInternal
		{
			get
			{
				FieldBuilder fieldBuilder = this.m_field as FieldBuilder;
				if (fieldBuilder != null)
				{
					return fieldBuilder.MetadataTokenInternal;
				}
				return this.m_field.MetadataToken;
			}
		}

		// Token: 0x17000C77 RID: 3191
		// (get) Token: 0x06004DD6 RID: 19926 RVA: 0x001175A8 File Offset: 0x001157A8
		public override Module Module
		{
			get
			{
				return this.m_field.Module;
			}
		}

		// Token: 0x06004DD7 RID: 19927 RVA: 0x001175B5 File Offset: 0x001157B5
		public new Type GetType()
		{
			return base.GetType();
		}

		// Token: 0x06004DD8 RID: 19928 RVA: 0x001175BD File Offset: 0x001157BD
		public override Type[] GetRequiredCustomModifiers()
		{
			return this.m_field.GetRequiredCustomModifiers();
		}

		// Token: 0x06004DD9 RID: 19929 RVA: 0x001175CA File Offset: 0x001157CA
		public override Type[] GetOptionalCustomModifiers()
		{
			return this.m_field.GetOptionalCustomModifiers();
		}

		// Token: 0x06004DDA RID: 19930 RVA: 0x001175D7 File Offset: 0x001157D7
		public override void SetValueDirect(TypedReference obj, object value)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06004DDB RID: 19931 RVA: 0x001175DE File Offset: 0x001157DE
		public override object GetValueDirect(TypedReference obj)
		{
			throw new NotImplementedException();
		}

		// Token: 0x17000C78 RID: 3192
		// (get) Token: 0x06004DDC RID: 19932 RVA: 0x001175E5 File Offset: 0x001157E5
		public override RuntimeFieldHandle FieldHandle
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17000C79 RID: 3193
		// (get) Token: 0x06004DDD RID: 19933 RVA: 0x001175EC File Offset: 0x001157EC
		public override Type FieldType
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x06004DDE RID: 19934 RVA: 0x001175F3 File Offset: 0x001157F3
		public override object GetValue(object obj)
		{
			throw new InvalidOperationException();
		}

		// Token: 0x06004DDF RID: 19935 RVA: 0x001175FA File Offset: 0x001157FA
		public override void SetValue(object obj, object value, BindingFlags invokeAttr, Binder binder, CultureInfo culture)
		{
			throw new InvalidOperationException();
		}

		// Token: 0x17000C7A RID: 3194
		// (get) Token: 0x06004DE0 RID: 19936 RVA: 0x00117601 File Offset: 0x00115801
		public override FieldAttributes Attributes
		{
			get
			{
				return this.m_field.Attributes;
			}
		}

		// Token: 0x0400211E RID: 8478
		private FieldInfo m_field;

		// Token: 0x0400211F RID: 8479
		private TypeBuilderInstantiation m_type;
	}
}
