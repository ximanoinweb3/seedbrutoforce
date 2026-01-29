using System;
using System.Runtime.InteropServices;

namespace System.Diagnostics
{
	// Token: 0x020003C1 RID: 961
	[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class | AttributeTargets.Struct, AllowMultiple = true)]
	[ComVisible(true)]
	[__DynamicallyInvokable]
	public sealed class DebuggerTypeProxyAttribute : Attribute
	{
		// Token: 0x060031EA RID: 12778 RVA: 0x000C0220 File Offset: 0x000BE420
		[__DynamicallyInvokable]
		public DebuggerTypeProxyAttribute(Type type)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			this.typeName = type.AssemblyQualifiedName;
		}

		// Token: 0x060031EB RID: 12779 RVA: 0x000C0248 File Offset: 0x000BE448
		[__DynamicallyInvokable]
		public DebuggerTypeProxyAttribute(string typeName)
		{
			this.typeName = typeName;
		}

		// Token: 0x1700075F RID: 1887
		// (get) Token: 0x060031EC RID: 12780 RVA: 0x000C0257 File Offset: 0x000BE457
		[__DynamicallyInvokable]
		public string ProxyTypeName
		{
			[__DynamicallyInvokable]
			get
			{
				return this.typeName;
			}
		}

		// Token: 0x17000760 RID: 1888
		// (get) Token: 0x060031EE RID: 12782 RVA: 0x000C0288 File Offset: 0x000BE488
		// (set) Token: 0x060031ED RID: 12781 RVA: 0x000C025F File Offset: 0x000BE45F
		[__DynamicallyInvokable]
		public Type Target
		{
			[__DynamicallyInvokable]
			get
			{
				return this.target;
			}
			[__DynamicallyInvokable]
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this.targetName = value.AssemblyQualifiedName;
				this.target = value;
			}
		}

		// Token: 0x17000761 RID: 1889
		// (get) Token: 0x060031EF RID: 12783 RVA: 0x000C0290 File Offset: 0x000BE490
		// (set) Token: 0x060031F0 RID: 12784 RVA: 0x000C0298 File Offset: 0x000BE498
		[__DynamicallyInvokable]
		public string TargetTypeName
		{
			[__DynamicallyInvokable]
			get
			{
				return this.targetName;
			}
			[__DynamicallyInvokable]
			set
			{
				this.targetName = value;
			}
		}

		// Token: 0x040015ED RID: 5613
		private string typeName;

		// Token: 0x040015EE RID: 5614
		private string targetName;

		// Token: 0x040015EF RID: 5615
		private Type target;
	}
}
