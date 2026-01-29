using System;
using System.IO;
using System.Runtime.InteropServices;

namespace System.Reflection.Emit
{
	// Token: 0x020005FC RID: 1532
	internal sealed class InternalAssemblyBuilder : RuntimeAssembly
	{
		// Token: 0x060047DC RID: 18396 RVA: 0x001033AB File Offset: 0x001015AB
		private InternalAssemblyBuilder()
		{
		}

		// Token: 0x060047DD RID: 18397 RVA: 0x001033B3 File Offset: 0x001015B3
		public override bool Equals(object obj)
		{
			if (obj == null)
			{
				return false;
			}
			if (obj is InternalAssemblyBuilder)
			{
				return this == obj;
			}
			return obj.Equals(this);
		}

		// Token: 0x060047DE RID: 18398 RVA: 0x001033CE File Offset: 0x001015CE
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x060047DF RID: 18399 RVA: 0x001033D6 File Offset: 0x001015D6
		public override string[] GetManifestResourceNames()
		{
			throw new NotSupportedException(Environment.GetResourceString("NotSupported_DynamicAssembly"));
		}

		// Token: 0x060047E0 RID: 18400 RVA: 0x001033E7 File Offset: 0x001015E7
		public override FileStream GetFile(string name)
		{
			throw new NotSupportedException(Environment.GetResourceString("NotSupported_DynamicAssembly"));
		}

		// Token: 0x060047E1 RID: 18401 RVA: 0x001033F8 File Offset: 0x001015F8
		public override FileStream[] GetFiles(bool getResourceModules)
		{
			throw new NotSupportedException(Environment.GetResourceString("NotSupported_DynamicAssembly"));
		}

		// Token: 0x060047E2 RID: 18402 RVA: 0x00103409 File Offset: 0x00101609
		public override Stream GetManifestResourceStream(Type type, string name)
		{
			throw new NotSupportedException(Environment.GetResourceString("NotSupported_DynamicAssembly"));
		}

		// Token: 0x060047E3 RID: 18403 RVA: 0x0010341A File Offset: 0x0010161A
		public override Stream GetManifestResourceStream(string name)
		{
			throw new NotSupportedException(Environment.GetResourceString("NotSupported_DynamicAssembly"));
		}

		// Token: 0x060047E4 RID: 18404 RVA: 0x0010342B File Offset: 0x0010162B
		public override ManifestResourceInfo GetManifestResourceInfo(string resourceName)
		{
			throw new NotSupportedException(Environment.GetResourceString("NotSupported_DynamicAssembly"));
		}

		// Token: 0x17000B54 RID: 2900
		// (get) Token: 0x060047E5 RID: 18405 RVA: 0x0010343C File Offset: 0x0010163C
		public override string Location
		{
			get
			{
				throw new NotSupportedException(Environment.GetResourceString("NotSupported_DynamicAssembly"));
			}
		}

		// Token: 0x17000B55 RID: 2901
		// (get) Token: 0x060047E6 RID: 18406 RVA: 0x0010344D File Offset: 0x0010164D
		public override string CodeBase
		{
			get
			{
				throw new NotSupportedException(Environment.GetResourceString("NotSupported_DynamicAssembly"));
			}
		}

		// Token: 0x060047E7 RID: 18407 RVA: 0x0010345E File Offset: 0x0010165E
		public override Type[] GetExportedTypes()
		{
			throw new NotSupportedException(Environment.GetResourceString("NotSupported_DynamicAssembly"));
		}

		// Token: 0x17000B56 RID: 2902
		// (get) Token: 0x060047E8 RID: 18408 RVA: 0x0010346F File Offset: 0x0010166F
		public override string ImageRuntimeVersion
		{
			get
			{
				return RuntimeEnvironment.GetSystemVersion();
			}
		}
	}
}
