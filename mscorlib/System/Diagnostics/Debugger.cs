using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using System.Threading;

namespace System.Diagnostics
{
	// Token: 0x020003B9 RID: 953
	[ComVisible(true)]
	[__DynamicallyInvokable]
	public sealed class Debugger
	{
		// Token: 0x060031D3 RID: 12755 RVA: 0x000C0095 File Offset: 0x000BE295
		[Obsolete("Do not create instances of the Debugger class.  Call the static methods directly on this type instead", true)]
		public Debugger()
		{
		}

		// Token: 0x060031D4 RID: 12756 RVA: 0x000C00A0 File Offset: 0x000BE2A0
		[SecuritySafeCritical]
		[__DynamicallyInvokable]
		public static void Break()
		{
			if (!Debugger.IsAttached)
			{
				try
				{
					new SecurityPermission(SecurityPermissionFlag.UnmanagedCode).Demand();
				}
				catch (SecurityException)
				{
					return;
				}
			}
			Debugger.BreakInternal();
		}

		// Token: 0x060031D5 RID: 12757 RVA: 0x000C00DC File Offset: 0x000BE2DC
		[SecuritySafeCritical]
		private static void BreakCanThrow()
		{
			if (!Debugger.IsAttached)
			{
				new SecurityPermission(SecurityPermissionFlag.UnmanagedCode).Demand();
			}
			Debugger.BreakInternal();
		}

		// Token: 0x060031D6 RID: 12758
		[SecurityCritical]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void BreakInternal();

		// Token: 0x060031D7 RID: 12759 RVA: 0x000C00F8 File Offset: 0x000BE2F8
		[SecuritySafeCritical]
		[__DynamicallyInvokable]
		public static bool Launch()
		{
			if (Debugger.IsAttached)
			{
				return true;
			}
			try
			{
				new SecurityPermission(SecurityPermissionFlag.UnmanagedCode).Demand();
			}
			catch (SecurityException)
			{
				return false;
			}
			return Debugger.LaunchInternal();
		}

		// Token: 0x060031D8 RID: 12760 RVA: 0x000C0138 File Offset: 0x000BE338
		[MethodImpl(MethodImplOptions.NoInlining)]
		private static void NotifyOfCrossThreadDependencySlow()
		{
			Debugger.CrossThreadDependencyNotification data = new Debugger.CrossThreadDependencyNotification();
			Debugger.CustomNotification(data);
			if (Debugger.s_triggerThreadAbortExceptionForDebugger)
			{
				throw new ThreadAbortException();
			}
		}

		// Token: 0x060031D9 RID: 12761 RVA: 0x000C015E File Offset: 0x000BE35E
		[ComVisible(false)]
		public static void NotifyOfCrossThreadDependency()
		{
			if (Debugger.IsAttached)
			{
				Debugger.NotifyOfCrossThreadDependencySlow();
			}
		}

		// Token: 0x060031DA RID: 12762
		[SecurityCritical]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern bool LaunchInternal();

		// Token: 0x1700075A RID: 1882
		// (get) Token: 0x060031DB RID: 12763
		[__DynamicallyInvokable]
		public static extern bool IsAttached { [SecuritySafeCritical] [__DynamicallyInvokable] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060031DC RID: 12764
		[SecuritySafeCritical]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern void Log(int level, string category, string message);

		// Token: 0x060031DD RID: 12765
		[SecuritySafeCritical]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern bool IsLogging();

		// Token: 0x060031DE RID: 12766
		[SecuritySafeCritical]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void CustomNotification(ICustomDebuggerNotification data);

		// Token: 0x040015E5 RID: 5605
		private static bool s_triggerThreadAbortExceptionForDebugger;

		// Token: 0x040015E6 RID: 5606
		public static readonly string DefaultCategory;

		// Token: 0x02000B49 RID: 2889
		private class CrossThreadDependencyNotification : ICustomDebuggerNotification
		{
		}
	}
}
