using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Security;

namespace System.Runtime.InteropServices.WindowsRuntime
{
	// Token: 0x020009BE RID: 2494
	[DebuggerDisplay("Size = {Size}")]
	internal sealed class IReadOnlyDictionaryToIMapViewAdapter
	{
		// Token: 0x0600637B RID: 25467 RVA: 0x001523A4 File Offset: 0x001505A4
		private IReadOnlyDictionaryToIMapViewAdapter()
		{
		}

		// Token: 0x0600637C RID: 25468 RVA: 0x001523AC File Offset: 0x001505AC
		[SecurityCritical]
		internal V Lookup<K, V>(K key)
		{
			IReadOnlyDictionary<K, V> readOnlyDictionary = JitHelpers.UnsafeCast<IReadOnlyDictionary<K, V>>(this);
			V result;
			if (!readOnlyDictionary.TryGetValue(key, out result))
			{
				Exception ex = new KeyNotFoundException(Environment.GetResourceString("Arg_KeyNotFound"));
				ex.SetErrorCode(-2147483637);
				throw ex;
			}
			return result;
		}

		// Token: 0x0600637D RID: 25469 RVA: 0x001523EC File Offset: 0x001505EC
		[SecurityCritical]
		internal uint Size<K, V>()
		{
			IReadOnlyDictionary<K, V> readOnlyDictionary = JitHelpers.UnsafeCast<IReadOnlyDictionary<K, V>>(this);
			return (uint)readOnlyDictionary.Count;
		}

		// Token: 0x0600637E RID: 25470 RVA: 0x00152408 File Offset: 0x00150608
		[SecurityCritical]
		internal bool HasKey<K, V>(K key)
		{
			IReadOnlyDictionary<K, V> readOnlyDictionary = JitHelpers.UnsafeCast<IReadOnlyDictionary<K, V>>(this);
			return readOnlyDictionary.ContainsKey(key);
		}

		// Token: 0x0600637F RID: 25471 RVA: 0x00152424 File Offset: 0x00150624
		[SecurityCritical]
		internal void Split<K, V>(out IMapView<K, V> first, out IMapView<K, V> second)
		{
			IReadOnlyDictionary<K, V> readOnlyDictionary = JitHelpers.UnsafeCast<IReadOnlyDictionary<K, V>>(this);
			if (readOnlyDictionary.Count < 2)
			{
				first = null;
				second = null;
				return;
			}
			ConstantSplittableMap<K, V> constantSplittableMap = readOnlyDictionary as ConstantSplittableMap<!!0, !!1>;
			if (constantSplittableMap == null)
			{
				constantSplittableMap = new ConstantSplittableMap<!!0, !!1>(readOnlyDictionary);
			}
			constantSplittableMap.Split(out first, out second);
		}
	}
}
