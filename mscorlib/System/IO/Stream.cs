using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using System.Threading;
using System.Threading.Tasks;

namespace System.IO
{
	// Token: 0x020001A1 RID: 417
	[ComVisible(true)]
	[__DynamicallyInvokable]
	[Serializable]
	public abstract class Stream : MarshalByRefObject, IDisposable
	{
		// Token: 0x0600196B RID: 6507 RVA: 0x00054A2B File Offset: 0x00052C2B
		internal SemaphoreSlim EnsureAsyncActiveSemaphoreInitialized()
		{
			return LazyInitializer.EnsureInitialized<SemaphoreSlim>(ref this._asyncActiveSemaphore, () => new SemaphoreSlim(1, 1));
		}

		// Token: 0x170002C9 RID: 713
		// (get) Token: 0x0600196C RID: 6508
		[__DynamicallyInvokable]
		public abstract bool CanRead { [__DynamicallyInvokable] get; }

		// Token: 0x170002CA RID: 714
		// (get) Token: 0x0600196D RID: 6509
		[__DynamicallyInvokable]
		public abstract bool CanSeek { [__DynamicallyInvokable] get; }

		// Token: 0x170002CB RID: 715
		// (get) Token: 0x0600196E RID: 6510 RVA: 0x00054A57 File Offset: 0x00052C57
		[ComVisible(false)]
		[__DynamicallyInvokable]
		public virtual bool CanTimeout
		{
			[__DynamicallyInvokable]
			get
			{
				return false;
			}
		}

		// Token: 0x170002CC RID: 716
		// (get) Token: 0x0600196F RID: 6511
		[__DynamicallyInvokable]
		public abstract bool CanWrite { [__DynamicallyInvokable] get; }

		// Token: 0x170002CD RID: 717
		// (get) Token: 0x06001970 RID: 6512
		[__DynamicallyInvokable]
		public abstract long Length { [__DynamicallyInvokable] get; }

		// Token: 0x170002CE RID: 718
		// (get) Token: 0x06001971 RID: 6513
		// (set) Token: 0x06001972 RID: 6514
		[__DynamicallyInvokable]
		public abstract long Position { [__DynamicallyInvokable] get; [__DynamicallyInvokable] set; }

		// Token: 0x170002CF RID: 719
		// (get) Token: 0x06001973 RID: 6515 RVA: 0x00054A5A File Offset: 0x00052C5A
		// (set) Token: 0x06001974 RID: 6516 RVA: 0x00054A6B File Offset: 0x00052C6B
		[ComVisible(false)]
		[__DynamicallyInvokable]
		public virtual int ReadTimeout
		{
			[__DynamicallyInvokable]
			get
			{
				throw new InvalidOperationException(Environment.GetResourceString("InvalidOperation_TimeoutsNotSupported"));
			}
			[__DynamicallyInvokable]
			set
			{
				throw new InvalidOperationException(Environment.GetResourceString("InvalidOperation_TimeoutsNotSupported"));
			}
		}

		// Token: 0x170002D0 RID: 720
		// (get) Token: 0x06001975 RID: 6517 RVA: 0x00054A7C File Offset: 0x00052C7C
		// (set) Token: 0x06001976 RID: 6518 RVA: 0x00054A8D File Offset: 0x00052C8D
		[ComVisible(false)]
		[__DynamicallyInvokable]
		public virtual int WriteTimeout
		{
			[__DynamicallyInvokable]
			get
			{
				throw new InvalidOperationException(Environment.GetResourceString("InvalidOperation_TimeoutsNotSupported"));
			}
			[__DynamicallyInvokable]
			set
			{
				throw new InvalidOperationException(Environment.GetResourceString("InvalidOperation_TimeoutsNotSupported"));
			}
		}

		// Token: 0x06001977 RID: 6519 RVA: 0x00054A9E File Offset: 0x00052C9E
		[ComVisible(false)]
		[__DynamicallyInvokable]
		[HostProtection(SecurityAction.LinkDemand, ExternalThreading = true)]
		public Task CopyToAsync(Stream destination)
		{
			return this.CopyToAsync(destination, 81920);
		}

		// Token: 0x06001978 RID: 6520 RVA: 0x00054AAC File Offset: 0x00052CAC
		[ComVisible(false)]
		[__DynamicallyInvokable]
		[HostProtection(SecurityAction.LinkDemand, ExternalThreading = true)]
		public Task CopyToAsync(Stream destination, int bufferSize)
		{
			return this.CopyToAsync(destination, bufferSize, CancellationToken.None);
		}

		// Token: 0x06001979 RID: 6521 RVA: 0x00054ABC File Offset: 0x00052CBC
		[ComVisible(false)]
		[__DynamicallyInvokable]
		[HostProtection(SecurityAction.LinkDemand, ExternalThreading = true)]
		public virtual Task CopyToAsync(Stream destination, int bufferSize, CancellationToken cancellationToken)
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
			return this.CopyToAsyncInternal(destination, bufferSize, cancellationToken);
		}

		// Token: 0x0600197A RID: 6522 RVA: 0x00054B70 File Offset: 0x00052D70
		private Task CopyToAsyncInternal(Stream destination, int bufferSize, CancellationToken cancellationToken)
		{
			Stream.<CopyToAsyncInternal>d__27 <CopyToAsyncInternal>d__;
			<CopyToAsyncInternal>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<CopyToAsyncInternal>d__.<>4__this = this;
			<CopyToAsyncInternal>d__.destination = destination;
			<CopyToAsyncInternal>d__.bufferSize = bufferSize;
			<CopyToAsyncInternal>d__.cancellationToken = cancellationToken;
			<CopyToAsyncInternal>d__.<>1__state = -1;
			<CopyToAsyncInternal>d__.<>t__builder.Start<Stream.<CopyToAsyncInternal>d__27>(ref <CopyToAsyncInternal>d__);
			return <CopyToAsyncInternal>d__.<>t__builder.Task;
		}

		// Token: 0x0600197B RID: 6523 RVA: 0x00054BCC File Offset: 0x00052DCC
		[__DynamicallyInvokable]
		public void CopyTo(Stream destination)
		{
			if (destination == null)
			{
				throw new ArgumentNullException("destination");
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
			this.InternalCopyTo(destination, 81920);
		}

		// Token: 0x0600197C RID: 6524 RVA: 0x00054C6C File Offset: 0x00052E6C
		[__DynamicallyInvokable]
		public void CopyTo(Stream destination, int bufferSize)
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
			this.InternalCopyTo(destination, bufferSize);
		}

		// Token: 0x0600197D RID: 6525 RVA: 0x00054D20 File Offset: 0x00052F20
		private void InternalCopyTo(Stream destination, int bufferSize)
		{
			byte[] array = new byte[bufferSize];
			int count;
			while ((count = this.Read(array, 0, array.Length)) != 0)
			{
				destination.Write(array, 0, count);
			}
		}

		// Token: 0x0600197E RID: 6526 RVA: 0x00054D4E File Offset: 0x00052F4E
		public virtual void Close()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x0600197F RID: 6527 RVA: 0x00054D5D File Offset: 0x00052F5D
		[__DynamicallyInvokable]
		public void Dispose()
		{
			this.Close();
		}

		// Token: 0x06001980 RID: 6528 RVA: 0x00054D65 File Offset: 0x00052F65
		[__DynamicallyInvokable]
		protected virtual void Dispose(bool disposing)
		{
		}

		// Token: 0x06001981 RID: 6529
		[__DynamicallyInvokable]
		public abstract void Flush();

		// Token: 0x06001982 RID: 6530 RVA: 0x00054D67 File Offset: 0x00052F67
		[ComVisible(false)]
		[__DynamicallyInvokable]
		[HostProtection(SecurityAction.LinkDemand, ExternalThreading = true)]
		public Task FlushAsync()
		{
			return this.FlushAsync(CancellationToken.None);
		}

		// Token: 0x06001983 RID: 6531 RVA: 0x00054D74 File Offset: 0x00052F74
		[ComVisible(false)]
		[__DynamicallyInvokable]
		[HostProtection(SecurityAction.LinkDemand, ExternalThreading = true)]
		public virtual Task FlushAsync(CancellationToken cancellationToken)
		{
			return Task.Factory.StartNew(delegate(object state)
			{
				((Stream)state).Flush();
			}, this, cancellationToken, TaskCreationOptions.DenyChildAttach, TaskScheduler.Default);
		}

		// Token: 0x06001984 RID: 6532 RVA: 0x00054DA7 File Offset: 0x00052FA7
		[Obsolete("CreateWaitHandle will be removed eventually.  Please use \"new ManualResetEvent(false)\" instead.")]
		protected virtual WaitHandle CreateWaitHandle()
		{
			return new ManualResetEvent(false);
		}

		// Token: 0x06001985 RID: 6533 RVA: 0x00054DAF File Offset: 0x00052FAF
		[__DynamicallyInvokable]
		[HostProtection(SecurityAction.LinkDemand, ExternalThreading = true)]
		public virtual IAsyncResult BeginRead(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
		{
			return this.BeginReadInternal(buffer, offset, count, callback, state, false);
		}

		// Token: 0x06001986 RID: 6534 RVA: 0x00054DC0 File Offset: 0x00052FC0
		[HostProtection(SecurityAction.LinkDemand, ExternalThreading = true)]
		internal IAsyncResult BeginReadInternal(byte[] buffer, int offset, int count, AsyncCallback callback, object state, bool serializeAsynchronously)
		{
			if (!this.CanRead)
			{
				__Error.ReadNotSupported();
			}
			if (CompatibilitySwitches.IsAppEarlierThanWindowsPhone8)
			{
				return this.BlockingBeginRead(buffer, offset, count, callback, state);
			}
			SemaphoreSlim semaphoreSlim = this.EnsureAsyncActiveSemaphoreInitialized();
			Task task = null;
			if (serializeAsynchronously)
			{
				task = semaphoreSlim.WaitAsync();
			}
			else
			{
				semaphoreSlim.Wait();
			}
			Stream.ReadWriteTask readWriteTask = new Stream.ReadWriteTask(true, delegate(object <p0>)
			{
				Stream.ReadWriteTask readWriteTask2 = Task.InternalCurrent as Stream.ReadWriteTask;
				int result = readWriteTask2._stream.Read(readWriteTask2._buffer, readWriteTask2._offset, readWriteTask2._count);
				readWriteTask2.ClearBeginState();
				return result;
			}, state, this, buffer, offset, count, callback);
			if (task != null)
			{
				this.RunReadWriteTaskWhenReady(task, readWriteTask);
			}
			else
			{
				this.RunReadWriteTask(readWriteTask);
			}
			return readWriteTask;
		}

		// Token: 0x06001987 RID: 6535 RVA: 0x00054E50 File Offset: 0x00053050
		[__DynamicallyInvokable]
		public virtual int EndRead(IAsyncResult asyncResult)
		{
			if (asyncResult == null)
			{
				throw new ArgumentNullException("asyncResult");
			}
			if (CompatibilitySwitches.IsAppEarlierThanWindowsPhone8)
			{
				return Stream.BlockingEndRead(asyncResult);
			}
			Stream.ReadWriteTask activeReadWriteTask = this._activeReadWriteTask;
			if (activeReadWriteTask == null)
			{
				throw new ArgumentException(Environment.GetResourceString("InvalidOperation_WrongAsyncResultOrEndReadCalledMultiple"));
			}
			if (activeReadWriteTask != asyncResult)
			{
				throw new InvalidOperationException(Environment.GetResourceString("InvalidOperation_WrongAsyncResultOrEndReadCalledMultiple"));
			}
			if (!activeReadWriteTask._isRead)
			{
				throw new ArgumentException(Environment.GetResourceString("InvalidOperation_WrongAsyncResultOrEndReadCalledMultiple"));
			}
			int result;
			try
			{
				result = activeReadWriteTask.GetAwaiter().GetResult();
			}
			finally
			{
				this._activeReadWriteTask = null;
				this._asyncActiveSemaphore.Release();
			}
			return result;
		}

		// Token: 0x06001988 RID: 6536 RVA: 0x00054EF8 File Offset: 0x000530F8
		[ComVisible(false)]
		[__DynamicallyInvokable]
		[HostProtection(SecurityAction.LinkDemand, ExternalThreading = true)]
		public Task<int> ReadAsync(byte[] buffer, int offset, int count)
		{
			return this.ReadAsync(buffer, offset, count, CancellationToken.None);
		}

		// Token: 0x06001989 RID: 6537 RVA: 0x00054F08 File Offset: 0x00053108
		[ComVisible(false)]
		[__DynamicallyInvokable]
		[HostProtection(SecurityAction.LinkDemand, ExternalThreading = true)]
		public virtual Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
		{
			if (!cancellationToken.IsCancellationRequested)
			{
				return this.BeginEndReadAsync(buffer, offset, count);
			}
			return Task.FromCancellation<int>(cancellationToken);
		}

		// Token: 0x0600198A RID: 6538 RVA: 0x00054F24 File Offset: 0x00053124
		private Task<int> BeginEndReadAsync(byte[] buffer, int offset, int count)
		{
			return TaskFactory<int>.FromAsyncTrim<Stream, Stream.ReadWriteParameters>(this, new Stream.ReadWriteParameters
			{
				Buffer = buffer,
				Offset = offset,
				Count = count
			}, (Stream stream, Stream.ReadWriteParameters args, AsyncCallback callback, object state) => stream.BeginRead(args.Buffer, args.Offset, args.Count, callback, state), (Stream stream, IAsyncResult asyncResult) => stream.EndRead(asyncResult));
		}

		// Token: 0x0600198B RID: 6539 RVA: 0x00054F96 File Offset: 0x00053196
		[__DynamicallyInvokable]
		[HostProtection(SecurityAction.LinkDemand, ExternalThreading = true)]
		public virtual IAsyncResult BeginWrite(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
		{
			return this.BeginWriteInternal(buffer, offset, count, callback, state, false);
		}

		// Token: 0x0600198C RID: 6540 RVA: 0x00054FA8 File Offset: 0x000531A8
		[HostProtection(SecurityAction.LinkDemand, ExternalThreading = true)]
		internal IAsyncResult BeginWriteInternal(byte[] buffer, int offset, int count, AsyncCallback callback, object state, bool serializeAsynchronously)
		{
			if (!this.CanWrite)
			{
				__Error.WriteNotSupported();
			}
			if (CompatibilitySwitches.IsAppEarlierThanWindowsPhone8)
			{
				return this.BlockingBeginWrite(buffer, offset, count, callback, state);
			}
			SemaphoreSlim semaphoreSlim = this.EnsureAsyncActiveSemaphoreInitialized();
			Task task = null;
			if (serializeAsynchronously)
			{
				task = semaphoreSlim.WaitAsync();
			}
			else
			{
				semaphoreSlim.Wait();
			}
			Stream.ReadWriteTask readWriteTask = new Stream.ReadWriteTask(false, delegate(object <p0>)
			{
				Stream.ReadWriteTask readWriteTask2 = Task.InternalCurrent as Stream.ReadWriteTask;
				readWriteTask2._stream.Write(readWriteTask2._buffer, readWriteTask2._offset, readWriteTask2._count);
				readWriteTask2.ClearBeginState();
				return 0;
			}, state, this, buffer, offset, count, callback);
			if (task != null)
			{
				this.RunReadWriteTaskWhenReady(task, readWriteTask);
			}
			else
			{
				this.RunReadWriteTask(readWriteTask);
			}
			return readWriteTask;
		}

		// Token: 0x0600198D RID: 6541 RVA: 0x00055038 File Offset: 0x00053238
		private void RunReadWriteTaskWhenReady(Task asyncWaiter, Stream.ReadWriteTask readWriteTask)
		{
			if (asyncWaiter.IsCompleted)
			{
				this.RunReadWriteTask(readWriteTask);
				return;
			}
			asyncWaiter.ContinueWith(delegate(Task t, object state)
			{
				Tuple<Stream, Stream.ReadWriteTask> tuple = (Tuple<Stream, Stream.ReadWriteTask>)state;
				tuple.Item1.RunReadWriteTask(tuple.Item2);
			}, Tuple.Create<Stream, Stream.ReadWriteTask>(this, readWriteTask), default(CancellationToken), TaskContinuationOptions.ExecuteSynchronously, TaskScheduler.Default);
		}

		// Token: 0x0600198E RID: 6542 RVA: 0x00055095 File Offset: 0x00053295
		private void RunReadWriteTask(Stream.ReadWriteTask readWriteTask)
		{
			this._activeReadWriteTask = readWriteTask;
			readWriteTask.m_taskScheduler = TaskScheduler.Default;
			readWriteTask.ScheduleAndStart(false);
		}

		// Token: 0x0600198F RID: 6543 RVA: 0x000550B0 File Offset: 0x000532B0
		[__DynamicallyInvokable]
		public virtual void EndWrite(IAsyncResult asyncResult)
		{
			if (asyncResult == null)
			{
				throw new ArgumentNullException("asyncResult");
			}
			if (CompatibilitySwitches.IsAppEarlierThanWindowsPhone8)
			{
				Stream.BlockingEndWrite(asyncResult);
				return;
			}
			Stream.ReadWriteTask activeReadWriteTask = this._activeReadWriteTask;
			if (activeReadWriteTask == null)
			{
				throw new ArgumentException(Environment.GetResourceString("InvalidOperation_WrongAsyncResultOrEndWriteCalledMultiple"));
			}
			if (activeReadWriteTask != asyncResult)
			{
				throw new InvalidOperationException(Environment.GetResourceString("InvalidOperation_WrongAsyncResultOrEndWriteCalledMultiple"));
			}
			if (activeReadWriteTask._isRead)
			{
				throw new ArgumentException(Environment.GetResourceString("InvalidOperation_WrongAsyncResultOrEndWriteCalledMultiple"));
			}
			try
			{
				activeReadWriteTask.GetAwaiter().GetResult();
			}
			finally
			{
				this._activeReadWriteTask = null;
				this._asyncActiveSemaphore.Release();
			}
		}

		// Token: 0x06001990 RID: 6544 RVA: 0x00055158 File Offset: 0x00053358
		[ComVisible(false)]
		[__DynamicallyInvokable]
		[HostProtection(SecurityAction.LinkDemand, ExternalThreading = true)]
		public Task WriteAsync(byte[] buffer, int offset, int count)
		{
			return this.WriteAsync(buffer, offset, count, CancellationToken.None);
		}

		// Token: 0x06001991 RID: 6545 RVA: 0x00055168 File Offset: 0x00053368
		[ComVisible(false)]
		[__DynamicallyInvokable]
		[HostProtection(SecurityAction.LinkDemand, ExternalThreading = true)]
		public virtual Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
		{
			if (!cancellationToken.IsCancellationRequested)
			{
				return this.BeginEndWriteAsync(buffer, offset, count);
			}
			return Task.FromCancellation(cancellationToken);
		}

		// Token: 0x06001992 RID: 6546 RVA: 0x00055184 File Offset: 0x00053384
		private Task BeginEndWriteAsync(byte[] buffer, int offset, int count)
		{
			return TaskFactory<VoidTaskResult>.FromAsyncTrim<Stream, Stream.ReadWriteParameters>(this, new Stream.ReadWriteParameters
			{
				Buffer = buffer,
				Offset = offset,
				Count = count
			}, (Stream stream, Stream.ReadWriteParameters args, AsyncCallback callback, object state) => stream.BeginWrite(args.Buffer, args.Offset, args.Count, callback, state), delegate(Stream stream, IAsyncResult asyncResult)
			{
				stream.EndWrite(asyncResult);
				return default(VoidTaskResult);
			});
		}

		// Token: 0x06001993 RID: 6547
		[__DynamicallyInvokable]
		public abstract long Seek(long offset, SeekOrigin origin);

		// Token: 0x06001994 RID: 6548
		[__DynamicallyInvokable]
		public abstract void SetLength(long value);

		// Token: 0x06001995 RID: 6549
		[__DynamicallyInvokable]
		public abstract int Read([In] [Out] byte[] buffer, int offset, int count);

		// Token: 0x06001996 RID: 6550 RVA: 0x000551F8 File Offset: 0x000533F8
		[__DynamicallyInvokable]
		public virtual int ReadByte()
		{
			byte[] array = new byte[1];
			if (this.Read(array, 0, 1) == 0)
			{
				return -1;
			}
			return (int)array[0];
		}

		// Token: 0x06001997 RID: 6551
		[__DynamicallyInvokable]
		public abstract void Write(byte[] buffer, int offset, int count);

		// Token: 0x06001998 RID: 6552 RVA: 0x00055220 File Offset: 0x00053420
		[__DynamicallyInvokable]
		public virtual void WriteByte(byte value)
		{
			this.Write(new byte[]
			{
				value
			}, 0, 1);
		}

		// Token: 0x06001999 RID: 6553 RVA: 0x00055241 File Offset: 0x00053441
		[HostProtection(SecurityAction.LinkDemand, Synchronization = true)]
		public static Stream Synchronized(Stream stream)
		{
			if (stream == null)
			{
				throw new ArgumentNullException("stream");
			}
			if (stream is Stream.SyncStream)
			{
				return stream;
			}
			return new Stream.SyncStream(stream);
		}

		// Token: 0x0600199A RID: 6554 RVA: 0x00055261 File Offset: 0x00053461
		[Obsolete("Do not call or override this method.")]
		protected virtual void ObjectInvariant()
		{
		}

		// Token: 0x0600199B RID: 6555 RVA: 0x00055264 File Offset: 0x00053464
		internal IAsyncResult BlockingBeginRead(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
		{
			Stream.SynchronousAsyncResult synchronousAsyncResult;
			try
			{
				int bytesRead = this.Read(buffer, offset, count);
				synchronousAsyncResult = new Stream.SynchronousAsyncResult(bytesRead, state);
			}
			catch (IOException ex)
			{
				synchronousAsyncResult = new Stream.SynchronousAsyncResult(ex, state, false);
			}
			if (callback != null)
			{
				callback(synchronousAsyncResult);
			}
			return synchronousAsyncResult;
		}

		// Token: 0x0600199C RID: 6556 RVA: 0x000552B0 File Offset: 0x000534B0
		internal static int BlockingEndRead(IAsyncResult asyncResult)
		{
			return Stream.SynchronousAsyncResult.EndRead(asyncResult);
		}

		// Token: 0x0600199D RID: 6557 RVA: 0x000552B8 File Offset: 0x000534B8
		internal IAsyncResult BlockingBeginWrite(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
		{
			Stream.SynchronousAsyncResult synchronousAsyncResult;
			try
			{
				this.Write(buffer, offset, count);
				synchronousAsyncResult = new Stream.SynchronousAsyncResult(state);
			}
			catch (IOException ex)
			{
				synchronousAsyncResult = new Stream.SynchronousAsyncResult(ex, state, true);
			}
			if (callback != null)
			{
				callback(synchronousAsyncResult);
			}
			return synchronousAsyncResult;
		}

		// Token: 0x0600199E RID: 6558 RVA: 0x00055304 File Offset: 0x00053504
		internal static void BlockingEndWrite(IAsyncResult asyncResult)
		{
			Stream.SynchronousAsyncResult.EndWrite(asyncResult);
		}

		// Token: 0x0600199F RID: 6559 RVA: 0x0005530C File Offset: 0x0005350C
		[__DynamicallyInvokable]
		protected Stream()
		{
		}

		// Token: 0x040008F3 RID: 2291
		[__DynamicallyInvokable]
		public static readonly Stream Null = new Stream.NullStream();

		// Token: 0x040008F4 RID: 2292
		private const int _DefaultCopyBufferSize = 81920;

		// Token: 0x040008F5 RID: 2293
		[NonSerialized]
		private Stream.ReadWriteTask _activeReadWriteTask;

		// Token: 0x040008F6 RID: 2294
		[NonSerialized]
		private SemaphoreSlim _asyncActiveSemaphore;

		// Token: 0x02000AE4 RID: 2788
		private struct ReadWriteParameters
		{
			// Token: 0x040031D8 RID: 12760
			internal byte[] Buffer;

			// Token: 0x040031D9 RID: 12761
			internal int Offset;

			// Token: 0x040031DA RID: 12762
			internal int Count;
		}

		// Token: 0x02000AE5 RID: 2789
		private sealed class ReadWriteTask : Task<int>, ITaskCompletionAction
		{
			// Token: 0x06006971 RID: 26993 RVA: 0x0016BE90 File Offset: 0x0016A090
			internal void ClearBeginState()
			{
				this._stream = null;
				this._buffer = null;
			}

			// Token: 0x06006972 RID: 26994 RVA: 0x0016BEA0 File Offset: 0x0016A0A0
			[SecuritySafeCritical]
			[MethodImpl(MethodImplOptions.NoInlining)]
			public ReadWriteTask(bool isRead, Func<object, int> function, object state, Stream stream, byte[] buffer, int offset, int count, AsyncCallback callback) : base(function, state, CancellationToken.None, TaskCreationOptions.DenyChildAttach)
			{
				StackCrawlMark stackCrawlMark = StackCrawlMark.LookForMyCaller;
				this._isRead = isRead;
				this._stream = stream;
				this._buffer = buffer;
				this._offset = offset;
				this._count = count;
				if (callback != null)
				{
					this._callback = callback;
					this._context = ExecutionContext.Capture(ref stackCrawlMark, ExecutionContext.CaptureOptions.IgnoreSyncCtx | ExecutionContext.CaptureOptions.OptimizeDefaultCase);
					base.AddCompletionAction(this);
				}
			}

			// Token: 0x06006973 RID: 26995 RVA: 0x0016BF08 File Offset: 0x0016A108
			[SecurityCritical]
			private static void InvokeAsyncCallback(object completedTask)
			{
				Stream.ReadWriteTask readWriteTask = (Stream.ReadWriteTask)completedTask;
				AsyncCallback callback = readWriteTask._callback;
				readWriteTask._callback = null;
				callback(readWriteTask);
			}

			// Token: 0x06006974 RID: 26996 RVA: 0x0016BF34 File Offset: 0x0016A134
			[SecuritySafeCritical]
			void ITaskCompletionAction.Invoke(Task completingTask)
			{
				ExecutionContext context = this._context;
				if (context == null)
				{
					AsyncCallback callback = this._callback;
					this._callback = null;
					callback(completingTask);
					return;
				}
				this._context = null;
				ContextCallback contextCallback = Stream.ReadWriteTask.s_invokeAsyncCallback;
				if (contextCallback == null)
				{
					contextCallback = (Stream.ReadWriteTask.s_invokeAsyncCallback = new ContextCallback(Stream.ReadWriteTask.InvokeAsyncCallback));
				}
				using (context)
				{
					ExecutionContext.Run(context, contextCallback, this, true);
				}
			}

			// Token: 0x040031DB RID: 12763
			internal readonly bool _isRead;

			// Token: 0x040031DC RID: 12764
			internal Stream _stream;

			// Token: 0x040031DD RID: 12765
			internal byte[] _buffer;

			// Token: 0x040031DE RID: 12766
			internal int _offset;

			// Token: 0x040031DF RID: 12767
			internal int _count;

			// Token: 0x040031E0 RID: 12768
			private AsyncCallback _callback;

			// Token: 0x040031E1 RID: 12769
			private ExecutionContext _context;

			// Token: 0x040031E2 RID: 12770
			[SecurityCritical]
			private static ContextCallback s_invokeAsyncCallback;
		}

		// Token: 0x02000AE6 RID: 2790
		[Serializable]
		private sealed class NullStream : Stream
		{
			// Token: 0x06006975 RID: 26997 RVA: 0x0016BFAC File Offset: 0x0016A1AC
			internal NullStream()
			{
			}

			// Token: 0x170011F0 RID: 4592
			// (get) Token: 0x06006976 RID: 26998 RVA: 0x0016BFB4 File Offset: 0x0016A1B4
			public override bool CanRead
			{
				get
				{
					return true;
				}
			}

			// Token: 0x170011F1 RID: 4593
			// (get) Token: 0x06006977 RID: 26999 RVA: 0x0016BFB7 File Offset: 0x0016A1B7
			public override bool CanWrite
			{
				get
				{
					return true;
				}
			}

			// Token: 0x170011F2 RID: 4594
			// (get) Token: 0x06006978 RID: 27000 RVA: 0x0016BFBA File Offset: 0x0016A1BA
			public override bool CanSeek
			{
				get
				{
					return true;
				}
			}

			// Token: 0x170011F3 RID: 4595
			// (get) Token: 0x06006979 RID: 27001 RVA: 0x0016BFBD File Offset: 0x0016A1BD
			public override long Length
			{
				get
				{
					return 0L;
				}
			}

			// Token: 0x170011F4 RID: 4596
			// (get) Token: 0x0600697A RID: 27002 RVA: 0x0016BFC1 File Offset: 0x0016A1C1
			// (set) Token: 0x0600697B RID: 27003 RVA: 0x0016BFC5 File Offset: 0x0016A1C5
			public override long Position
			{
				get
				{
					return 0L;
				}
				set
				{
				}
			}

			// Token: 0x0600697C RID: 27004 RVA: 0x0016BFC7 File Offset: 0x0016A1C7
			protected override void Dispose(bool disposing)
			{
			}

			// Token: 0x0600697D RID: 27005 RVA: 0x0016BFC9 File Offset: 0x0016A1C9
			public override void Flush()
			{
			}

			// Token: 0x0600697E RID: 27006 RVA: 0x0016BFCB File Offset: 0x0016A1CB
			[ComVisible(false)]
			public override Task FlushAsync(CancellationToken cancellationToken)
			{
				if (!cancellationToken.IsCancellationRequested)
				{
					return Task.CompletedTask;
				}
				return Task.FromCancellation(cancellationToken);
			}

			// Token: 0x0600697F RID: 27007 RVA: 0x0016BFE2 File Offset: 0x0016A1E2
			[HostProtection(SecurityAction.LinkDemand, ExternalThreading = true)]
			public override IAsyncResult BeginRead(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
			{
				if (!this.CanRead)
				{
					__Error.ReadNotSupported();
				}
				return base.BlockingBeginRead(buffer, offset, count, callback, state);
			}

			// Token: 0x06006980 RID: 27008 RVA: 0x0016BFFE File Offset: 0x0016A1FE
			public override int EndRead(IAsyncResult asyncResult)
			{
				if (asyncResult == null)
				{
					throw new ArgumentNullException("asyncResult");
				}
				return Stream.BlockingEndRead(asyncResult);
			}

			// Token: 0x06006981 RID: 27009 RVA: 0x0016C014 File Offset: 0x0016A214
			[HostProtection(SecurityAction.LinkDemand, ExternalThreading = true)]
			public override IAsyncResult BeginWrite(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
			{
				if (!this.CanWrite)
				{
					__Error.WriteNotSupported();
				}
				return base.BlockingBeginWrite(buffer, offset, count, callback, state);
			}

			// Token: 0x06006982 RID: 27010 RVA: 0x0016C030 File Offset: 0x0016A230
			public override void EndWrite(IAsyncResult asyncResult)
			{
				if (asyncResult == null)
				{
					throw new ArgumentNullException("asyncResult");
				}
				Stream.BlockingEndWrite(asyncResult);
			}

			// Token: 0x06006983 RID: 27011 RVA: 0x0016C046 File Offset: 0x0016A246
			public override int Read([In] [Out] byte[] buffer, int offset, int count)
			{
				return 0;
			}

			// Token: 0x06006984 RID: 27012 RVA: 0x0016C04C File Offset: 0x0016A24C
			[ComVisible(false)]
			public override Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
			{
				Task<int> task = Stream.NullStream.s_nullReadTask;
				if (task == null)
				{
					task = (Stream.NullStream.s_nullReadTask = new Task<int>(false, 0, (TaskCreationOptions)16384, CancellationToken.None));
				}
				return task;
			}

			// Token: 0x06006985 RID: 27013 RVA: 0x0016C07B File Offset: 0x0016A27B
			public override int ReadByte()
			{
				return -1;
			}

			// Token: 0x06006986 RID: 27014 RVA: 0x0016C07E File Offset: 0x0016A27E
			public override void Write(byte[] buffer, int offset, int count)
			{
			}

			// Token: 0x06006987 RID: 27015 RVA: 0x0016C080 File Offset: 0x0016A280
			[ComVisible(false)]
			public override Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
			{
				if (!cancellationToken.IsCancellationRequested)
				{
					return Task.CompletedTask;
				}
				return Task.FromCancellation(cancellationToken);
			}

			// Token: 0x06006988 RID: 27016 RVA: 0x0016C098 File Offset: 0x0016A298
			public override void WriteByte(byte value)
			{
			}

			// Token: 0x06006989 RID: 27017 RVA: 0x0016C09A File Offset: 0x0016A29A
			public override long Seek(long offset, SeekOrigin origin)
			{
				return 0L;
			}

			// Token: 0x0600698A RID: 27018 RVA: 0x0016C09E File Offset: 0x0016A29E
			public override void SetLength(long length)
			{
			}

			// Token: 0x040031E3 RID: 12771
			private static Task<int> s_nullReadTask;
		}

		// Token: 0x02000AE7 RID: 2791
		internal sealed class SynchronousAsyncResult : IAsyncResult
		{
			// Token: 0x0600698B RID: 27019 RVA: 0x0016C0A0 File Offset: 0x0016A2A0
			internal SynchronousAsyncResult(int bytesRead, object asyncStateObject)
			{
				this._bytesRead = bytesRead;
				this._stateObject = asyncStateObject;
			}

			// Token: 0x0600698C RID: 27020 RVA: 0x0016C0B6 File Offset: 0x0016A2B6
			internal SynchronousAsyncResult(object asyncStateObject)
			{
				this._stateObject = asyncStateObject;
				this._isWrite = true;
			}

			// Token: 0x0600698D RID: 27021 RVA: 0x0016C0CC File Offset: 0x0016A2CC
			internal SynchronousAsyncResult(Exception ex, object asyncStateObject, bool isWrite)
			{
				this._exceptionInfo = ExceptionDispatchInfo.Capture(ex);
				this._stateObject = asyncStateObject;
				this._isWrite = isWrite;
			}

			// Token: 0x170011F5 RID: 4597
			// (get) Token: 0x0600698E RID: 27022 RVA: 0x0016C0EE File Offset: 0x0016A2EE
			public bool IsCompleted
			{
				get
				{
					return true;
				}
			}

			// Token: 0x170011F6 RID: 4598
			// (get) Token: 0x0600698F RID: 27023 RVA: 0x0016C0F1 File Offset: 0x0016A2F1
			public WaitHandle AsyncWaitHandle
			{
				get
				{
					return LazyInitializer.EnsureInitialized<ManualResetEvent>(ref this._waitHandle, () => new ManualResetEvent(true));
				}
			}

			// Token: 0x170011F7 RID: 4599
			// (get) Token: 0x06006990 RID: 27024 RVA: 0x0016C11D File Offset: 0x0016A31D
			public object AsyncState
			{
				get
				{
					return this._stateObject;
				}
			}

			// Token: 0x170011F8 RID: 4600
			// (get) Token: 0x06006991 RID: 27025 RVA: 0x0016C125 File Offset: 0x0016A325
			public bool CompletedSynchronously
			{
				get
				{
					return true;
				}
			}

			// Token: 0x06006992 RID: 27026 RVA: 0x0016C128 File Offset: 0x0016A328
			internal void ThrowIfError()
			{
				if (this._exceptionInfo != null)
				{
					this._exceptionInfo.Throw();
				}
			}

			// Token: 0x06006993 RID: 27027 RVA: 0x0016C140 File Offset: 0x0016A340
			internal static int EndRead(IAsyncResult asyncResult)
			{
				Stream.SynchronousAsyncResult synchronousAsyncResult = asyncResult as Stream.SynchronousAsyncResult;
				if (synchronousAsyncResult == null || synchronousAsyncResult._isWrite)
				{
					__Error.WrongAsyncResult();
				}
				if (synchronousAsyncResult._endXxxCalled)
				{
					__Error.EndReadCalledTwice();
				}
				synchronousAsyncResult._endXxxCalled = true;
				synchronousAsyncResult.ThrowIfError();
				return synchronousAsyncResult._bytesRead;
			}

			// Token: 0x06006994 RID: 27028 RVA: 0x0016C184 File Offset: 0x0016A384
			internal static void EndWrite(IAsyncResult asyncResult)
			{
				Stream.SynchronousAsyncResult synchronousAsyncResult = asyncResult as Stream.SynchronousAsyncResult;
				if (synchronousAsyncResult == null || !synchronousAsyncResult._isWrite)
				{
					__Error.WrongAsyncResult();
				}
				if (synchronousAsyncResult._endXxxCalled)
				{
					__Error.EndWriteCalledTwice();
				}
				synchronousAsyncResult._endXxxCalled = true;
				synchronousAsyncResult.ThrowIfError();
			}

			// Token: 0x040031E4 RID: 12772
			private readonly object _stateObject;

			// Token: 0x040031E5 RID: 12773
			private readonly bool _isWrite;

			// Token: 0x040031E6 RID: 12774
			private ManualResetEvent _waitHandle;

			// Token: 0x040031E7 RID: 12775
			private ExceptionDispatchInfo _exceptionInfo;

			// Token: 0x040031E8 RID: 12776
			private bool _endXxxCalled;

			// Token: 0x040031E9 RID: 12777
			private int _bytesRead;
		}

		// Token: 0x02000AE8 RID: 2792
		[Serializable]
		internal sealed class SyncStream : Stream, IDisposable
		{
			// Token: 0x06006995 RID: 27029 RVA: 0x0016C1C2 File Offset: 0x0016A3C2
			internal SyncStream(Stream stream)
			{
				if (stream == null)
				{
					throw new ArgumentNullException("stream");
				}
				this._stream = stream;
			}

			// Token: 0x170011F9 RID: 4601
			// (get) Token: 0x06006996 RID: 27030 RVA: 0x0016C1DF File Offset: 0x0016A3DF
			public override bool CanRead
			{
				get
				{
					return this._stream.CanRead;
				}
			}

			// Token: 0x170011FA RID: 4602
			// (get) Token: 0x06006997 RID: 27031 RVA: 0x0016C1EC File Offset: 0x0016A3EC
			public override bool CanWrite
			{
				get
				{
					return this._stream.CanWrite;
				}
			}

			// Token: 0x170011FB RID: 4603
			// (get) Token: 0x06006998 RID: 27032 RVA: 0x0016C1F9 File Offset: 0x0016A3F9
			public override bool CanSeek
			{
				get
				{
					return this._stream.CanSeek;
				}
			}

			// Token: 0x170011FC RID: 4604
			// (get) Token: 0x06006999 RID: 27033 RVA: 0x0016C206 File Offset: 0x0016A406
			[ComVisible(false)]
			public override bool CanTimeout
			{
				get
				{
					return this._stream.CanTimeout;
				}
			}

			// Token: 0x170011FD RID: 4605
			// (get) Token: 0x0600699A RID: 27034 RVA: 0x0016C214 File Offset: 0x0016A414
			public override long Length
			{
				get
				{
					Stream stream = this._stream;
					long length;
					lock (stream)
					{
						length = this._stream.Length;
					}
					return length;
				}
			}

			// Token: 0x170011FE RID: 4606
			// (get) Token: 0x0600699B RID: 27035 RVA: 0x0016C25C File Offset: 0x0016A45C
			// (set) Token: 0x0600699C RID: 27036 RVA: 0x0016C2A4 File Offset: 0x0016A4A4
			public override long Position
			{
				get
				{
					Stream stream = this._stream;
					long position;
					lock (stream)
					{
						position = this._stream.Position;
					}
					return position;
				}
				set
				{
					Stream stream = this._stream;
					lock (stream)
					{
						this._stream.Position = value;
					}
				}
			}

			// Token: 0x170011FF RID: 4607
			// (get) Token: 0x0600699D RID: 27037 RVA: 0x0016C2EC File Offset: 0x0016A4EC
			// (set) Token: 0x0600699E RID: 27038 RVA: 0x0016C2F9 File Offset: 0x0016A4F9
			[ComVisible(false)]
			public override int ReadTimeout
			{
				get
				{
					return this._stream.ReadTimeout;
				}
				set
				{
					this._stream.ReadTimeout = value;
				}
			}

			// Token: 0x17001200 RID: 4608
			// (get) Token: 0x0600699F RID: 27039 RVA: 0x0016C307 File Offset: 0x0016A507
			// (set) Token: 0x060069A0 RID: 27040 RVA: 0x0016C314 File Offset: 0x0016A514
			[ComVisible(false)]
			public override int WriteTimeout
			{
				get
				{
					return this._stream.WriteTimeout;
				}
				set
				{
					this._stream.WriteTimeout = value;
				}
			}

			// Token: 0x060069A1 RID: 27041 RVA: 0x0016C324 File Offset: 0x0016A524
			public override void Close()
			{
				Stream stream = this._stream;
				lock (stream)
				{
					try
					{
						this._stream.Close();
					}
					finally
					{
						base.Dispose(true);
					}
				}
			}

			// Token: 0x060069A2 RID: 27042 RVA: 0x0016C380 File Offset: 0x0016A580
			protected override void Dispose(bool disposing)
			{
				Stream stream = this._stream;
				lock (stream)
				{
					try
					{
						if (disposing)
						{
							((IDisposable)this._stream).Dispose();
						}
					}
					finally
					{
						base.Dispose(disposing);
					}
				}
			}

			// Token: 0x060069A3 RID: 27043 RVA: 0x0016C3DC File Offset: 0x0016A5DC
			public override void Flush()
			{
				Stream stream = this._stream;
				lock (stream)
				{
					this._stream.Flush();
				}
			}

			// Token: 0x060069A4 RID: 27044 RVA: 0x0016C424 File Offset: 0x0016A624
			public override int Read([In] [Out] byte[] bytes, int offset, int count)
			{
				Stream stream = this._stream;
				int result;
				lock (stream)
				{
					result = this._stream.Read(bytes, offset, count);
				}
				return result;
			}

			// Token: 0x060069A5 RID: 27045 RVA: 0x0016C470 File Offset: 0x0016A670
			public override int ReadByte()
			{
				Stream stream = this._stream;
				int result;
				lock (stream)
				{
					result = this._stream.ReadByte();
				}
				return result;
			}

			// Token: 0x060069A6 RID: 27046 RVA: 0x0016C4B8 File Offset: 0x0016A6B8
			private static bool OverridesBeginMethod(Stream stream, string methodName)
			{
				MethodInfo[] methods = stream.GetType().GetMethods(BindingFlags.Instance | BindingFlags.Public);
				foreach (MethodInfo methodInfo in methods)
				{
					if (methodInfo.DeclaringType == typeof(Stream) && methodInfo.Name == methodName)
					{
						return false;
					}
				}
				return true;
			}

			// Token: 0x060069A7 RID: 27047 RVA: 0x0016C510 File Offset: 0x0016A710
			[HostProtection(SecurityAction.LinkDemand, ExternalThreading = true)]
			public override IAsyncResult BeginRead(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
			{
				if (this._overridesBeginRead == null)
				{
					this._overridesBeginRead = new bool?(Stream.SyncStream.OverridesBeginMethod(this._stream, "BeginRead"));
				}
				Stream stream = this._stream;
				IAsyncResult result;
				lock (stream)
				{
					result = (this._overridesBeginRead.Value ? this._stream.BeginRead(buffer, offset, count, callback, state) : this._stream.BeginReadInternal(buffer, offset, count, callback, state, true));
				}
				return result;
			}

			// Token: 0x060069A8 RID: 27048 RVA: 0x0016C5A8 File Offset: 0x0016A7A8
			public override int EndRead(IAsyncResult asyncResult)
			{
				if (asyncResult == null)
				{
					throw new ArgumentNullException("asyncResult");
				}
				Stream stream = this._stream;
				int result;
				lock (stream)
				{
					result = this._stream.EndRead(asyncResult);
				}
				return result;
			}

			// Token: 0x060069A9 RID: 27049 RVA: 0x0016C600 File Offset: 0x0016A800
			public override long Seek(long offset, SeekOrigin origin)
			{
				Stream stream = this._stream;
				long result;
				lock (stream)
				{
					result = this._stream.Seek(offset, origin);
				}
				return result;
			}

			// Token: 0x060069AA RID: 27050 RVA: 0x0016C64C File Offset: 0x0016A84C
			public override void SetLength(long length)
			{
				Stream stream = this._stream;
				lock (stream)
				{
					this._stream.SetLength(length);
				}
			}

			// Token: 0x060069AB RID: 27051 RVA: 0x0016C694 File Offset: 0x0016A894
			public override void Write(byte[] bytes, int offset, int count)
			{
				Stream stream = this._stream;
				lock (stream)
				{
					this._stream.Write(bytes, offset, count);
				}
			}

			// Token: 0x060069AC RID: 27052 RVA: 0x0016C6DC File Offset: 0x0016A8DC
			public override void WriteByte(byte b)
			{
				Stream stream = this._stream;
				lock (stream)
				{
					this._stream.WriteByte(b);
				}
			}

			// Token: 0x060069AD RID: 27053 RVA: 0x0016C724 File Offset: 0x0016A924
			[HostProtection(SecurityAction.LinkDemand, ExternalThreading = true)]
			public override IAsyncResult BeginWrite(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
			{
				if (this._overridesBeginWrite == null)
				{
					this._overridesBeginWrite = new bool?(Stream.SyncStream.OverridesBeginMethod(this._stream, "BeginWrite"));
				}
				Stream stream = this._stream;
				IAsyncResult result;
				lock (stream)
				{
					result = (this._overridesBeginWrite.Value ? this._stream.BeginWrite(buffer, offset, count, callback, state) : this._stream.BeginWriteInternal(buffer, offset, count, callback, state, true));
				}
				return result;
			}

			// Token: 0x060069AE RID: 27054 RVA: 0x0016C7BC File Offset: 0x0016A9BC
			public override void EndWrite(IAsyncResult asyncResult)
			{
				if (asyncResult == null)
				{
					throw new ArgumentNullException("asyncResult");
				}
				Stream stream = this._stream;
				lock (stream)
				{
					this._stream.EndWrite(asyncResult);
				}
			}

			// Token: 0x040031EA RID: 12778
			private Stream _stream;

			// Token: 0x040031EB RID: 12779
			[NonSerialized]
			private bool? _overridesBeginRead;

			// Token: 0x040031EC RID: 12780
			[NonSerialized]
			private bool? _overridesBeginWrite;
		}
	}
}
