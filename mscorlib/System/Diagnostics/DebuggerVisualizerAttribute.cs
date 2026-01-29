using System;
using System.Runtime.InteropServices;

namespace System.Diagnostics
{
	// Token: 0x020003C3 RID: 963
	[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class | AttributeTargets.Struct, AllowMultiple = true)]
	[ComVisible(true)]
	public sealed class DebuggerVisualizerAttribute : Attribute
	{
		// Token: 0x060031FB RID: 12795 RVA: 0x000C0342 File Offset: 0x000BE542
		public DebuggerVisualizerAttribute(string visualizerTypeName)
		{
			this.visualizerName = visualizerTypeName;
		}

		// Token: 0x060031FC RID: 12796 RVA: 0x000C0351 File Offset: 0x000BE551
		public DebuggerVisualizerAttribute(string visualizerTypeName, string visualizerObjectSourceTypeName)
		{
			this.visualizerName = visualizerTypeName;
			this.visualizerObjectSourceName = visualizerObjectSourceTypeName;
		}

		// Token: 0x060031FD RID: 12797 RVA: 0x000C0367 File Offset: 0x000BE567
		public DebuggerVisualizerAttribute(string visualizerTypeName, Type visualizerObjectSource)
		{
			if (visualizerObjectSource == null)
			{
				throw new ArgumentNullException("visualizerObjectSource");
			}
			this.visualizerName = visualizerTypeName;
			this.visualizerObjectSourceName = visualizerObjectSource.AssemblyQualifiedName;
		}

		// Token: 0x060031FE RID: 12798 RVA: 0x000C0396 File Offset: 0x000BE596
		public DebuggerVisualizerAttribute(Type visualizer)
		{
			if (visualizer == null)
			{
				throw new ArgumentNullException("visualizer");
			}
			this.visualizerName = visualizer.AssemblyQualifiedName;
		}

		// Token: 0x060031FF RID: 12799 RVA: 0x000C03C0 File Offset: 0x000BE5C0
		public DebuggerVisualizerAttribute(Type visualizer, Type visualizerObjectSource)
		{
			if (visualizer == null)
			{
				throw new ArgumentNullException("visualizer");
			}
			if (visualizerObjectSource == null)
			{
				throw new ArgumentNullException("visualizerObjectSource");
			}
			this.visualizerName = visualizer.AssemblyQualifiedName;
			this.visualizerObjectSourceName = visualizerObjectSource.AssemblyQualifiedName;
		}

		// Token: 0x06003200 RID: 12800 RVA: 0x000C0413 File Offset: 0x000BE613
		public DebuggerVisualizerAttribute(Type visualizer, string visualizerObjectSourceTypeName)
		{
			if (visualizer == null)
			{
				throw new ArgumentNullException("visualizer");
			}
			this.visualizerName = visualizer.AssemblyQualifiedName;
			this.visualizerObjectSourceName = visualizerObjectSourceTypeName;
		}

		// Token: 0x17000767 RID: 1895
		// (get) Token: 0x06003201 RID: 12801 RVA: 0x000C0442 File Offset: 0x000BE642
		public string VisualizerObjectSourceTypeName
		{
			get
			{
				return this.visualizerObjectSourceName;
			}
		}

		// Token: 0x17000768 RID: 1896
		// (get) Token: 0x06003202 RID: 12802 RVA: 0x000C044A File Offset: 0x000BE64A
		public string VisualizerTypeName
		{
			get
			{
				return this.visualizerName;
			}
		}

		// Token: 0x17000769 RID: 1897
		// (get) Token: 0x06003203 RID: 12803 RVA: 0x000C0452 File Offset: 0x000BE652
		// (set) Token: 0x06003204 RID: 12804 RVA: 0x000C045A File Offset: 0x000BE65A
		public string Description
		{
			get
			{
				return this.description;
			}
			set
			{
				this.description = value;
			}
		}

		// Token: 0x1700076A RID: 1898
		// (get) Token: 0x06003206 RID: 12806 RVA: 0x000C048C File Offset: 0x000BE68C
		// (set) Token: 0x06003205 RID: 12805 RVA: 0x000C0463 File Offset: 0x000BE663
		public Type Target
		{
			get
			{
				return this.target;
			}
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

		// Token: 0x1700076B RID: 1899
		// (get) Token: 0x06003208 RID: 12808 RVA: 0x000C049D File Offset: 0x000BE69D
		// (set) Token: 0x06003207 RID: 12807 RVA: 0x000C0494 File Offset: 0x000BE694
		public string TargetTypeName
		{
			get
			{
				return this.targetName;
			}
			set
			{
				this.targetName = value;
			}
		}

		// Token: 0x040015F5 RID: 5621
		private string visualizerObjectSourceName;

		// Token: 0x040015F6 RID: 5622
		private string visualizerName;

		// Token: 0x040015F7 RID: 5623
		private string description;

		// Token: 0x040015F8 RID: 5624
		private string targetName;

		// Token: 0x040015F9 RID: 5625
		private Type target;
	}
}
