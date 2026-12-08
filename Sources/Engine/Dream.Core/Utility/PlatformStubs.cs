// Copyright 2006-2026 Ivan Efimov. All rights reserved.
using System;

#if NETSTANDARD2_1
namespace System
{
	public sealed class SuppressGCTransitionAttribute : Attribute
    {
    }

    public sealed class UnmanagedCallersOnlyAttribute : Attribute
    {
        public UnmanagedCallersOnlyAttribute()
        {
        }

        public Type[] CallConvs;
        public string EntryPoint;
    }
}

namespace System.IO
{
    public static class StreamReadExactlyExtensions
    {
        public static void ReadExactly( this Stream stream, Span<byte> buffer )
        {
            if( stream == null )
                throw new ArgumentNullException( nameof( stream ) );

            while( !buffer.IsEmpty )
            {
                int read = stream.Read( buffer );
                if( read == 0 )
                    throw new EndOfStreamException();
                buffer = buffer.Slice( read );
            }
        }

        public static void ReadExactly( this Stream stream, byte[] buffer, int offset, int count )
        {
            if( buffer == null )
                throw new ArgumentNullException( nameof( buffer ) );
            if( offset < 0 )
                throw new ArgumentOutOfRangeException( nameof( offset ) );
            if( count < 0 )
                throw new ArgumentOutOfRangeException( nameof( count ) );
            if( buffer.Length - offset < count )
                throw new ArgumentException( "Offset and count exceed the buffer length." );

            stream.ReadExactly( buffer.AsSpan( offset, count ) );
        }
    }
}

#endif
