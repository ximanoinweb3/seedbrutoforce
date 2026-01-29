using System;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security;

namespace System.Runtime.Serialization.Formatters
{
	// Token: 0x02000736 RID: 1846
	[SecurityCritical]
	[ComVisible(true)]
	public sealed class InternalST
	{
		// Token: 0x060051E3 RID: 20963 RVA: 0x0011F143 File Offset: 0x0011D343
		private InternalST()
		{
		}

		// Token: 0x060051E4 RID: 20964 RVA: 0x0011F14B File Offset: 0x0011D34B
		[Conditional("_LOGGING")]
		public static void InfoSoap(params object[] messages)
		{
		}

		// Token: 0x060051E5 RID: 20965 RVA: 0x0011F14D File Offset: 0x0011D34D
		public static bool SoapCheckEnabled()
		{
			return BCLDebug.CheckEnabled("Soap");
		}

		// Token: 0x060051E6 RID: 20966 RVA: 0x0011F15C File Offset: 0x0011D35C
		[Conditional("SER_LOGGING")]
		public static void Soap(params object[] messages)
		{
			if (!(messages[0] is string))
			{
				messages[0] = messages[0].GetType().Name + " ";
				return;
			}
			int num = 0;
			object obj = messages[0];
			messages[num] = ((obj != null) ? obj.ToString() : null) + " ";
		}

		// Token: 0x060051E7 RID: 20967 RVA: 0x0011F1AA File Offset: 0x0011D3AA
		[Conditional("_DEBUG")]
		public static void SoapAssert(bool condition, string message)
		{
		}

		// Token: 0x060051E8 RID: 20968 RVA: 0x0011F1AC File Offset: 0x0011D3AC
		public static void SerializationSetValue(FieldInfo fi, object target, object value)
		{
			if (fi == null)
			{
				throw new ArgumentNullException("fi");
			}
			if (target == null)
			{
				throw new ArgumentNullException("target");
			}
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			FormatterServices.SerializationSetValue(fi, target, value);
		}

		// Token: 0x060051E9 RID: 20969 RVA: 0x0011F1E6 File Offset: 0x0011D3E6
		public static Assembly LoadAssemblyFromString(string assemblyString)
		{
			return FormatterServices.LoadAssemblyFromString(assemblyString);
		}
	}
}
