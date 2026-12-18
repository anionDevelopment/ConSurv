using System;
using System.Buffers.Binary;
using System.IO;
using System.Text;

namespace ConSurvBackend.Core.Model.BusinessTypes
{
    /// <summary>
    /// Represents a recorded video which is stored as file. Everything which depends on the format in which the videos are recorded is
    /// contained in this type, so that its users do not have to know the format.
    /// </summary>
    internal class VideoFile
    {
        /// <summary>The extension of the files of the recorded videos, including the dot.</summary>
        internal const string FileExtension = ".mp4";

        /// <summary>The mime-type of the recorded videos.</summary>
        internal const string MimeType = "video/mp4";

        private const int _SizeOfABoxHeader = 8;
        private const int _SizeOfAnExtendedBoxHeader = 16;
        private readonly FileInfo _File;

        /// <summary>Initializes a new instance of <see cref="VideoFile"/>.</summary>
        /// <param name="file">The file which contains the video.</param>
        internal VideoFile(FileInfo file)
        {
            this._File = file;
        }

        /// <summary>The plain file-name of the video.</summary>
        internal string Filename => this._File.Name;

        /// <summary>
        /// The moment at which the recording of the video was started. This is the creation-time of the file, which is also what the
        /// housekeeping-service uses to decide whether the retention-period of a recording is over.
        /// </summary>
        internal DateTimeOffset Timestamp => new DateTimeOffset(this._File.CreationTimeUtc);

        /// <summary>Whether the file exists.</summary>
        internal bool Exists => this._File.Exists;

        /// <summary>Opens the video in a way that neither writing nor removing the file is blocked while it is read.</summary>
        /// <returns>A seekable stream with the content of the video. The caller has to dispose it.</returns>
        internal Stream Open()
        {
            return new FileStream(this._File.FullName, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
        }

        /// <summary>Returns whether the recording of the video is finished. A video is not playable until then.</summary>
        /// <returns><see langword="true"/> if the video is complete; <see langword="false"/> if it is still being written or was removed in the meantime.</returns>
        internal bool IsComplete()
        {
            try
            {
                using Stream content = this.Open();
                return FindBox(content, "moov", 0, content.Length) != null;
            }
            catch (FileNotFoundException)
            {
                return false;
            }
        }

        /// <summary>Returns the duration of the video, which is read from the metadata of the file.</summary>
        /// <returns>The duration, or <see langword="null"/> if the file does not contain it because the video is not complete or was removed in the meantime.</returns>
        internal TimeSpan? GetDuration()
        {
            try
            {
                using Stream content = this.Open();
                (long Begin, long End)? movie = FindBox(content, "moov", 0, content.Length);
                (long Begin, long End)? movieHeader = movie == null ? null : FindBox(content, "mvhd", movie.Value.Begin, movie.Value.End);
                return movieHeader == null ? null : ReadDuration(content, movieHeader.Value.Begin, movieHeader.Value.End);
            }
            catch (FileNotFoundException)
            {
                return null;
            }
        }

        /// <summary>Reads the duration from the content of the box "mvhd", which contains it as amount of units together with the amount of units per second.</summary>
        private static TimeSpan? ReadDuration(Stream content, long begin, long end)
        {
            Span<byte> movieHeader = stackalloc byte[32];
            content.Position = begin;
            int amountOfBytes = (int)Math.Min(content.ReadAtLeast(movieHeader, movieHeader.Length, false), end - begin);
            // The version 1 of the box has 64-bit-numbers for the two moments before these values and for the duration.
            bool hasExtendedNumbers = 0 < amountOfBytes && movieHeader[0] == 1;
            if (amountOfBytes < (hasExtendedNumbers ? 32 : 20))
            {
                return null;
            }
            uint unitsPerSecond = BinaryPrimitives.ReadUInt32BigEndian(movieHeader.Slice(hasExtendedNumbers ? 20 : 12));
            ulong amountOfUnits = hasExtendedNumbers ? BinaryPrimitives.ReadUInt64BigEndian(movieHeader.Slice(24)) : BinaryPrimitives.ReadUInt32BigEndian(movieHeader.Slice(16));
            double seconds = (double)amountOfUnits / unitsPerSecond;
            // This excludes an invalid value (for example zero units per second) as well.
            return seconds < TimeSpan.MaxValue.TotalSeconds ? TimeSpan.FromSeconds(seconds) : null;
        }

        /// <summary>
        /// Searches a box of the given type in a range of an mp4-file. An mp4-file consists of a sequence of boxes, which can contain boxes
        /// again. FFmpeg writes the box "moov", which contains the metadata and without which no player can play the file, only when it
        /// finishes the file.
        /// </summary>
        /// <returns>The range of the content of the box, or <see langword="null"/> if there is no such box.</returns>
        private static (long Begin, long End)? FindBox(Stream content, string type, long begin, long end)
        {
            Span<byte> header = stackalloc byte[_SizeOfAnExtendedBoxHeader];
            long position = begin;
            while (position + _SizeOfABoxHeader <= end)
            {
                content.Position = position;
                int amountOfReadBytes = content.ReadAtLeast(header, header.Length, false);
                long size = BinaryPrimitives.ReadUInt32BigEndian(header);
                int sizeOfHeader = _SizeOfABoxHeader;
                // The size 1 says that the real size follows as 64-bit-number after the type.
                if (size == 1 && amountOfReadBytes == _SizeOfAnExtendedBoxHeader)
                {
                    size = BinaryPrimitives.ReadInt64BigEndian(header.Slice(_SizeOfABoxHeader));
                    sizeOfHeader = _SizeOfAnExtendedBoxHeader;
                }
                // The size 0 says that the box reaches to the end of the file (the case while it is written), every other too small size is invalid.
                if (size < sizeOfHeader || end - position < size)
                {
                    return null;
                }
                if (Encoding.ASCII.GetString(header.Slice(4, 4)) == type)
                {
                    return (position + sizeOfHeader, position + size);
                }
                position += size;
            }
            return null;
        }
    }
}
