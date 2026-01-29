using System;
using System.Runtime.InteropServices;
using System.Security;
using System.Threading;
using System.Threading.Tasks;

namespace System.IO
{
	// Token: 0x020001AA RID: 426
	internal sealed class UnmanagedMemoryStreamWrapper : MemoryStream
	{
		// Token: 0x06001AC1 RID: 6849 RVA: 0x0005A268 File Offset: 0x00058468
		internal UnmanagedMemoryStreamWrapper(UnmanagedMemoryStream stream)
		{
			this._unmanagedStream = stream;
		}

		// Token: 0x170002FB RID: 763
		// (get) Token: 0x06001AC2 RID: 6850 RVA: 0x0005A277 File Offset: 0x00058477
		public override bool CanRead
		{
			get
			{
				return this._unmanagedStream.CanRead;
			}
		}

		// Token: 0x170002FC RID: 764
		// (get) Token: 0x06001AC3 RID: 6851 RVA: 0x0005A284 File Offset: 0x00058484
		public override bool CanSeek
		{
			get
			{
				return this._unmanagedStream.CanSeek;
			}
		}

		// Token: 0x170002FD RID: 765
		// (get) Token: 0x06001AC4 RID: 6852 RVA: 0x0005A291 File Offset: 0x00058491
		public override bool CanWrite
		{
			get
			{
				return this._unmanagedStream.CanWrite;
			}
		}

		// Token: 0x06001AC5 RID: 6853 RVA: 0x0005A2A0 File Offset: 0x000584A0
		protected override void Dispose(bool disposing)
		{
			try
			{
				if (disposing)
				{
					this._unmanagedStream.Close();
				}
			}
			finally
			{
				base.Dispose(disposing);
			}
		}

		// Token: 0x06001AC6 RID: 6854 RVA: 0x0005A2D8 File Offset: 0x000584D8
		public override void Flush()
		{
			this._unmanagedStream.Flush();
		}

		// Token: 0x06001AC7 RID: 6855 RVA: 0x0005A2E5 File Offset: 0x000584E5
		public override byte[] GetBuffer()
		{
			throw new UnauthorizedAccessException(Environment.GetResourceString("UnauthorizedAccess_MemStreamBuffer"));
		}

		// Token: 0x06001AC8 RID: 6856 RVA: 0x0005A2F6 File Offset: 0x000584F6
		public override bool TryGetBuffer(out ArraySegment<byte> buffer)
		{
			buffer = default(ArraySegment<byte>);
			return false;
		}

		// Token: 0x170002FE RID: 766
		// (get) Token: 0x06001AC9 RID: 6857 RVA: 0x0005A300 File Offset: 0x00058500
		// (set) Token: 0x06001ACA RID: 6858 RVA: 0x0005A30E File Offset: 0x0005850E
		public override int Capacity
		{
			get
			{
				return (int)this._unmanagedStream.Capacity;
			}
			set
			{
				throw new IOException(Environment.GetResourceString("IO.IO_FixedCapacity"));
			}
		}

		// Token: 0x170002FF RID: 767
		// (get) Token: 0x06001ACB RID: 6859 RVA: 0x0005A31F File Offset: 0x0005851F
		public override long Length
		{
			get
			{
				return this._unmanagedStream.Length;
			}
		}

		// Token: 0x17000300 RID: 768
		// (get) Token: 0x06001ACC RID: 6860 RVA: 0x0005A32C File Offset: 0x0005852C
		// (set) Token: 0x06001ACD RID: 6861 RVA: 0x0005A339 File Offset: 0x00058539
		public override long Position
		{
			get
			{
				return this._unmanagedStream.Position;
			}
			set
			{
				this._unmanagedStream.Position = value;
			}
		}

		// Token: 0x06001ACE RID: 6862 RVA: 0x0005A347 File Offset: 0x00058547
		public override int Read([In] [Out] byte[] buffer, int offset, int count)
		{
			return this._unmanagedStream.Read(buffer, offset, count);
		}

		// Token: 0x06001ACF RID: 6863 RVA: 0x0005A357 File Offset: 0x00058557
		public override int ReadByte()
		{
			return this._unmanagedStream.ReadByte();
		}

		// Token: 0x06001AD0 RID: 6864 RVA: 0x0005A364 File Offset: 0x00058564
		public override long Seek(long offset, SeekOrigin loc)
		{
			return this._unmanagedStream.Seek(offset, loc);
		}

		// Token: 0x06001AD1 RID: 6865 RVA: 0x0005A374 File Offset: 0x00058574
		[SecuritySafeCritical]
		public override byte[] ToArray()
		{
			if (!this._unmanagedStream._isOpen)
			{
				__Error.StreamIsClosed();
			}
			if (!this._unmanagedStream.CanRead)
			{
				__Error.ReadNotSupported();
			}
			byte[] array = new byte[this._unmanagedStream.Length];
			Buffer.Memcpy(array, 0, this._unmanagedStream.Pointer, 0, (int)this._unmanagedStream.Length);
			return array;
		}

		// Token: 0x06001AD2 RID: 6866 RVA: 0x0005A3D7 File Offset: 0x000585D7
		public override void Write(byte[] buffer, int offset, int count)
		{
			this._unmanagedStream.Write(buffer, offset, count);
		}

		// Token: 0x06001AD3 RID: 6867 RVA: 0x0005A3E7 File Offset: 0x000585E7
		public override void WriteByte(byte value)
		{
			this._unmanagedStream.WriteByte(value);
		}

		// Token: 0x06001AD4 RID: 6868 RVA: 0x0005A3F8 File Offset: 0x000585F8
		public override void WriteTo(Stream stream)
		{
			if (stream == null)
			{
				throw new ArgumentNullException("stream", Environment.GetResourceString("ArgumentNull_Stream"));
			}
			if (!this._unmanagedStream._isOpen)
			{
				__Error.StreamIsClosed();
			}
			if (!this.CanRead)
			{
				__Error.ReadNotSupported();
			}
			byte[] array = this.ToArray();
			stream.Write(array, 0, array.Length);
		}

		// Token: 0x06001AD5 RID: 6869 RVA: 0x0005A44E File Offset: 0x0005864E
		public override void SetLength(long value)
		{
			base.SetLength(value);
		}

		// Token: 0x06001AD6 RID: 6870 RVA: 0x0005A458 File Offset: 0x00058658
		public override Task CopyToAsync(Stream destination, int bufferSize, CancellationToken cancellationToken)
		{
			if (destination == null)
			{
				throw new ArgumentNullException("destination");
			}
			if (bufferSize <= 0)
			{
				throw new ArgumentOutOfRangeException("bufferSize", Environment.GetResourceString("ArgumentOutOfRange_NeedPosNum"));
			}
			if (!this.CanRead && !this.CanWrite)
			{
				throw new ObjectDisposedException(null, Environment.GetResourceString("ObjectDisposed_StreamClosed"));
			}
			if (!destination.CanRead && !destination.CanWrite)
			{
				throw new ObjectDisposedException("destination", Environment.GetResourceString("ObjectDisposed_StreamClosed"));
			}
			if (!this.CanRead)
			{
				throw new NotSupportedException(Environment.GetResourceString("NotSupported_UnreadableStream"));
			}
			if (!destination.CanWrite)
			{
				throw new NotSupportedException(Environment.GetResourceString("NotSupported_UnwritableStream"));
			}
			return this._unmanagedStream.CopyToAsync(destination, bufferSize, cancellationToken);
		}

		// Token: 0x06001AD7 RID: 6871 RVA: 0x0005A510 File Offset: 0x00058710
		public override Task FlushAsync(CancellationToken cancellationToken)
		{
			return this._unmanagedStream.FlushAsync(cancellationToken);
		}

		// Token: 0x06001AD8 RID: 6872 RVA: 0x0005A51E File Offset: 0x0005871E
		public override Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
		{
			return this._unmanagedStream.ReadAsync(buffer, offset, count, cancellationToken);
		}

		// Token: 0x06001AD9 RID: 6873 RVA: 0x0005A530 File Offset: 0x00058730
		public override Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
		{
			return this._unmanagedStream.WriteAsync(buffer, offset, count, cancellationToken);
		}

		// Token: 0x04000941 RID: 2369
		private UnmanagedMemoryStream _unmanagedStream;
	}
}
