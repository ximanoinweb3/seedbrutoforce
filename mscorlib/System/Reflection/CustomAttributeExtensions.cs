using System;
using System.Collections.Generic;

namespace System.Reflection
{
	// Token: 0x020005A0 RID: 1440
	[__DynamicallyInvokable]
	public static class CustomAttributeExtensions
	{
		// Token: 0x0600438F RID: 17295 RVA: 0x000F8612 File Offset: 0x000F6812
		[__DynamicallyInvokable]
		public static Attribute GetCustomAttribute(this Assembly element, Type attributeType)
		{
			return Attribute.GetCustomAttribute(element, attributeType);
		}

		// Token: 0x06004390 RID: 17296 RVA: 0x000F861B File Offset: 0x000F681B
		[__DynamicallyInvokable]
		public static Attribute GetCustomAttribute(this Module element, Type attributeType)
		{
			return Attribute.GetCustomAttribute(element, attributeType);
		}

		// Token: 0x06004391 RID: 17297 RVA: 0x000F8624 File Offset: 0x000F6824
		[__DynamicallyInvokable]
		public static Attribute GetCustomAttribute(this MemberInfo element, Type attributeType)
		{
			return Attribute.GetCustomAttribute(element, attributeType);
		}

		// Token: 0x06004392 RID: 17298 RVA: 0x000F862D File Offset: 0x000F682D
		[__DynamicallyInvokable]
		public static Attribute GetCustomAttribute(this ParameterInfo element, Type attributeType)
		{
			return Attribute.GetCustomAttribute(element, attributeType);
		}

		// Token: 0x06004393 RID: 17299 RVA: 0x000F8636 File Offset: 0x000F6836
		[__DynamicallyInvokable]
		public static T GetCustomAttribute<T>(this Assembly element) where T : Attribute
		{
			return (!!0)((object)element.GetCustomAttribute(typeof(!!0)));
		}

		// Token: 0x06004394 RID: 17300 RVA: 0x000F864D File Offset: 0x000F684D
		[__DynamicallyInvokable]
		public static T GetCustomAttribute<T>(this Module element) where T : Attribute
		{
			return (!!0)((object)element.GetCustomAttribute(typeof(!!0)));
		}

		// Token: 0x06004395 RID: 17301 RVA: 0x000F8664 File Offset: 0x000F6864
		[__DynamicallyInvokable]
		public static T GetCustomAttribute<T>(this MemberInfo element) where T : Attribute
		{
			return (!!0)((object)element.GetCustomAttribute(typeof(!!0)));
		}

		// Token: 0x06004396 RID: 17302 RVA: 0x000F867B File Offset: 0x000F687B
		[__DynamicallyInvokable]
		public static T GetCustomAttribute<T>(this ParameterInfo element) where T : Attribute
		{
			return (!!0)((object)element.GetCustomAttribute(typeof(!!0)));
		}

		// Token: 0x06004397 RID: 17303 RVA: 0x000F8692 File Offset: 0x000F6892
		[__DynamicallyInvokable]
		public static Attribute GetCustomAttribute(this MemberInfo element, Type attributeType, bool inherit)
		{
			return Attribute.GetCustomAttribute(element, attributeType, inherit);
		}

		// Token: 0x06004398 RID: 17304 RVA: 0x000F869C File Offset: 0x000F689C
		[__DynamicallyInvokable]
		public static Attribute GetCustomAttribute(this ParameterInfo element, Type attributeType, bool inherit)
		{
			return Attribute.GetCustomAttribute(element, attributeType, inherit);
		}

		// Token: 0x06004399 RID: 17305 RVA: 0x000F86A6 File Offset: 0x000F68A6
		[__DynamicallyInvokable]
		public static T GetCustomAttribute<T>(this MemberInfo element, bool inherit) where T : Attribute
		{
			return (!!0)((object)element.GetCustomAttribute(typeof(!!0), inherit));
		}

		// Token: 0x0600439A RID: 17306 RVA: 0x000F86BE File Offset: 0x000F68BE
		[__DynamicallyInvokable]
		public static T GetCustomAttribute<T>(this ParameterInfo element, bool inherit) where T : Attribute
		{
			return (!!0)((object)element.GetCustomAttribute(typeof(!!0), inherit));
		}

		// Token: 0x0600439B RID: 17307 RVA: 0x000F86D6 File Offset: 0x000F68D6
		[__DynamicallyInvokable]
		public static IEnumerable<Attribute> GetCustomAttributes(this Assembly element)
		{
			return Attribute.GetCustomAttributes(element);
		}

		// Token: 0x0600439C RID: 17308 RVA: 0x000F86DE File Offset: 0x000F68DE
		[__DynamicallyInvokable]
		public static IEnumerable<Attribute> GetCustomAttributes(this Module element)
		{
			return Attribute.GetCustomAttributes(element);
		}

		// Token: 0x0600439D RID: 17309 RVA: 0x000F86E6 File Offset: 0x000F68E6
		[__DynamicallyInvokable]
		public static IEnumerable<Attribute> GetCustomAttributes(this MemberInfo element)
		{
			return Attribute.GetCustomAttributes(element);
		}

		// Token: 0x0600439E RID: 17310 RVA: 0x000F86EE File Offset: 0x000F68EE
		[__DynamicallyInvokable]
		public static IEnumerable<Attribute> GetCustomAttributes(this ParameterInfo element)
		{
			return Attribute.GetCustomAttributes(element);
		}

		// Token: 0x0600439F RID: 17311 RVA: 0x000F86F6 File Offset: 0x000F68F6
		[__DynamicallyInvokable]
		public static IEnumerable<Attribute> GetCustomAttributes(this MemberInfo element, bool inherit)
		{
			return Attribute.GetCustomAttributes(element, inherit);
		}

		// Token: 0x060043A0 RID: 17312 RVA: 0x000F86FF File Offset: 0x000F68FF
		[__DynamicallyInvokable]
		public static IEnumerable<Attribute> GetCustomAttributes(this ParameterInfo element, bool inherit)
		{
			return Attribute.GetCustomAttributes(element, inherit);
		}

		// Token: 0x060043A1 RID: 17313 RVA: 0x000F8708 File Offset: 0x000F6908
		[__DynamicallyInvokable]
		public static IEnumerable<Attribute> GetCustomAttributes(this Assembly element, Type attributeType)
		{
			return Attribute.GetCustomAttributes(element, attributeType);
		}

		// Token: 0x060043A2 RID: 17314 RVA: 0x000F8711 File Offset: 0x000F6911
		[__DynamicallyInvokable]
		public static IEnumerable<Attribute> GetCustomAttributes(this Module element, Type attributeType)
		{
			return Attribute.GetCustomAttributes(element, attributeType);
		}

		// Token: 0x060043A3 RID: 17315 RVA: 0x000F871A File Offset: 0x000F691A
		[__DynamicallyInvokable]
		public static IEnumerable<Attribute> GetCustomAttributes(this MemberInfo element, Type attributeType)
		{
			return Attribute.GetCustomAttributes(element, attributeType);
		}

		// Token: 0x060043A4 RID: 17316 RVA: 0x000F8723 File Offset: 0x000F6923
		[__DynamicallyInvokable]
		public static IEnumerable<Attribute> GetCustomAttributes(this ParameterInfo element, Type attributeType)
		{
			return Attribute.GetCustomAttributes(element, attributeType);
		}

		// Token: 0x060043A5 RID: 17317 RVA: 0x000F872C File Offset: 0x000F692C
		[__DynamicallyInvokable]
		public static IEnumerable<T> GetCustomAttributes<T>(this Assembly element) where T : Attribute
		{
			return (IEnumerable<!!0>)element.GetCustomAttributes(typeof(!!0));
		}

		// Token: 0x060043A6 RID: 17318 RVA: 0x000F8743 File Offset: 0x000F6943
		[__DynamicallyInvokable]
		public static IEnumerable<T> GetCustomAttributes<T>(this Module element) where T : Attribute
		{
			return (IEnumerable<!!0>)element.GetCustomAttributes(typeof(!!0));
		}

		// Token: 0x060043A7 RID: 17319 RVA: 0x000F875A File Offset: 0x000F695A
		[__DynamicallyInvokable]
		public static IEnumerable<T> GetCustomAttributes<T>(this MemberInfo element) where T : Attribute
		{
			return (IEnumerable<!!0>)element.GetCustomAttributes(typeof(!!0));
		}

		// Token: 0x060043A8 RID: 17320 RVA: 0x000F8771 File Offset: 0x000F6971
		[__DynamicallyInvokable]
		public static IEnumerable<T> GetCustomAttributes<T>(this ParameterInfo element) where T : Attribute
		{
			return (IEnumerable<!!0>)element.GetCustomAttributes(typeof(!!0));
		}

		// Token: 0x060043A9 RID: 17321 RVA: 0x000F8788 File Offset: 0x000F6988
		[__DynamicallyInvokable]
		public static IEnumerable<Attribute> GetCustomAttributes(this MemberInfo element, Type attributeType, bool inherit)
		{
			return Attribute.GetCustomAttributes(element, attributeType, inherit);
		}

		// Token: 0x060043AA RID: 17322 RVA: 0x000F8792 File Offset: 0x000F6992
		[__DynamicallyInvokable]
		public static IEnumerable<Attribute> GetCustomAttributes(this ParameterInfo element, Type attributeType, bool inherit)
		{
			return Attribute.GetCustomAttributes(element, attributeType, inherit);
		}

		// Token: 0x060043AB RID: 17323 RVA: 0x000F879C File Offset: 0x000F699C
		[__DynamicallyInvokable]
		public static IEnumerable<T> GetCustomAttributes<T>(this MemberInfo element, bool inherit) where T : Attribute
		{
			return (IEnumerable<!!0>)element.GetCustomAttributes(typeof(!!0), inherit);
		}

		// Token: 0x060043AC RID: 17324 RVA: 0x000F87B4 File Offset: 0x000F69B4
		[__DynamicallyInvokable]
		public static IEnumerable<T> GetCustomAttributes<T>(this ParameterInfo element, bool inherit) where T : Attribute
		{
			return (IEnumerable<!!0>)element.GetCustomAttributes(typeof(!!0), inherit);
		}

		// Token: 0x060043AD RID: 17325 RVA: 0x000F87CC File Offset: 0x000F69CC
		[__DynamicallyInvokable]
		public static bool IsDefined(this Assembly element, Type attributeType)
		{
			return Attribute.IsDefined(element, attributeType);
		}

		// Token: 0x060043AE RID: 17326 RVA: 0x000F87D5 File Offset: 0x000F69D5
		[__DynamicallyInvokable]
		public static bool IsDefined(this Module element, Type attributeType)
		{
			return Attribute.IsDefined(element, attributeType);
		}

		// Token: 0x060043AF RID: 17327 RVA: 0x000F87DE File Offset: 0x000F69DE
		[__DynamicallyInvokable]
		public static bool IsDefined(this MemberInfo element, Type attributeType)
		{
			return Attribute.IsDefined(element, attributeType);
		}

		// Token: 0x060043B0 RID: 17328 RVA: 0x000F87E7 File Offset: 0x000F69E7
		[__DynamicallyInvokable]
		public static bool IsDefined(this ParameterInfo element, Type attributeType)
		{
			return Attribute.IsDefined(element, attributeType);
		}

		// Token: 0x060043B1 RID: 17329 RVA: 0x000F87F0 File Offset: 0x000F69F0
		[__DynamicallyInvokable]
		public static bool IsDefined(this MemberInfo element, Type attributeType, bool inherit)
		{
			return Attribute.IsDefined(element, attributeType, inherit);
		}

		// Token: 0x060043B2 RID: 17330 RVA: 0x000F87FA File Offset: 0x000F69FA
		[__DynamicallyInvokable]
		public static bool IsDefined(this ParameterInfo element, Type attributeType, bool inherit)
		{
			return Attribute.IsDefined(element, attributeType, inherit);
		}
	}
}
