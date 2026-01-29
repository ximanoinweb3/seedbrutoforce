using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x0200097D RID: 2429
	public struct OSPlatform : IEquatable<OSPlatform>
	{
		// Token: 0x17001101 RID: 4353
		// (get) Token: 0x060061D2 RID: 25042 RVA: 0x0014CCC8 File Offset: 0x0014AEC8
		public static OSPlatform Linux { get; } = new OSPlatform("LINUX");

		// Token: 0x17001102 RID: 4354
		// (get) Token: 0x060061D3 RID: 25043 RVA: 0x0014CCCF File Offset: 0x0014AECF
		public static OSPlatform OSX { get; } = new OSPlatform("OSX");

		// Token: 0x17001103 RID: 4355
		// (get) Token: 0x060061D4 RID: 25044 RVA: 0x0014CCD6 File Offset: 0x0014AED6
		public static OSPlatform Windows { get; } = new OSPlatform("WINDOWS");

		// Token: 0x060061D5 RID: 25045 RVA: 0x0014CCDD File Offset: 0x0014AEDD
		private OSPlatform(string osPlatform)
		{
			if (osPlatform == null)
			{
				throw new ArgumentNullException("osPlatform");
			}
			if (osPlatform.Length == 0)
			{
				throw new ArgumentException(Environment.GetResourceString("Argument_EmptyValue"), "osPlatform");
			}
			this._osPlatform = osPlatform;
		}

		// Token: 0x060061D6 RID: 25046 RVA: 0x0014CD11 File Offset: 0x0014AF11
		public static OSPlatform Create(string osPlatform)
		{
			return new OSPlatform(osPlatform);
		}

		// Token: 0x060061D7 RID: 25047 RVA: 0x0014CD19 File Offset: 0x0014AF19
		public bool Equals(OSPlatform other)
		{
			return this.Equals(other._osPlatform);
		}

		// Token: 0x060061D8 RID: 25048 RVA: 0x0014CD27 File Offset: 0x0014AF27
		internal bool Equals(string other)
		{
			return string.Equals(this._osPlatform, other, StringComparison.Ordinal);
		}

		// Token: 0x060061D9 RID: 25049 RVA: 0x0014CD36 File Offset: 0x0014AF36
		public override bool Equals(object obj)
		{
			return obj is OSPlatform && this.Equals((OSPlatform)obj);
		}

		// Token: 0x060061DA RID: 25050 RVA: 0x0014CD4E File Offset: 0x0014AF4E
		public override int GetHashCode()
		{
			if (this._osPlatform != null)
			{
				return this._osPlatform.GetHashCode();
			}
			return 0;
		}

		// Token: 0x060061DB RID: 25051 RVA: 0x0014CD65 File Offset: 0x0014AF65
		public override string ToString()
		{
			return this._osPlatform ?? string.Empty;
		}

		// Token: 0x060061DC RID: 25052 RVA: 0x0014CD76 File Offset: 0x0014AF76
		public static bool operator ==(OSPlatform left, OSPlatform right)
		{
			return left.Equals(right);
		}

		// Token: 0x060061DD RID: 25053 RVA: 0x0014CD80 File Offset: 0x0014AF80
		public static bool operator !=(OSPlatform left, OSPlatform right)
		{
			return !(left == right);
		}

		// Token: 0x04002BEF RID: 11247
		private readonly string _osPlatform;
	}
}
