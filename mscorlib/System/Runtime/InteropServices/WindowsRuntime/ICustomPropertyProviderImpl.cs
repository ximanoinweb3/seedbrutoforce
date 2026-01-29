using System;
using System.Reflection;
using System.Security;
using System.StubHelpers;

namespace System.Runtime.InteropServices.WindowsRuntime
{
	// Token: 0x020009DF RID: 2527
	internal static class ICustomPropertyProviderImpl
	{
		// Token: 0x0600645B RID: 25691 RVA: 0x00154A1C File Offset: 0x00152C1C
		internal static ICustomProperty CreateProperty(object target, string propertyName)
		{
			PropertyInfo property = target.GetType().GetProperty(propertyName, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public);
			if (property == null)
			{
				return null;
			}
			return new CustomPropertyImpl(property);
		}

		// Token: 0x0600645C RID: 25692 RVA: 0x00154A4C File Offset: 0x00152C4C
		[SecurityCritical]
		internal unsafe static ICustomProperty CreateIndexedProperty(object target, string propertyName, TypeNameNative* pIndexedParamType)
		{
			Type indexedParamType = null;
			SystemTypeMarshaler.ConvertToManaged(pIndexedParamType, ref indexedParamType);
			return ICustomPropertyProviderImpl.CreateIndexedProperty(target, propertyName, indexedParamType);
		}

		// Token: 0x0600645D RID: 25693 RVA: 0x00154A6C File Offset: 0x00152C6C
		internal static ICustomProperty CreateIndexedProperty(object target, string propertyName, Type indexedParamType)
		{
			PropertyInfo property = target.GetType().GetProperty(propertyName, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public, null, null, new Type[]
			{
				indexedParamType
			}, null);
			if (property == null)
			{
				return null;
			}
			return new CustomPropertyImpl(property);
		}

		// Token: 0x0600645E RID: 25694 RVA: 0x00154AA6 File Offset: 0x00152CA6
		[SecurityCritical]
		internal unsafe static void GetType(object target, TypeNameNative* pIndexedParamType)
		{
			SystemTypeMarshaler.ConvertToNative(target.GetType(), pIndexedParamType);
		}
	}
}
