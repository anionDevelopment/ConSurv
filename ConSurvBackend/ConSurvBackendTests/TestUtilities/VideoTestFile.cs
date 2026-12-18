using System;
using System.Buffers.Binary;
using System.Linq;
using System.Text;

namespace ConSurvBackend.Tests.TestUtilities
{
    /// <summary>Builds the content of minimal video-files in the format of the recordings (mp4), which have the structure (the sequence of boxes) of a recording but no pictures.</summary>
    internal static class VideoTestFile
    {
        /// <summary>A recording which was finished and has a duration of 600.5 seconds.</summary>
        internal static byte[] Complete => Concat(Box("ftyp", 8), Box("free", 0), Box("mdat", 100), MovieBox(1000, 600500));

        /// <summary>A recording which is still written: the size of the media-data is not known yet and the box "moov" is missing.</summary>
        internal static byte[] Incomplete => Concat(Box("ftyp", 8), Box("free", 0), Header(0, "mdat"), new byte[100]);

        /// <summary>The metadata of a video. The duration is written as amount of units.</summary>
        internal static byte[] MovieBox(uint unitsPerSecond, uint amountOfUnits)
        {
            byte[] movieHeader = new byte[100];
            BinaryPrimitives.WriteUInt32BigEndian(movieHeader.AsSpan(12), unitsPerSecond);
            BinaryPrimitives.WriteUInt32BigEndian(movieHeader.AsSpan(16), amountOfUnits);
            return MovieBox(movieHeader);
        }

        /// <summary>The same as <see cref="MovieBox(uint, uint)"/> with 64-bit-numbers, as it is done for large values.</summary>
        internal static byte[] MovieBoxWithExtendedNumbers(uint unitsPerSecond, ulong amountOfUnits)
        {
            byte[] movieHeader = new byte[112];
            movieHeader[0] = 1;
            BinaryPrimitives.WriteUInt32BigEndian(movieHeader.AsSpan(20), unitsPerSecond);
            BinaryPrimitives.WriteUInt64BigEndian(movieHeader.AsSpan(24), amountOfUnits);
            return MovieBox(movieHeader);
        }

        private static byte[] MovieBox(byte[] movieHeader)
        {
            //the metadata of the tracks follow after the header.
            byte[] content = Concat(Header((uint)(8 + movieHeader.Length), "mvhd"), movieHeader, Box("trak", 20));
            return Concat(Header((uint)(8 + content.Length), "moov"), content);
        }

        internal static byte[] Box(string type, int sizeOfContent)
        {
            return Concat(Header((uint)(8 + sizeOfContent), type), new byte[sizeOfContent]);
        }

        /// <summary>A box whose size is written as 64-bit-number, as it is done for large media-data.</summary>
        internal static byte[] BoxWithExtendedSize(string type, int sizeOfContent)
        {
            byte[] size = new byte[8];
            BinaryPrimitives.WriteInt64BigEndian(size, 16 + sizeOfContent);
            return Concat(Header(1, type), size, new byte[sizeOfContent]);
        }

        internal static byte[] Header(uint size, string type)
        {
            byte[] result = new byte[4];
            BinaryPrimitives.WriteUInt32BigEndian(result, size);
            return Concat(result, Encoding.ASCII.GetBytes(type));
        }

        internal static byte[] Concat(params byte[][] parts)
        {
            return parts.SelectMany(part => part).ToArray();
        }
    }
}
