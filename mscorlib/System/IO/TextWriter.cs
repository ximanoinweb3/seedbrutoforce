using System;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace System.IO
{
	// Token: 0x020001A7 RID: 423
	[ComVisible(true)]
	[__DynamicallyInvokable]
	[Serializable]
	public abstract class TextWriter : MarshalByRefObject, IDisposable
	{
		// Token: 0x06001A3C RID: 6716 RVA: 0x00057B5D File Offset: 0x00055D5D
		[__DynamicallyInvokable]
		protected TextWriter()
		{
			this.InternalFormatProvider = null;
		}

		// Token: 0x06001A3D RID: 6717 RVA: 0x00057B82 File Offset: 0x00055D82
		[__DynamicallyInvokable]
		protected TextWriter(IFormatProvider formatProvider)
		{
			this.InternalFormatProvider = formatProvider;
		}

		// Token: 0x170002EC RID: 748
		// (get) Token: 0x06001A3E RID: 6718 RVA: 0x00057BA7 File Offset: 0x00055DA7
		[__DynamicallyInvokable]
		public virtual IFormatProvider FormatProvider
		{
			[__DynamicallyInvokable]
			get
			{
				if (this.InternalFormatProvider == null)
				{
					return Thread.CurrentThread.CurrentCulture;
				}
				return this.InternalFormatProvider;
			}
		}

		// Token: 0x06001A3F RID: 6719 RVA: 0x00057BC2 File Offset: 0x00055DC2
		public virtual void Close()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06001A40 RID: 6720 RVA: 0x00057BD1 File Offset: 0x00055DD1
		[__DynamicallyInvokable]
		protected virtual void Dispose(bool disposing)
		{
		}

		// Token: 0x06001A41 RID: 6721 RVA: 0x00057BD3 File Offset: 0x00055DD3
		[__DynamicallyInvokable]
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06001A42 RID: 6722 RVA: 0x00057BE2 File Offset: 0x00055DE2
		[__DynamicallyInvokable]
		public virtual void Flush()
		{
		}

		// Token: 0x170002ED RID: 749
		// (get) Token: 0x06001A43 RID: 6723
		[__DynamicallyInvokable]
		public abstract Encoding Encoding { [__DynamicallyInvokable] get; }

		// Token: 0x170002EE RID: 750
		// (get) Token: 0x06001A44 RID: 6724 RVA: 0x00057BE4 File Offset: 0x00055DE4
		// (set) Token: 0x06001A45 RID: 6725 RVA: 0x00057BF1 File Offset: 0x00055DF1
		[__DynamicallyInvokable]
		public virtual string NewLine
		{
			[__DynamicallyInvokable]
			get
			{
				return new string(this.CoreNewLine);
			}
			[__DynamicallyInvokable]
			set
			{
				if (value == null)
				{
					value = "\r\n";
				}
				this.CoreNewLine = value.ToCharArray();
			}
		}

		// Token: 0x06001A46 RID: 6726 RVA: 0x00057C09 File Offset: 0x00055E09
		[HostProtection(SecurityAction.LinkDemand, Synchronization = true)]
		public static TextWriter Synchronized(TextWriter writer)
		{
			if (writer == null)
			{
				throw new ArgumentNullException("writer");
			}
			if (writer is TextWriter.SyncTextWriter)
			{
				return writer;
			}
			return new TextWriter.SyncTextWriter(writer);
		}

		// Token: 0x06001A47 RID: 6727 RVA: 0x00057C29 File Offset: 0x00055E29
		[__DynamicallyInvokable]
		public virtual void Write(char value)
		{
		}

		// Token: 0x06001A48 RID: 6728 RVA: 0x00057C2B File Offset: 0x00055E2B
		[__DynamicallyInvokable]
		public virtual void Write(char[] buffer)
		{
			if (buffer != null)
			{
				this.Write(buffer, 0, buffer.Length);
			}
		}

		// Token: 0x06001A49 RID: 6729 RVA: 0x00057C3C File Offset: 0x00055E3C
		[__DynamicallyInvokable]
		public virtual void Write(char[] buffer, int index, int count)
		{
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer", Environment.GetResourceString("ArgumentNull_Buffer"));
			}
			if (index < 0)
			{
				throw new ArgumentOutOfRangeException("index", Environment.GetResourceString("ArgumentOutOfRange_NeedNonNegNum"));
			}
			if (count < 0)
			{
				throw new ArgumentOutOfRangeException("count", Environment.GetResourceString("ArgumentOutOfRange_NeedNonNegNum"));
			}
			if (buffer.Length - index < count)
			{
				throw new ArgumentException(Environment.GetResourceString("Argument_InvalidOffLen"));
			}
			for (int i = 0; i < count; i++)
			{
				this.Write(buffer[index + i]);
			}
		}

		// Token: 0x06001A4A RID: 6730 RVA: 0x00057CC2 File Offset: 0x00055EC2
		[__DynamicallyInvokable]
		public virtual void Write(bool value)
		{
			this.Write(value ? "True" : "False");
		}

		// Token: 0x06001A4B RID: 6731 RVA: 0x00057CD9 File Offset: 0x00055ED9
		[__DynamicallyInvokable]
		public virtual void Write(int value)
		{
			this.Write(value.ToString(this.FormatProvider));
		}

		// Token: 0x06001A4C RID: 6732 RVA: 0x00057CEE File Offset: 0x00055EEE
		[CLSCompliant(false)]
		[__DynamicallyInvokable]
		public virtual void Write(uint value)
		{
			this.Write(value.ToString(this.FormatProvider));
		}

		// Token: 0x06001A4D RID: 6733 RVA: 0x00057D03 File Offset: 0x00055F03
		[__DynamicallyInvokable]
		public virtual void Write(long value)
		{
			this.Write(value.ToString(this.FormatProvider));
		}

		// Token: 0x06001A4E RID: 6734 RVA: 0x00057D18 File Offset: 0x00055F18
		[CLSCompliant(false)]
		[__DynamicallyInvokable]
		public virtual void Write(ulong value)
		{
			this.Write(value.ToString(this.FormatProvider));
		}

		// Token: 0x06001A4F RID: 6735 RVA: 0x00057D2D File Offset: 0x00055F2D
		[__DynamicallyInvokable]
		public virtual void Write(float value)
		{
			this.Write(value.ToString(this.FormatProvider));
		}

		// Token: 0x06001A50 RID: 6736 RVA: 0x00057D42 File Offset: 0x00055F42
		[__DynamicallyInvokable]
		public virtual void Write(double value)
		{
			this.Write(value.ToString(this.FormatProvider));
		}

		// Token: 0x06001A51 RID: 6737 RVA: 0x00057D57 File Offset: 0x00055F57
		[__DynamicallyInvokable]
		public virtual void Write(decimal value)
		{
			this.Write(value.ToString(this.FormatProvider));
		}

		// Token: 0x06001A52 RID: 6738 RVA: 0x00057D6C File Offset: 0x00055F6C
		[__DynamicallyInvokable]
		public virtual void Write(string value)
		{
			if (value != null)
			{
				this.Write(value.ToCharArray());
			}
		}

		// Token: 0x06001A53 RID: 6739 RVA: 0x00057D80 File Offset: 0x00055F80
		[__DynamicallyInvokable]
		public virtual void Write(object value)
		{
			if (value != null)
			{
				IFormattable formattable = value as IFormattable;
				if (formattable != null)
				{
					this.Write(formattable.ToString(null, this.FormatProvider));
					return;
				}
				this.Write(value.ToString());
			}
		}

		// Token: 0x06001A54 RID: 6740 RVA: 0x00057DBA File Offset: 0x00055FBA
		[__DynamicallyInvokable]
		public virtual void Write(string format, object arg0)
		{
			this.Write(string.Format(this.FormatProvider, format, arg0));
		}

		// Token: 0x06001A55 RID: 6741 RVA: 0x00057DCF File Offset: 0x00055FCF
		[__DynamicallyInvokable]
		public virtual void Write(string format, object arg0, object arg1)
		{
			this.Write(string.Format(this.FormatProvider, format, arg0, arg1));
		}

		// Token: 0x06001A56 RID: 6742 RVA: 0x00057DE5 File Offset: 0x00055FE5
		[__DynamicallyInvokable]
		public virtual void Write(string format, object arg0, object arg1, object arg2)
		{
			this.Write(string.Format(this.FormatProvider, format, arg0, arg1, arg2));
		}

		// Token: 0x06001A57 RID: 6743 RVA: 0x00057DFD File Offset: 0x00055FFD
		[__DynamicallyInvokable]
		public virtual void Write(string format, params object[] arg)
		{
			this.Write(string.Format(this.FormatProvider, format, arg));
		}

		// Token: 0x06001A58 RID: 6744 RVA: 0x00057E12 File Offset: 0x00056012
		[__DynamicallyInvokable]
		public virtual void WriteLine()
		{
			this.Write(this.CoreNewLine);
		}

		// Token: 0x06001A59 RID: 6745 RVA: 0x00057E20 File Offset: 0x00056020
		[__DynamicallyInvokable]
		public virtual void WriteLine(char value)
		{
			this.Write(value);
			this.WriteLine();
		}

		// Token: 0x06001A5A RID: 6746 RVA: 0x00057E2F File Offset: 0x0005602F
		[__DynamicallyInvokable]
		public virtual void WriteLine(char[] buffer)
		{
			this.Write(buffer);
			this.WriteLine();
		}

		// Token: 0x06001A5B RID: 6747 RVA: 0x00057E3E File Offset: 0x0005603E
		[__DynamicallyInvokable]
		public virtual void WriteLine(char[] buffer, int index, int count)
		{
			this.Write(buffer, index, count);
			this.WriteLine();
		}

		// Token: 0x06001A5C RID: 6748 RVA: 0x00057E4F File Offset: 0x0005604F
		[__DynamicallyInvokable]
		public virtual void WriteLine(bool value)
		{
			this.Write(value);
			this.WriteLine();
		}

		// Token: 0x06001A5D RID: 6749 RVA: 0x00057E5E File Offset: 0x0005605E
		[__DynamicallyInvokable]
		public virtual void WriteLine(int value)
		{
			this.Write(value);
			this.WriteLine();
		}

		// Token: 0x06001A5E RID: 6750 RVA: 0x00057E6D File Offset: 0x0005606D
		[CLSCompliant(false)]
		[__DynamicallyInvokable]
		public virtual void WriteLine(uint value)
		{
			this.Write(value);
			this.WriteLine();
		}

		// Token: 0x06001A5F RID: 6751 RVA: 0x00057E7C File Offset: 0x0005607C
		[__DynamicallyInvokable]
		public virtual void WriteLine(long value)
		{
			this.Write(value);
			this.WriteLine();
		}

		// Token: 0x06001A60 RID: 6752 RVA: 0x00057E8B File Offset: 0x0005608B
		[CLSCompliant(false)]
		[__DynamicallyInvokable]
		public virtual void WriteLine(ulong value)
		{
			this.Write(value);
			this.WriteLine();
		}

		// Token: 0x06001A61 RID: 6753 RVA: 0x00057E9A File Offset: 0x0005609A
		[__DynamicallyInvokable]
		public virtual void WriteLine(float value)
		{
			this.Write(value);
			this.WriteLine();
		}

		// Token: 0x06001A62 RID: 6754 RVA: 0x00057EA9 File Offset: 0x000560A9
		[__DynamicallyInvokable]
		public virtual void WriteLine(double value)
		{
			this.Write(value);
			this.WriteLine();
		}

		// Token: 0x06001A63 RID: 6755 RVA: 0x00057EB8 File Offset: 0x000560B8
		[__DynamicallyInvokable]
		public virtual void WriteLine(decimal value)
		{
			this.Write(value);
			this.WriteLine();
		}

		// Token: 0x06001A64 RID: 6756 RVA: 0x00057EC8 File Offset: 0x000560C8
		[__DynamicallyInvokable]
		public virtual void WriteLine(string value)
		{
			if (value == null)
			{
				this.WriteLine();
				return;
			}
			int length = value.Length;
			int num = this.CoreNewLine.Length;
			char[] array = new char[length + num];
			value.CopyTo(0, array, 0, length);
			if (num == 2)
			{
				array[length] = this.CoreNewLine[0];
				array[length + 1] = this.CoreNewLine[1];
			}
			else if (num == 1)
			{
				array[length] = this.CoreNewLine[0];
			}
			else
			{
				Buffer.InternalBlockCopy(this.CoreNewLine, 0, array, length * 2, num * 2);
			}
			this.Write(array, 0, length + num);
		}

		// Token: 0x06001A65 RID: 6757 RVA: 0x00057F50 File Offset: 0x00056150
		[__DynamicallyInvokable]
		public virtual void WriteLine(object value)
		{
			if (value == null)
			{
				this.WriteLine();
				return;
			}
			IFormattable formattable = value as IFormattable;
			if (formattable != null)
			{
				this.WriteLine(formattable.ToString(null, this.FormatProvider));
				return;
			}
			this.WriteLine(value.ToString());
		}

		// Token: 0x06001A66 RID: 6758 RVA: 0x00057F91 File Offset: 0x00056191
		[__DynamicallyInvokable]
		public virtual void WriteLine(string format, object arg0)
		{
			this.WriteLine(string.Format(this.FormatProvider, format, arg0));
		}

		// Token: 0x06001A67 RID: 6759 RVA: 0x00057FA6 File Offset: 0x000561A6
		[__DynamicallyInvokable]
		public virtual void WriteLine(string format, object arg0, object arg1)
		{
			this.WriteLine(string.Format(this.FormatProvider, format, arg0, arg1));
		}

		// Token: 0x06001A68 RID: 6760 RVA: 0x00057FBC File Offset: 0x000561BC
		[__DynamicallyInvokable]
		public virtual void WriteLine(string format, object arg0, object arg1, object arg2)
		{
			this.WriteLine(string.Format(this.FormatProvider, format, arg0, arg1, arg2));
		}

		// Token: 0x06001A69 RID: 6761 RVA: 0x00057FD4 File Offset: 0x000561D4
		[__DynamicallyInvokable]
		public virtual void WriteLine(string format, params object[] arg)
		{
			this.WriteLine(string.Format(this.FormatProvider, format, arg));
		}

		// Token: 0x06001A6A RID: 6762 RVA: 0x00057FEC File Offset: 0x000561EC
		[ComVisible(false)]
		[__DynamicallyInvokable]
		[HostProtection(SecurityAction.LinkDemand, ExternalThreading = true)]
		public virtual Task WriteAsync(char value)
		{
			Tuple<TextWriter, char> state = new Tuple<TextWriter, char>(this, value);
			return Task.Factory.StartNew(TextWriter._WriteCharDelegate, state, CancellationToken.None, TaskCreationOptions.DenyChildAttach, TaskScheduler.Default);
		}

		// Token: 0x06001A6B RID: 6763 RVA: 0x0005801C File Offset: 0x0005621C
		[ComVisible(false)]
		[__DynamicallyInvokable]
		[HostProtection(SecurityAction.LinkDemand, ExternalThreading = true)]
		public virtual Task WriteAsync(string value)
		{
			Tuple<TextWriter, string> state = new Tuple<TextWriter, string>(this, value);
			return Task.Factory.StartNew(TextWriter._WriteStringDelegate, state, CancellationToken.None, TaskCreationOptions.DenyChildAttach, TaskScheduler.Default);
		}

		// Token: 0x06001A6C RID: 6764 RVA: 0x0005804C File Offset: 0x0005624C
		[ComVisible(false)]
		[__DynamicallyInvokable]
		[HostProtection(SecurityAction.LinkDemand, ExternalThreading = true)]
		public Task WriteAsync(char[] buffer)
		{
			if (buffer == null)
			{
				return Task.CompletedTask;
			}
			return this.WriteAsync(buffer, 0, buffer.Length);
		}

		// Token: 0x06001A6D RID: 6765 RVA: 0x00058064 File Offset: 0x00056264
		[ComVisible(false)]
		[__DynamicallyInvokable]
		[HostProtection(SecurityAction.LinkDemand, ExternalThreading = true)]
		public virtual Task WriteAsync(char[] buffer, int index, int count)
		{
			Tuple<TextWriter, char[], int, int> state = new Tuple<TextWriter, char[], int, int>(this, buffer, index, count);
			return Task.Factory.StartNew(TextWriter._WriteCharArrayRangeDelegate, state, CancellationToken.None, TaskCreationOptions.DenyChildAttach, TaskScheduler.Default);
		}

		// Token: 0x06001A6E RID: 6766 RVA: 0x00058098 File Offset: 0x00056298
		[ComVisible(false)]
		[__DynamicallyInvokable]
		[HostProtection(SecurityAction.LinkDemand, ExternalThreading = true)]
		public virtual Task WriteLineAsync(char value)
		{
			Tuple<TextWriter, char> state = new Tuple<TextWriter, char>(this, value);
			return Task.Factory.StartNew(TextWriter._WriteLineCharDelegate, state, CancellationToken.None, TaskCreationOptions.DenyChildAttach, TaskScheduler.Default);
		}

		// Token: 0x06001A6F RID: 6767 RVA: 0x000580C8 File Offset: 0x000562C8
		[ComVisible(false)]
		[__DynamicallyInvokable]
		[HostProtection(SecurityAction.LinkDemand, ExternalThreading = true)]
		public virtual Task WriteLineAsync(string value)
		{
			Tuple<TextWriter, string> state = new Tuple<TextWriter, string>(this, value);
			return Task.Factory.StartNew(TextWriter._WriteLineStringDelegate, state, CancellationToken.None, TaskCreationOptions.DenyChildAttach, TaskScheduler.Default);
		}

		// Token: 0x06001A70 RID: 6768 RVA: 0x000580F8 File Offset: 0x000562F8
		[ComVisible(false)]
		[__DynamicallyInvokable]
		[HostProtection(SecurityAction.LinkDemand, ExternalThreading = true)]
		public Task WriteLineAsync(char[] buffer)
		{
			if (buffer == null)
			{
				return Task.CompletedTask;
			}
			return this.WriteLineAsync(buffer, 0, buffer.Length);
		}

		// Token: 0x06001A71 RID: 6769 RVA: 0x00058110 File Offset: 0x00056310
		[ComVisible(false)]
		[__DynamicallyInvokable]
		[HostProtection(SecurityAction.LinkDemand, ExternalThreading = true)]
		public virtual Task WriteLineAsync(char[] buffer, int index, int count)
		{
			Tuple<TextWriter, char[], int, int> state = new Tuple<TextWriter, char[], int, int>(this, buffer, index, count);
			return Task.Factory.StartNew(TextWriter._WriteLineCharArrayRangeDelegate, state, CancellationToken.None, TaskCreationOptions.DenyChildAttach, TaskScheduler.Default);
		}

		// Token: 0x06001A72 RID: 6770 RVA: 0x00058142 File Offset: 0x00056342
		[ComVisible(false)]
		[__DynamicallyInvokable]
		[HostProtection(SecurityAction.LinkDemand, ExternalThreading = true)]
		public virtual Task WriteLineAsync()
		{
			return this.WriteAsync(this.CoreNewLine);
		}

		// Token: 0x06001A73 RID: 6771 RVA: 0x00058150 File Offset: 0x00056350
		[ComVisible(false)]
		[__DynamicallyInvokable]
		[HostProtection(SecurityAction.LinkDemand, ExternalThreading = true)]
		public virtual Task FlushAsync()
		{
			return Task.Factory.StartNew(TextWriter._FlushDelegate, this, CancellationToken.None, TaskCreationOptions.DenyChildAttach, TaskScheduler.Default);
		}

		// Token: 0x04000925 RID: 2341
		[__DynamicallyInvokable]
		public static readonly TextWriter Null = new TextWriter.NullTextWriter();

		// Token: 0x04000926 RID: 2342
		[NonSerialized]
		private static Action<object> _WriteCharDelegate = delegate(object state)
		{
			Tuple<TextWriter, char> tuple = (Tuple<TextWriter, char>)state;
			tuple.Item1.Write(tuple.Item2);
		};

		// Token: 0x04000927 RID: 2343
		[NonSerialized]
		private static Action<object> _WriteStringDelegate = delegate(object state)
		{
			Tuple<TextWriter, string> tuple = (Tuple<TextWriter, string>)state;
			tuple.Item1.Write(tuple.Item2);
		};

		// Token: 0x04000928 RID: 2344
		[NonSerialized]
		private static Action<object> _WriteCharArrayRangeDelegate = delegate(object state)
		{
			Tuple<TextWriter, char[], int, int> tuple = (Tuple<TextWriter, char[], int, int>)state;
			tuple.Item1.Write(tuple.Item2, tuple.Item3, tuple.Item4);
		};

		// Token: 0x04000929 RID: 2345
		[NonSerialized]
		private static Action<object> _WriteLineCharDelegate = delegate(object state)
		{
			Tuple<TextWriter, char> tuple = (Tuple<TextWriter, char>)state;
			tuple.Item1.WriteLine(tuple.Item2);
		};

		// Token: 0x0400092A RID: 2346
		[NonSerialized]
		private static Action<object> _WriteLineStringDelegate = delegate(object state)
		{
			Tuple<TextWriter, string> tuple = (Tuple<TextWriter, string>)state;
			tuple.Item1.WriteLine(tuple.Item2);
		};

		// Token: 0x0400092B RID: 2347
		[NonSerialized]
		private static Action<object> _WriteLineCharArrayRangeDelegate = delegate(object state)
		{
			Tuple<TextWriter, char[], int, int> tuple = (Tuple<TextWriter, char[], int, int>)state;
			tuple.Item1.WriteLine(tuple.Item2, tuple.Item3, tuple.Item4);
		};

		// Token: 0x0400092C RID: 2348
		[NonSerialized]
		private static Action<object> _FlushDelegate = delegate(object state)
		{
			((TextWriter)state).Flush();
		};

		// Token: 0x0400092D RID: 2349
		private const string InitialNewLine = "\r\n";

		// Token: 0x0400092E RID: 2350
		[__DynamicallyInvokable]
		protected char[] CoreNewLine = new char[]
		{
			'\r',
			'\n'
		};

		// Token: 0x0400092F RID: 2351
		private IFormatProvider InternalFormatProvider;

		// Token: 0x02000AFA RID: 2810
		[Serializable]
		private sealed class NullTextWriter : TextWriter
		{
			// Token: 0x060069F0 RID: 27120 RVA: 0x0016E811 File Offset: 0x0016CA11
			internal NullTextWriter() : base(CultureInfo.InvariantCulture)
			{
			}

			// Token: 0x17001203 RID: 4611
			// (get) Token: 0x060069F1 RID: 27121 RVA: 0x0016E81E File Offset: 0x0016CA1E
			public override Encoding Encoding
			{
				get
				{
					return Encoding.Default;
				}
			}

			// Token: 0x060069F2 RID: 27122 RVA: 0x0016E825 File Offset: 0x0016CA25
			public override void Write(char[] buffer, int index, int count)
			{
			}

			// Token: 0x060069F3 RID: 27123 RVA: 0x0016E827 File Offset: 0x0016CA27
			public override void Write(string value)
			{
			}

			// Token: 0x060069F4 RID: 27124 RVA: 0x0016E829 File Offset: 0x0016CA29
			public override void WriteLine()
			{
			}

			// Token: 0x060069F5 RID: 27125 RVA: 0x0016E82B File Offset: 0x0016CA2B
			public override void WriteLine(string value)
			{
			}

			// Token: 0x060069F6 RID: 27126 RVA: 0x0016E82D File Offset: 0x0016CA2D
			public override void WriteLine(object value)
			{
			}
		}

		// Token: 0x02000AFB RID: 2811
		[Serializable]
		internal sealed class SyncTextWriter : TextWriter, IDisposable
		{
			// Token: 0x060069F7 RID: 27127 RVA: 0x0016E82F File Offset: 0x0016CA2F
			internal SyncTextWriter(TextWriter t) : base(t.FormatProvider)
			{
				this._out = t;
			}

			// Token: 0x17001204 RID: 4612
			// (get) Token: 0x060069F8 RID: 27128 RVA: 0x0016E844 File Offset: 0x0016CA44
			public override Encoding Encoding
			{
				get
				{
					return this._out.Encoding;
				}
			}

			// Token: 0x17001205 RID: 4613
			// (get) Token: 0x060069F9 RID: 27129 RVA: 0x0016E851 File Offset: 0x0016CA51
			public override IFormatProvider FormatProvider
			{
				get
				{
					return this._out.FormatProvider;
				}
			}

			// Token: 0x17001206 RID: 4614
			// (get) Token: 0x060069FA RID: 27130 RVA: 0x0016E85E File Offset: 0x0016CA5E
			// (set) Token: 0x060069FB RID: 27131 RVA: 0x0016E86B File Offset: 0x0016CA6B
			public override string NewLine
			{
				[MethodImpl(MethodImplOptions.Synchronized)]
				get
				{
					return this._out.NewLine;
				}
				[MethodImpl(MethodImplOptions.Synchronized)]
				set
				{
					this._out.NewLine = value;
				}
			}

			// Token: 0x060069FC RID: 27132 RVA: 0x0016E879 File Offset: 0x0016CA79
			[MethodImpl(MethodImplOptions.Synchronized)]
			public override void Close()
			{
				this._out.Close();
			}

			// Token: 0x060069FD RID: 27133 RVA: 0x0016E886 File Offset: 0x0016CA86
			[MethodImpl(MethodImplOptions.Synchronized)]
			protected override void Dispose(bool disposing)
			{
				if (disposing)
				{
					((IDisposable)this._out).Dispose();
				}
			}

			// Token: 0x060069FE RID: 27134 RVA: 0x0016E896 File Offset: 0x0016CA96
			[MethodImpl(MethodImplOptions.Synchronized)]
			public override void Flush()
			{
				this._out.Flush();
			}

			// Token: 0x060069FF RID: 27135 RVA: 0x0016E8A3 File Offset: 0x0016CAA3
			[MethodImpl(MethodImplOptions.Synchronized)]
			public override void Write(char value)
			{
				this._out.Write(value);
			}

			// Token: 0x06006A00 RID: 27136 RVA: 0x0016E8B1 File Offset: 0x0016CAB1
			[MethodImpl(MethodImplOptions.Synchronized)]
			public override void Write(char[] buffer)
			{
				this._out.Write(buffer);
			}

			// Token: 0x06006A01 RID: 27137 RVA: 0x0016E8BF File Offset: 0x0016CABF
			[MethodImpl(MethodImplOptions.Synchronized)]
			public override void Write(char[] buffer, int index, int count)
			{
				this._out.Write(buffer, index, count);
			}

			// Token: 0x06006A02 RID: 27138 RVA: 0x0016E8CF File Offset: 0x0016CACF
			[MethodImpl(MethodImplOptions.Synchronized)]
			public override void Write(bool value)
			{
				this._out.Write(value);
			}

			// Token: 0x06006A03 RID: 27139 RVA: 0x0016E8DD File Offset: 0x0016CADD
			[MethodImpl(MethodImplOptions.Synchronized)]
			public override void Write(int value)
			{
				this._out.Write(value);
			}

			// Token: 0x06006A04 RID: 27140 RVA: 0x0016E8EB File Offset: 0x0016CAEB
			[MethodImpl(MethodImplOptions.Synchronized)]
			public override void Write(uint value)
			{
				this._out.Write(value);
			}

			// Token: 0x06006A05 RID: 27141 RVA: 0x0016E8F9 File Offset: 0x0016CAF9
			[MethodImpl(MethodImplOptions.Synchronized)]
			public override void Write(long value)
			{
				this._out.Write(value);
			}

			// Token: 0x06006A06 RID: 27142 RVA: 0x0016E907 File Offset: 0x0016CB07
			[MethodImpl(MethodImplOptions.Synchronized)]
			public override void Write(ulong value)
			{
				this._out.Write(value);
			}

			// Token: 0x06006A07 RID: 27143 RVA: 0x0016E915 File Offset: 0x0016CB15
			[MethodImpl(MethodImplOptions.Synchronized)]
			public override void Write(float value)
			{
				this._out.Write(value);
			}

			// Token: 0x06006A08 RID: 27144 RVA: 0x0016E923 File Offset: 0x0016CB23
			[MethodImpl(MethodImplOptions.Synchronized)]
			public override void Write(double value)
			{
				this._out.Write(value);
			}

			// Token: 0x06006A09 RID: 27145 RVA: 0x0016E931 File Offset: 0x0016CB31
			[MethodImpl(MethodImplOptions.Synchronized)]
			public override void Write(decimal value)
			{
				this._out.Write(value);
			}

			// Token: 0x06006A0A RID: 27146 RVA: 0x0016E93F File Offset: 0x0016CB3F
			[MethodImpl(MethodImplOptions.Synchronized)]
			public override void Write(string value)
			{
				this._out.Write(value);
			}

			// Token: 0x06006A0B RID: 27147 RVA: 0x0016E94D File Offset: 0x0016CB4D
			[MethodImpl(MethodImplOptions.Synchronized)]
			public override void Write(object value)
			{
				this._out.Write(value);
			}

			// Token: 0x06006A0C RID: 27148 RVA: 0x0016E95B File Offset: 0x0016CB5B
			[MethodImpl(MethodImplOptions.Synchronized)]
			public override void Write(string format, object arg0)
			{
				this._out.Write(format, arg0);
			}

			// Token: 0x06006A0D RID: 27149 RVA: 0x0016E96A File Offset: 0x0016CB6A
			[MethodImpl(MethodImplOptions.Synchronized)]
			public override void Write(string format, object arg0, object arg1)
			{
				this._out.Write(format, arg0, arg1);
			}

			// Token: 0x06006A0E RID: 27150 RVA: 0x0016E97A File Offset: 0x0016CB7A
			[MethodImpl(MethodImplOptions.Synchronized)]
			public override void Write(string format, object arg0, object arg1, object arg2)
			{
				this._out.Write(format, arg0, arg1, arg2);
			}

			// Token: 0x06006A0F RID: 27151 RVA: 0x0016E98C File Offset: 0x0016CB8C
			[MethodImpl(MethodImplOptions.Synchronized)]
			public override void Write(string format, params object[] arg)
			{
				this._out.Write(format, arg);
			}

			// Token: 0x06006A10 RID: 27152 RVA: 0x0016E99B File Offset: 0x0016CB9B
			[MethodImpl(MethodImplOptions.Synchronized)]
			public override void WriteLine()
			{
				this._out.WriteLine();
			}

			// Token: 0x06006A11 RID: 27153 RVA: 0x0016E9A8 File Offset: 0x0016CBA8
			[MethodImpl(MethodImplOptions.Synchronized)]
			public override void WriteLine(char value)
			{
				this._out.WriteLine(value);
			}

			// Token: 0x06006A12 RID: 27154 RVA: 0x0016E9B6 File Offset: 0x0016CBB6
			[MethodImpl(MethodImplOptions.Synchronized)]
			public override void WriteLine(decimal value)
			{
				this._out.WriteLine(value);
			}

			// Token: 0x06006A13 RID: 27155 RVA: 0x0016E9C4 File Offset: 0x0016CBC4
			[MethodImpl(MethodImplOptions.Synchronized)]
			public override void WriteLine(char[] buffer)
			{
				this._out.WriteLine(buffer);
			}

			// Token: 0x06006A14 RID: 27156 RVA: 0x0016E9D2 File Offset: 0x0016CBD2
			[MethodImpl(MethodImplOptions.Synchronized)]
			public override void WriteLine(char[] buffer, int index, int count)
			{
				this._out.WriteLine(buffer, index, count);
			}

			// Token: 0x06006A15 RID: 27157 RVA: 0x0016E9E2 File Offset: 0x0016CBE2
			[MethodImpl(MethodImplOptions.Synchronized)]
			public override void WriteLine(bool value)
			{
				this._out.WriteLine(value);
			}

			// Token: 0x06006A16 RID: 27158 RVA: 0x0016E9F0 File Offset: 0x0016CBF0
			[MethodImpl(MethodImplOptions.Synchronized)]
			public override void WriteLine(int value)
			{
				this._out.WriteLine(value);
			}

			// Token: 0x06006A17 RID: 27159 RVA: 0x0016E9FE File Offset: 0x0016CBFE
			[MethodImpl(MethodImplOptions.Synchronized)]
			public override void WriteLine(uint value)
			{
				this._out.WriteLine(value);
			}

			// Token: 0x06006A18 RID: 27160 RVA: 0x0016EA0C File Offset: 0x0016CC0C
			[MethodImpl(MethodImplOptions.Synchronized)]
			public override void WriteLine(long value)
			{
				this._out.WriteLine(value);
			}

			// Token: 0x06006A19 RID: 27161 RVA: 0x0016EA1A File Offset: 0x0016CC1A
			[MethodImpl(MethodImplOptions.Synchronized)]
			public override void WriteLine(ulong value)
			{
				this._out.WriteLine(value);
			}

			// Token: 0x06006A1A RID: 27162 RVA: 0x0016EA28 File Offset: 0x0016CC28
			[MethodImpl(MethodImplOptions.Synchronized)]
			public override void WriteLine(float value)
			{
				this._out.WriteLine(value);
			}

			// Token: 0x06006A1B RID: 27163 RVA: 0x0016EA36 File Offset: 0x0016CC36
			[MethodImpl(MethodImplOptions.Synchronized)]
			public override void WriteLine(double value)
			{
				this._out.WriteLine(value);
			}

			// Token: 0x06006A1C RID: 27164 RVA: 0x0016EA44 File Offset: 0x0016CC44
			[MethodImpl(MethodImplOptions.Synchronized)]
			public override void WriteLine(string value)
			{
				this._out.WriteLine(value);
			}

			// Token: 0x06006A1D RID: 27165 RVA: 0x0016EA52 File Offset: 0x0016CC52
			[MethodImpl(MethodImplOptions.Synchronized)]
			public override void WriteLine(object value)
			{
				this._out.WriteLine(value);
			}

			// Token: 0x06006A1E RID: 27166 RVA: 0x0016EA60 File Offset: 0x0016CC60
			[MethodImpl(MethodImplOptions.Synchronized)]
			public override void WriteLine(string format, object arg0)
			{
				this._out.WriteLine(format, arg0);
			}

			// Token: 0x06006A1F RID: 27167 RVA: 0x0016EA6F File Offset: 0x0016CC6F
			[MethodImpl(MethodImplOptions.Synchronized)]
			public override void WriteLine(string format, object arg0, object arg1)
			{
				this._out.WriteLine(format, arg0, arg1);
			}

			// Token: 0x06006A20 RID: 27168 RVA: 0x0016EA7F File Offset: 0x0016CC7F
			[MethodImpl(MethodImplOptions.Synchronized)]
			public override void WriteLine(string format, object arg0, object arg1, object arg2)
			{
				this._out.WriteLine(format, arg0, arg1, arg2);
			}

			// Token: 0x06006A21 RID: 27169 RVA: 0x0016EA91 File Offset: 0x0016CC91
			[MethodImpl(MethodImplOptions.Synchronized)]
			public override void WriteLine(string format, params object[] arg)
			{
				this._out.WriteLine(format, arg);
			}

			// Token: 0x06006A22 RID: 27170 RVA: 0x0016EAA0 File Offset: 0x0016CCA0
			[ComVisible(false)]
			[MethodImpl(MethodImplOptions.Synchronized)]
			public override Task WriteAsync(char value)
			{
				this.Write(value);
				return Task.CompletedTask;
			}

			// Token: 0x06006A23 RID: 27171 RVA: 0x0016EAAE File Offset: 0x0016CCAE
			[ComVisible(false)]
			[MethodImpl(MethodImplOptions.Synchronized)]
			public override Task WriteAsync(string value)
			{
				this.Write(value);
				return Task.CompletedTask;
			}

			// Token: 0x06006A24 RID: 27172 RVA: 0x0016EABC File Offset: 0x0016CCBC
			[ComVisible(false)]
			[MethodImpl(MethodImplOptions.Synchronized)]
			public override Task WriteAsync(char[] buffer, int index, int count)
			{
				this.Write(buffer, index, count);
				return Task.CompletedTask;
			}

			// Token: 0x06006A25 RID: 27173 RVA: 0x0016EACC File Offset: 0x0016CCCC
			[ComVisible(false)]
			[MethodImpl(MethodImplOptions.Synchronized)]
			public override Task WriteLineAsync(char value)
			{
				this.WriteLine(value);
				return Task.CompletedTask;
			}

			// Token: 0x06006A26 RID: 27174 RVA: 0x0016EADA File Offset: 0x0016CCDA
			[ComVisible(false)]
			[MethodImpl(MethodImplOptions.Synchronized)]
			public override Task WriteLineAsync(string value)
			{
				this.WriteLine(value);
				return Task.CompletedTask;
			}

			// Token: 0x06006A27 RID: 27175 RVA: 0x0016EAE8 File Offset: 0x0016CCE8
			[ComVisible(false)]
			[MethodImpl(MethodImplOptions.Synchronized)]
			public override Task WriteLineAsync(char[] buffer, int index, int count)
			{
				this.WriteLine(buffer, index, count);
				return Task.CompletedTask;
			}

			// Token: 0x06006A28 RID: 27176 RVA: 0x0016EAF8 File Offset: 0x0016CCF8
			[ComVisible(false)]
			[MethodImpl(MethodImplOptions.Synchronized)]
			public override Task FlushAsync()
			{
				this.Flush();
				return Task.CompletedTask;
			}

			// Token: 0x04003264 RID: 12900
			private TextWriter _out;
		}
	}
}
