using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Remoting.Contexts;
using System.Threading;

namespace System.Runtime.Remoting
{
	// Token: 0x02000797 RID: 1943
	[ComVisible(true)]
	public class WellKnownServiceTypeEntry : TypeEntry
	{
		// Token: 0x060054E0 RID: 21728 RVA: 0x0012C908 File Offset: 0x0012AB08
		public WellKnownServiceTypeEntry(string typeName, string assemblyName, string objectUri, WellKnownObjectMode mode)
		{
			if (typeName == null)
			{
				throw new ArgumentNullException("typeName");
			}
			if (assemblyName == null)
			{
				throw new ArgumentNullException("assemblyName");
			}
			if (objectUri == null)
			{
				throw new ArgumentNullException("objectUri");
			}
			base.TypeName = typeName;
			base.AssemblyName = assemblyName;
			this._objectUri = objectUri;
			this._mode = mode;
		}

		// Token: 0x060054E1 RID: 21729 RVA: 0x0012C964 File Offset: 0x0012AB64
		public WellKnownServiceTypeEntry(Type type, string objectUri, WellKnownObjectMode mode)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			if (objectUri == null)
			{
				throw new ArgumentNullException("objectUri");
			}
			if (!(type is RuntimeType))
			{
				throw new ArgumentException(Environment.GetResourceString("Argument_MustBeRuntimeType"));
			}
			base.TypeName = type.FullName;
			base.AssemblyName = type.Module.Assembly.FullName;
			this._objectUri = objectUri;
			this._mode = mode;
		}

		// Token: 0x17000E1C RID: 3612
		// (get) Token: 0x060054E2 RID: 21730 RVA: 0x0012C9E1 File Offset: 0x0012ABE1
		public string ObjectUri
		{
			get
			{
				return this._objectUri;
			}
		}

		// Token: 0x17000E1D RID: 3613
		// (get) Token: 0x060054E3 RID: 21731 RVA: 0x0012C9E9 File Offset: 0x0012ABE9
		public WellKnownObjectMode Mode
		{
			get
			{
				return this._mode;
			}
		}

		// Token: 0x17000E1E RID: 3614
		// (get) Token: 0x060054E4 RID: 21732 RVA: 0x0012C9F4 File Offset: 0x0012ABF4
		public Type ObjectType
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			get
			{
				StackCrawlMark stackCrawlMark = StackCrawlMark.LookForMyCaller;
				return RuntimeTypeHandle.GetTypeByName(base.TypeName + ", " + base.AssemblyName, ref stackCrawlMark);
			}
		}

		// Token: 0x17000E1F RID: 3615
		// (get) Token: 0x060054E5 RID: 21733 RVA: 0x0012CA20 File Offset: 0x0012AC20
		// (set) Token: 0x060054E6 RID: 21734 RVA: 0x0012CA28 File Offset: 0x0012AC28
		public IContextAttribute[] ContextAttributes
		{
			get
			{
				return this._contextAttributes;
			}
			set
			{
				this._contextAttributes = value;
			}
		}

		// Token: 0x060054E7 RID: 21735 RVA: 0x0012CA34 File Offset: 0x0012AC34
		public override string ToString()
		{
			return string.Concat(new string[]
			{
				"type='",
				base.TypeName,
				", ",
				base.AssemblyName,
				"'; objectUri=",
				this._objectUri,
				"; mode=",
				this._mode.ToString()
			});
		}

		// Token: 0x040026CA RID: 9930
		private string _objectUri;

		// Token: 0x040026CB RID: 9931
		private WellKnownObjectMode _mode;

		// Token: 0x040026CC RID: 9932
		private IContextAttribute[] _contextAttributes;
	}
}
