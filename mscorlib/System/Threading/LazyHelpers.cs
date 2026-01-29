using System;

namespace System.Threading
{
	// Token: 0x02000512 RID: 1298
	internal static class LazyHelpers<T>
	{
		// Token: 0x06003DBE RID: 15806 RVA: 0x000E5550 File Offset: 0x000E3750
		private static T ActivatorFactorySelector()
		{
			T result;
			try
			{
				result = (!0)((object)Activator.CreateInstance(typeof(!0)));
			}
			catch (MissingMethodException)
			{
				throw new MissingMemberException(Environment.GetResourceString("Lazy_CreateValue_NoParameterlessCtorForT"));
			}
			return result;
		}

		// Token: 0x040019BB RID: 6587
		internal static Func<T> s_activatorFactorySelector = new Func<!0>(LazyHelpers<!0>.ActivatorFactorySelector);
	}
}
